[CmdletBinding()]
param(
    [ValidateSet('major', 'minor', 'patch')]
    [string] $Bump = 'major',

    [ValidateSet('none', 'alpha', 'beta', 'rc')]
    [string] $Channel = 'none',

    [Parameter(Mandatory)]
    [ValidatePattern('\A(?:0|[1-9][0-9]*)\.(?:0|[1-9][0-9]*)\z')]
    [string] $MinimumMajorMinor
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$tags = @(git tag --list)
if ($LASTEXITCODE -ne 0) {
    throw 'Could not read release tags.'
}

# Released versions use unprefixed tags, including the last stable tag, 2.0.7.
$latestStable = $tags |
    Where-Object { $_ -cmatch '\A(?:0|[1-9][0-9]*)(?:\.(?:0|[1-9][0-9]*)){2}\z' } |
    ForEach-Object { [version] $_ } |
    Sort-Object -Descending |
    Select-Object -First 1

if ($null -eq $latestStable) {
    $latestStable = [version] '0.0.0'
}

$core = switch ($Bump) {
    'major' { [version]::new(($latestStable.Major + 1), 0, 0) }
    'minor' { [version]::new($latestStable.Major, ($latestStable.Minor + 1), 0) }
    'patch' { [version]::new($latestStable.Major, $latestStable.Minor, ($latestStable.Build + 1)) }
}

$floor = [version] "$MinimumMajorMinor.0"
if ($core -lt $floor) {
    $core = $floor
}

$releaseVersion = $core.ToString(3)
if ($Channel -ne 'none') {
    $prefix = "$releaseVersion-$Channel."
    $pattern = '\A' + [regex]::Escape($prefix) + '(0|[1-9][0-9]*)\z'
    $highest = 0
    foreach ($tag in $tags) {
        if ($tag -cmatch $pattern) {
            $highest = [Math]::Max($highest, [int] $Matches[1])
        }
    }
    $releaseVersion = $prefix + ($highest + 1)
}

if ($tags -ccontains $releaseVersion) {
    throw "Release tag $releaseVersion already exists."
}

$releaseVersion
