@echo off
chcp 65001 >nul
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0..\scripts\publish-new-repository.ps1"
set "RC=%ERRORLEVEL%"
echo.
echo Publication process finished with exit code %RC%.
pause
exit /b %RC%
