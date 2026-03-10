<#
Runs the OneNoteTextGrab app. Prefers the built EXE if present, otherwise falls back to `dotnet run`.
Usage: Right-click -> Run with PowerShell, or from PowerShell:
  .\runapp.ps1
#>

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$exePath = Join-Path $scriptDir 'bin\Debug\net8.0-windows\OneNoteTextGrab.exe'
$projPath = Join-Path $scriptDir 'OneNoteTextGrab.csproj'

if (Test-Path $exePath) {
    Write-Host "Launching built EXE: $exePath"
    Start-Process -FilePath $exePath
    exit 0
}

if (Test-Path $projPath) {
    Write-Host "Built EXE not found — running via dotnet run"
    dotnet run --project $projPath
    exit $LASTEXITCODE
}

Write-Error "Cannot find project file or built exe. Ensure you're running this script from the repository root."
