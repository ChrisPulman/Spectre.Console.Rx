[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string] $PackageDirectory,

    [Parameter(Mandatory)]
    [string] $PackageVersion,

    [string] $SafeSign = 'safesign'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Read-PackageBinaries {
    param(
        [IO.FileInfo] $Package,
        [string] $PackageId,
        [IO.DirectoryInfo] $ScratchDirectory,
        [switch] $VerifySignature
    )

    $dependencyHash = $null
    $ownedCount = 0
    $archive = [IO.Compression.ZipFile]::OpenRead($Package.FullName)
    try {
        if ($null -eq $archive.GetEntry("$PackageId.nuspec")) {
            throw "Missing $PackageId.nuspec in $($Package.Name)."
        }
        if (!$VerifySignature -and $null -ne $archive.GetEntry('.signature.p7s')) {
            throw "Expected an unsigned input package: $($Package.Name)."
        }

        foreach ($entry in $archive.Entries) {
            $extension = [IO.Path]::GetExtension($entry.Name)
            if ($extension -notin '.dll', '.exe') {
                continue
            }

            $isOwned = $entry.Name -ceq "$PackageId.dll"
            $isDependency = $PackageId -ceq 'Spectre.Console.Rx.SourceGenerator' -and
                $entry.FullName -ceq 'analyzers/dotnet/cs/System.Text.Json.dll'

            if ($isOwned) {
                $ownedCount++
                if (!$VerifySignature) {
                    continue
                }
            }
            elseif (!$isDependency) {
                throw "Unexpected binary $($entry.FullName) in $($Package.Name)."
            }

            $extracted = Join-Path $ScratchDirectory.FullName ([guid]::NewGuid().ToString('N') + $extension)
            try {
                [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $extracted)
                $signature = Get-AuthenticodeSignature -LiteralPath $extracted
                if ($signature.Status -ne 'Valid') {
                    throw "Invalid Authenticode signature on $($entry.FullName) in $($Package.Name): $($signature.Status)."
                }

                if ($isDependency) {
                    # SafeSign skips already-signed binaries. Check the dependency
                    # before signing and require the identical bytes afterward.
                    $dependencyHash = (Get-FileHash -LiteralPath $extracted -Algorithm SHA256).Hash
                }
                else {
                    $fingerprint = $signature.SignerCertificate.GetCertHashString(
                        [Security.Cryptography.HashAlgorithmName]::SHA256)
                    if ($fingerprint -ne $expectedFingerprint -or $null -eq $signature.TimeStamperCertificate) {
                        throw "Signer or timestamp verification failed for $($entry.FullName) in $($Package.Name)."
                    }
                }
            }
            finally {
                if ([IO.File]::Exists($extracted)) {
                    [IO.File]::Delete($extracted)
                }
            }
        }
    }
    finally {
        $archive.Dispose()
    }

    if ($ownedCount -eq 0) {
        throw "No $PackageId.dll assemblies found in $($Package.Name)."
    }
    if ($PackageId -ceq 'Spectre.Console.Rx.SourceGenerator' -and !$dependencyHash) {
        throw "Missing System.Text.Json.dll in $($Package.Name)."
    }

    return $dependencyHash
}

foreach ($name in 'CERTUM_USER_ID', 'CERTUM_OTP_URI', 'CERTUM_CERT_FINGERPRINT') {
    if ([string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($name))) {
        throw "Missing $name in the release signing environment."
    }
}

$expectedFingerprint = ($env:CERTUM_CERT_FINGERPRINT -replace '[\s:]', '').ToUpperInvariant()
if ($expectedFingerprint -notmatch '\A[0-9a-fA-F]{64}\z') {
    throw 'CERTUM_CERT_FINGERPRINT must be a SHA-256 certificate fingerprint.'
}
$env:CERTUM_CERT_FINGERPRINT = $expectedFingerprint
if ($env:GITHUB_ACTIONS -eq 'true') {
    Write-Output "::add-mask::$expectedFingerprint"
}

# Match the TOTP algorithm used by the reference release workflow when omitted.
if ($env:CERTUM_OTP_URI -like 'otpauth://*' -and $env:CERTUM_OTP_URI -notmatch '[?&]algorithm=') {
    $env:CERTUM_OTP_URI += '&algorithm=SHA1'
    if ($env:GITHUB_ACTIONS -eq 'true') {
        Write-Output "::add-mask::$env:CERTUM_OTP_URI"
    }
}

$packages = @(Get-ChildItem -LiteralPath $PackageDirectory -Filter '*.nupkg' -File | Sort-Object Name)
if ($packages.Count -eq 0) {
    throw "No NuGet packages found in $PackageDirectory."
}

$scratch = [IO.Directory]::CreateTempSubdirectory('spectre-sign-')
try {
    $dependencyHashes = @{}
    $packageIds = @{}
    $suffix = ".$PackageVersion.nupkg"
    foreach ($package in $packages) {
        if (!$package.Name.EndsWith($suffix, [StringComparison]::OrdinalIgnoreCase)) {
            throw "Unexpected package filename for version ${PackageVersion}: $($package.Name)."
        }

        $packageId = $package.Name.Substring(0, $package.Name.Length - $suffix.Length)
        if ($packageId -cnotmatch '\ASpectre\.Console\.Rx(?:\.[A-Za-z]+)*\z') {
            throw "Unexpected package ID: $packageId."
        }

        $packageIds.Add($package.Name, $packageId)
        $dependencyHashes.Add($package.Name, (Read-PackageBinaries $package $packageId $scratch))
    }

    # SafeSign Authenticode-signs unsigned PE payloads before author-signing
    # the archive. Preflight above allows only our DLLs and a signed dependency.
    $paths = @($packages.FullName)
    & $SafeSign sign @paths --provider certum --hash SHA256 --timestamp-url 'http://time.certum.pl'
    if ($LASTEXITCODE -ne 0) {
        throw "SafeSign failed with exit code $LASTEXITCODE."
    }

    foreach ($package in $packages) {
        $dependencyHash = Read-PackageBinaries $package $packageIds[$package.Name] $scratch -VerifySignature
        if ($dependencyHash -ne $dependencyHashes[$package.Name]) {
            throw "The third-party binary changed in $($package.Name)."
        }

        $verification = dotnet nuget verify $package.FullName --all --certificate-fingerprint $expectedFingerprint --verbosity detailed 2>&1
        $exitCode = $LASTEXITCODE
        $verification | Write-Output
        # NuGet can warn about a missing or untrusted timestamp without failing.
        if ($exitCode -ne 0 -or $verification -match '\bNU302[78]\b') {
            throw "NuGet signature verification failed for $($package.Name)."
        }
    }
}
finally {
    $scratch.Delete()
}
