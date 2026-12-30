@echo off
setlocal

cd /d "%~dp0"

if not defined RIMWORLD_GAME_DIR (
    for %%I in ("%~dp0..\..") do set "RIMWORLD_GAME_DIR=%%~fI"
)

if not exist "%RIMWORLD_GAME_DIR%\Assembly-CSharp.dll" (
    echo [ERROR] Assembly-CSharp.dll was not found:
    echo         %RIMWORLD_GAME_DIR%
    echo Set RIMWORLD_GAME_DIR to your RimWorld 1.7 installation directory.
    exit /b 1
)

if not exist "%RIMWORLD_GAME_DIR%\UnityStubs.dll" (
    echo [ERROR] UnityStubs.dll was not found:
    echo         %RIMWORLD_GAME_DIR%
    exit /b 1
)

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] .NET SDK 10 or later is required.
    exit /b 1
)

echo Building Better Scenario Research and Tech Level Options for RimWorld 1.7...
dotnet build "Source\ScenarioFactionTechLevel\ScenarioFactionTechLevel.csproj" --configuration Release --nologo "-p:ReferenceRoot=%RIMWORLD_GAME_DIR%"
if errorlevel 1 (
    echo [ERROR] Build failed.
    exit /b 1
)

if not exist "1.7\Assemblies\ScenarioFactionTechLevel.dll" (
    echo [ERROR] Build completed without producing the expected DLL.
    exit /b 1
)

echo [SUCCESS] Build completed: 1.7\Assemblies\ScenarioFactionTechLevel.dll
exit /b 0
