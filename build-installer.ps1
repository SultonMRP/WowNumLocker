$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

Write-Host "Publishing self-contained exe..."
dotnet publish -c Release
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$iscc = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $iscc) {
    Write-Error "Inno Setup 6 is not installed. In VS Code run task 'install-inno-setup', or: winget install --id JRSoftware.InnoSetup -e"
    exit 1
}

Write-Host "Building installer with $iscc ..."
& $iscc "$root\setup.iss"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$setup = Join-Path $root "installer\WoW-NumLocker-Setup.exe"
Write-Host "Installer: $setup"
