@echo off
rem Runs the OneNoteTextGrab app. Prefers the built EXE if present, otherwise falls back to dotnet run.
set SCRIPT_DIR=%~dp0
set EXE_PATH=%SCRIPT_DIR%bin\Debug\net8.0-windows\OneNoteTextGrab.exe
set PROJ_PATH=%SCRIPT_DIR%OneNoteTextGrab.csproj

if exist "%EXE_PATH%" (
  echo Launching built EXE: "%EXE_PATH%"
  start "" "%EXE_PATH%"
  exit /b 0
)

if exist "%PROJ_PATH%" (
  echo Built EXE not found — running via dotnet run
  dotnet run --project "%PROJ_PATH%"
  exit /b %ERRORLEVEL%
)

echo Cannot find project file or built exe. Ensure you're running this from the repository root.
exit /b 1
