<#
.SYNOPSIS
    Generate SHA-256 checksums manifest for release artifacts (goreleaser format: <hash>  <filename>).

.DESCRIPTION
    Used by P6-2 release flow. The generated checksums.txt uses the same format as the
    official subs-check kernel checksums.txt and can be parsed by ChecksumHelper.ParseHash
    in the GUI. Scans publish dir for .exe/.dll/.zip/.7z/.tar/.gz, excluding runtime data
    and the manifest itself. ASCII-only source for compatibility with PowerShell 5.1 and 7.

.PARAMETER PublishDir
    Publish output directory. Defaults to bin/Release/net10.0-windows/win-x64/publish.

.PARAMETER OutFile
    Output manifest path. Defaults to <PublishDir>/checksums.txt.

.EXAMPLE
    pwsh scripts/generate-checksums.ps1
    pwsh scripts/generate-checksums.ps1 -PublishDir ./out -OutFile ./out/checksums.txt
#>
[CmdletBinding()]
param(
    [string]$PublishDir = "",
    [string]$OutFile = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($PublishDir)) {
    $PublishDir = Join-Path $repoRoot "bin/Release/net10.0-windows/win-x64/publish"
}
if (-not [System.IO.Path]::IsPathRooted($PublishDir)) {
    $PublishDir = Join-Path $repoRoot $PublishDir
}
if (-not (Test-Path -LiteralPath $PublishDir -PathType Container)) {
    throw "Publish directory not found: $PublishDir. Run dotnet publish -c Release first."
}

if ([string]::IsNullOrWhiteSpace($OutFile)) {
    $OutFile = Join-Path $PublishDir "checksums.txt"
}
if (-not [System.IO.Path]::IsPathRooted($OutFile)) {
    $OutFile = Join-Path $repoRoot $OutFile
}

$extensions = @(".exe", ".dll", ".zip", ".7z", ".tar", ".gz")
$files = Get-ChildItem -LiteralPath $PublishDir -File |
    Where-Object {
        $ext = $_.Extension.ToLowerInvariant()
        ($extensions -contains $ext) -and
        ($_.Name -ne [System.IO.Path]::GetFileName($OutFile))
    } |
    Sort-Object Name

if ($files.Count -eq 0) {
    throw "No hashable artifacts found in $PublishDir."
}

$lines = New-Object System.Collections.Generic.List[string]
foreach ($f in $files) {
    $hash = (Get-FileHash -LiteralPath $f.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    # goreleaser format: two spaces between hash and filename
    $lines.Add(("$hash  " + $f.Name))
    Write-Host ("  {0}  {1}" -f $hash, $f.Name)
}

$dir = Split-Path -Parent $OutFile
if (-not (Test-Path -LiteralPath $dir -PathType Container)) {
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
}
[System.IO.File]::WriteAllLines($OutFile, $lines, (New-Object System.Text.UTF8Encoding($false)))
Write-Host ("Checksums written: {0} ({1} files)" -f $OutFile, $files.Count)
