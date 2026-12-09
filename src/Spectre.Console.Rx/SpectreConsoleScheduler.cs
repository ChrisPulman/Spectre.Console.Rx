// Copyright (c) Chris Pulman. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Diagnostics;
using Spectre.Console.Rx.Internal;

namespace Spectre.Console.Rx;

/// <summary>
/// SpectreConsoleScheduler.
/// </summary>
/// <seealso cref="ISequencer" />
/// <seealso cref="IDisposable" />
public class SpectreConsoleScheduler : ISpectreConsoleScheduler, IThreadAffineSequencer
{
    private readonly SpectreConsoleSynchronizationContext _synchronizationContext = new();
    private readonly ManualResetEventSlim _started = new();
    private readonly Thread _thread;
#if !REACTIVE_SHIM
    private readonly SynchronizationContextSequencer _sequencer;
#endif
    private int _disposed;

    private bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    /// <summary>
    /// Initializes a new instance of the <see cref="SpectreConsoleScheduler"/> class.
    /// </summary>
    public SpectreConsoleScheduler()
    {
#if !REACTIVE_SHIM
        _sequencer = new SynchronizationContextSequencer(_synchronizationContext);
#endif
        _thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(_synchronizationContext);
            ThreadId = Environment.CurrentManagedThreadId;
            Start();
        })
        {
            IsBackground = true,
            Name = "SpectreConsoleScheduler"
        };

        _thread.Start();
        _started.Wait();
    }

    /// <summary>
    /// Gets the instance.
    /// </summary>
    /// <value>
    /// The instance.
    /// </value>
    public static ISpectreConsoleScheduler Instance { get; } = new SpectreConsoleScheduler();

    /// <summary>
    /// Gets a value indicating whether this instance is running.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance is running; otherwise, <c>false</c>.
    /// </value>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// Gets the thread identifier.
    /// </summary>
    /// <value>
    /// The thread identifier.
    /// </value>
    public int ThreadId { get; private set; }

    /// <summary>
    /// Gets the synchronization context.
    /// </summary>
    /// <value>
    /// The synchronization context.
    /// </value>
    public SynchronizationContext SynchronizationContext => _synchronizationContext;

    /// <summary>
    /// Starts this instance.
    /// </summary>
    public void Start()
    {
        if (IsRunning)
        {
            return;
        }

        IsRunning = true;
        _synchronizationContext.Post(static state => ((ManualResetEventSlim)state!).Set(), _started);

        try
        {
            _synchronizationContext.Start();
        }
        finally
        {
            IsRunning = false;
        }
    }

    /// <summary>
    /// Stops this instance.
    /// </summary>
    public void Stop()
    {
        if (!IsRunning)
        {
            return;
        }

        IsRunning = false;
        _synchronizationContext.Stop();
    }

    /// <inheritdoc/>
    public Task Sleep(TimeSpan delay, CancellationToken cancellationToken = default) => Task.Delay(delay, cancellationToken);

    /// <inheritdoc/>
    public DateTimeOffset Now =>
#if REACTIVE_SHIM
        DateTimeOffset.UtcNow;
#else
        _sequencer.Now;
#endif

    /// <summary>Gets the monotonic clock timestamp, in Stopwatch frequency units.</summary>
    public long Timestamp =>
#if REACTIVE_SHIM
        Stopwatch.GetTimestamp();
#else
        _sequencer.Timestamp;
#endif

    /// <inheritdoc/>
    public bool CheckAccess() => Environment.CurrentManagedThreadId == ThreadId;

    /// <inheritdoc/>
    public IStopwatch StartStopwatch() => new ConsoleStopwatch();

    /// <inheritdoc/>
    public object? GetService(Type serviceType)
    {
        if (serviceType == null)
        {
            throw new ArgumentNullException(nameof(serviceType));
        }

        return serviceType == typeof(IStopwatchProvider) || serviceType == typeof(IThreadAffineSequencer) ? this : null;
    }

    /// <summary>Schedules a cancellable unit of work on the console thread.</summary>
    /// <param name="item">The work item.</param>
    public void Schedule(IWorkItem item)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (IsDisposed)
        {
            throw new ObjectDisposedException(nameof(SpectreConsoleScheduler));
        }

        if (CheckAccess())
        {
            item.Execute();
        }
        else
        {
#if REACTIVE_SHIM
            _synchronizationContext.Post(static state => ((IWorkItem)state!).Execute(), item);
#else
            _sequencer.Schedule(item);
#endif
        }
    }

    /// <summary>Schedules work at an absolute monotonic timestamp.</summary>
    /// <param name="item">The work item.</param>
    /// <param name="dueTimestamp">The monotonic timestamp, in Stopwatch frequency units.</param>
    public void Schedule(IWorkItem item, long dueTimestamp)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (IsDisposed)
        {
            throw new ObjectDisposedException(nameof(SpectreConsoleScheduler));
        }

#if REACTIVE_SHIM
        var now = Timestamp;
        if (dueTimestamp <= now)
        {
            Schedule(item);
            return;
        }

        var delay = TimeSpan.FromSeconds((dueTimestamp - now) / (double)Stopwatch.Frequency);
        Sequencer.Default.Schedule(item, delay, (_, work) =>
        {
            _synchronizationContext.Post(static state => ((IWorkItem)state!).Execute(), work);
            return EmptyDisposable.Instance;
        });
#else
        _sequencer.Schedule(item, dueTimestamp);
#endif
    }

    /// <summary>Schedules an action on the console thread.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <param name="state">The state.</param>
    /// <param name="action">The action.</param>
    /// <returns>A cancellation handle.</returns>
    public IDisposable Schedule<TState>(TState state, Func<ISequencer, TState, IDisposable> action)
    {
        if (action == null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        var work = new ConsoleWorkItem<TState>(this, state, action);
        Schedule(work);
        return work;
    }

    /// <summary>Schedules an action after a relative delay.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <param name="state">The state.</param>
    /// <param name="dueTime">The delay.</param>
    /// <param name="action">The action.</param>
    /// <returns>A cancellation handle.</returns>
    public IDisposable Schedule<TState>(TState state, TimeSpan dueTime, Func<ISequencer, TState, IDisposable> action)
    {
        if (action == null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        if (dueTime <= TimeSpan.Zero)
        {
            return Schedule(state, action);
        }

        var work = new ConsoleWorkItem<TState>(this, state, action);
        var now = Timestamp;
        var delta = dueTime.TotalSeconds * Stopwatch.Frequency;
        Schedule(work, delta >= long.MaxValue - now ? long.MaxValue : now + (long)delta);
        return work;
    }

    /// <summary>Schedules an action at an absolute time.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <param name="state">The state.</param>
    /// <param name="dueTime">The due time.</param>
    /// <param name="action">The action.</param>
    /// <returns>A cancellation handle.</returns>
    public IDisposable Schedule<TState>(TState state, DateTimeOffset dueTime, Func<ISequencer, TState, IDisposable> action) =>
        Schedule(state, dueTime - Now, action);

    private sealed class ConsoleStopwatch : IStopwatch
    {
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

        public TimeSpan Elapsed => _stopwatch.Elapsed;
    }

    private sealed class ConsoleWorkItem<TState>(SpectreConsoleScheduler scheduler, TState state, Func<ISequencer, TState, IDisposable> action) : IWorkItem, IDisposable
    {
        private readonly OnceDisposable _disposable = new();

        public void Execute()
        {
            if (!_disposable.IsDisposed && !scheduler.IsDisposed)
            {
                _disposable.Disposable = action(scheduler, state);
            }
        }

        public void Dispose() => _disposable.Dispose();
    }

    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        Stop();
        _synchronizationContext.Dispose();
        _started.Dispose();

        if (_thread.IsAlive && !CheckAccess())
        {
            _thread.Join(TimeSpan.FromSeconds(5));
        }
    }
}
