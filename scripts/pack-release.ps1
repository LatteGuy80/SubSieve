<#
.SYNOPSIS
    Pack SubSieve GUI + subs-check kernel + default config + runtime assets into a ready-to-use zip.
.DESCRIPTION
    Output: SubSieve-win-x64-full.zip
      SubSieve.exe, subs-check.exe, kernel-version.txt, config/config.yaml,
      output/* (Sub-Store runtime + override templates), README.txt
#>
param(
    [string]$PublishDir = "bin/Release/net10.0-windows/win-x64/publish",
    [string]$RuntimeDir = "bin/Debug/net10.0-windows",
    [string]$KernelVersion = "1.6.6-910c90d",
    [string]$OutFile = ""
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$PublishDir = Join-Path $repo $PublishDir
$RuntimeDir = Join-Path $repo $RuntimeDir
if ([string]::IsNullOrWhiteSpace($OutFile)) {
    $OutFile = Join-Path (Split-Path -Parent $PublishDir) "SubSieve-win-x64-full.zip"
} elseif (-not [System.IO.Path]::IsPathRooted($OutFile)) {
    $OutFile = Join-Path $repo $OutFile
}

$exe = Join-Path $PublishDir "SubSieve.exe"
$kernel = Join-Path $RuntimeDir "subs-check.exe"
$config = Join-Path $RuntimeDir "config/config.yaml"
if (-not (Test-Path $exe))    { throw "Missing main exe: $exe (run dotnet publish first)" }
if (-not (Test-Path $kernel)) { throw "Missing kernel: $kernel" }
if (-not (Test-Path $config)) { throw "Missing default config: $config" }

$stage = Join-Path $repo ".workbuddy/pack-stage"
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Path $stage -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage "config") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage "output") -Force | Out-Null

Copy-Item $exe    (Join-Path $stage "SubSieve.exe") -Force
Copy-Item $kernel (Join-Path $stage "subs-check.exe") -Force
Copy-Item $config (Join-Path $stage "config/config.yaml") -Force
[System.IO.File]::WriteAllText((Join-Path $stage "kernel-version.txt"), $KernelVersion, (New-Object System.Text.UTF8Encoding($false)))

$outSrc = Join-Path $RuntimeDir "output"
if (Test-Path $outSrc) {
    Get-ChildItem $outSrc -File | Where-Object {
        $_.Name -ne 'sub-store.log' -and $_.Extension -in @('.exe', '.js', '.json', '.yaml')
    } | ForEach-Object { Copy-Item $_.FullName (Join-Path $stage ("output/" + $_.Name)) -Force }
}

$nl = "`r`n"
$readme = ("SubSieve - ready-to-use pack (kernel " + $KernelVersion + ")" + $nl +
    "==================================================" + $nl + $nl +
    "Unzip and double-click SubSieve.exe. No .NET runtime needed." + $nl + $nl +
    "Contents:" + $nl +
    "  SubSieve.exe        GUI main program (single-file, self-contained)" + $nl +
    "  subs-check.exe      subs-check kernel (bundled)" + $nl +
    "  kernel-version.txt  kernel version tag" + $nl +
    "  config\config.yaml  default config (subscriptions pre-filled)" + $nl +
    "  output\             Sub-Store runtime + override templates" + $nl + $nl +
    "Quick start:" + $nl +
    "  1. Run SubSieve.exe" + $nl +
    "  2. Click [Start Kernel], wait for one round (first run ~5-10 min)" + $nl +
    "  3. Click [Copy Subscription], add it in v2rayN and update" + $nl + $nl +
    "v2rayN subscription URL: http://127.0.0.1:8199/base64.txt" + $nl +
    "(Do NOT use all.yaml - that is Clash YAML and v2rayN cannot import it.)" + $nl + $nl +
    "Project: https://github.com/LatteGuy80/SubSieve" + $nl +
    "Kernel:  https://github.com/beck-8/subs-check" + $nl)
[System.IO.File]::WriteAllText((Join-Path $stage "README.txt"), $readme, (New-Object System.Text.UTF8Encoding($false)))

if (Test-Path $OutFile) { Remove-Item $OutFile -Force }
$parent = Split-Path -Parent $OutFile
if (-not (Test-Path $parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $OutFile -CompressionLevel Optimal

$size = (Get-Item $OutFile).Length
$mb = [math]::Round($size / 1MB, 1)
Write-Host "Packed: $OutFile ($mb MB)"
