@echo off
rem ===========================================================================
rem  install.bat - one-time and update installation of this project.
rem  Called by the launchers (INSTALL_CMD) or run by hand from the project.
rem    - finds or installs the .NET SDK 8 into tools\dotnet (downloaded once);
rem    - removes old build artifacts of the updated code (bin, obj);
rem    - restores the NuGet dependencies (cached after the first time);
rem    - builds the solution (net48 and net8.0);
rem    - Selenium Manager resolves ChromeDriver when browser tests start.
rem ===========================================================================
setlocal
cd /d "%~dp0.."

echo === install: %cd% ===

rem ---------- 1. .NET SDK 8: always the local copy in tools\dotnet ----------
rem A system-wide SDK may be a different version without the .NET 8 runtime,
rem so the project always uses its own SDK (downloaded only once).
if exist "%cd%\tools\dotnet\dotnet.exe" goto :have_dotnet
echo Installing .NET SDK 8 into tools\dotnet (one time, a few minutes)...
if not exist "%cd%\tools" mkdir "%cd%\tools"
powershell -NoProfile -ExecutionPolicy Bypass -Command "Invoke-WebRequest https://dot.net/v1/dotnet-install.ps1 -OutFile tools\dotnet-install.ps1"
if not exist "%cd%\tools\dotnet-install.ps1" goto :err_download
powershell -NoProfile -ExecutionPolicy Bypass -File "%cd%\tools\dotnet-install.ps1" -Channel 8.0 -InstallDir "%cd%\tools\dotnet"
if not exist "%cd%\tools\dotnet\dotnet.exe" goto :err_sdk

:have_dotnet
set "DOTNET=%cd%\tools\dotnet\dotnet.exe"
"%DOTNET%" --version
if errorlevel 1 goto :err_sdk

rem ---------- 2. old build artifacts are removed, dependencies stay ----------
echo Removing old build artifacts (bin, obj)...
if exist "%cd%\src\AutoTests\bin" rd /s /q "%cd%\src\AutoTests\bin"
if exist "%cd%\src\AutoTests\obj" rd /s /q "%cd%\src\AutoTests\obj"

rem ---------- 3. dependencies (downloaded only the first time) ----------
echo Restoring NuGet packages...
"%DOTNET%" restore AutoTests.sln
if errorlevel 1 goto :err_restore

rem ---------- 4. build ----------
echo Building the solution (net48 + net8.0)...
"%DOTNET%" build AutoTests.sln -c Release --no-restore
if errorlevel 1 goto :err_build

echo.
echo === Installation finished ===
exit /b 0

:err_download
echo ERROR: could not download dotnet-install.ps1. Check the internet connection.
exit /b 1
:err_sdk
echo ERROR: the .NET SDK is missing or broken. See the messages above.
exit /b 1
:err_restore
echo ERROR: NuGet restore failed. See the messages above.
exit /b 1
:err_build
echo ERROR: build failed. See the messages above.
exit /b 1
