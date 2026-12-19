$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$cscPath = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (-not (Test-Path $cscPath)) {
    throw "C# compiler not found at: $cscPath"
}

$outputExe = Join-Path $scriptDir "DeskSwitch.exe"
$sources = Get-ChildItem -Path (Join-Path $scriptDir "src") -Filter "*.cs" | Sort-Object Name | ForEach-Object { $_.FullName }

if (-not $sources -or $sources.Count -eq 0) {
    throw "No C# source files found in src\"
}

$argsList = @(
    "/nologo",
    "/target:winexe",
    "/optimize+",
    "/platform:anycpu",
    "/utf8output",
    "/out:$outputExe",
    "/reference:System.dll",
    "/reference:System.Drawing.dll",
    "/reference:System.Windows.Forms.dll",
    "/reference:System.Xml.dll"
) + $sources

Write-Host "Building DeskSwitch.exe..." -ForegroundColor Cyan
& $cscPath @argsList

if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}

Write-Host "Build succeeded: $outputExe" -ForegroundColor Green
