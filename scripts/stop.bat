@echo off
rem ===========================================================================
rem  stop.bat - stop test runs that are still active. Called by the launchers
rem  (STOP_CMD) before an update. Safe to run when nothing is running.
rem ===========================================================================
taskkill /f /im testhost.exe >nul 2>&1
taskkill /f /im chromedriver.exe >nul 2>&1
powershell -NoProfile -Command "Get-CimInstance Win32_Process | Where-Object { $_.Name -eq 'dotnet.exe' -and $_.CommandLine -like '*testhost*' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }" >nul 2>&1
exit /b 0
