@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0.."
echo Building one report for Lab1-Lab8 and Ind1. Chrome windows will open.
echo Lab8: report mode records the CAPTCHA limitation without waiting.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-reports.ps1"
set "RC=%ERRORLEVEL%"
echo.
echo Report process finished with exit code %RC%. See data\reports.
pause
exit /b %RC%
