@echo off
chcp 65001 >nul
rem ===========================================================================
rem  start.bat - run the tests with a choice menu.
rem  Called by the launchers (START_CMD) or run by hand from the project folder.
rem ===========================================================================
setlocal
cd /d "%~dp0.."

if not exist "%cd%\tools\dotnet\dotnet.exe" goto :err_dotnet
set "DOTNET=%cd%\tools\dotnet\dotnet.exe"

:menu
echo.
echo ============================================================
echo  Automated testing of web applications - test runner
echo ============================================================
echo  What should be run?
echo    [1] All tests (Lab1-Lab8 and Ind1)
echo    [2] Lab 1  - tests 1-3
echo    [3] Lab 2  - tests 4-6
echo    [4] Lab 3  - tests 7-9
echo    [5] Lab 4  - tests 10-12
echo    [6] Lab 5  - tests 13-15
echo    [7] Lab 6  - tests 16-18
echo    [8] Lab 7  - tests 19-21
echo    [9] Lab 8  - test 22
echo    [I] Ind1   - 5 unit tests + 5 drom.ru browser tests
echo    [C] Custom - type any part of a test name
echo    [Q] Quit
echo.
set "CHOICE="
set /p "CHOICE=Your choice: "
if /i "%CHOICE%"=="Q" exit /b 0
set "FILTER_EXPR="
if "%CHOICE%"=="1" goto :mode
if "%CHOICE%"=="2" set "FILTER_EXPR=FullyQualifiedName~Lab1"
if "%CHOICE%"=="3" set "FILTER_EXPR=FullyQualifiedName~Lab2"
if "%CHOICE%"=="4" set "FILTER_EXPR=FullyQualifiedName~Lab3"
if "%CHOICE%"=="5" set "FILTER_EXPR=FullyQualifiedName~Lab4"
if "%CHOICE%"=="6" set "FILTER_EXPR=FullyQualifiedName~Lab5"
if "%CHOICE%"=="7" set "FILTER_EXPR=FullyQualifiedName~Lab6"
if "%CHOICE%"=="8" set "FILTER_EXPR=FullyQualifiedName~Lab7"
if "%CHOICE%"=="9" set "FILTER_EXPR=FullyQualifiedName~Lab8"
if /i "%CHOICE%"=="I" set "FILTER_EXPR=FullyQualifiedName~Ind1"
if /i "%CHOICE%"=="C" goto :custom
if not defined FILTER_EXPR goto :menu
goto :mode

:custom
set "SUB="
set /p "SUB=Any part of a test name (for example Test22 or TextBox): "
if "%SUB%"=="" goto :menu
set "FILTER_EXPR=FullyQualifiedName~%SUB%"
goto :mode

:mode
echo.
echo  Lab 8 requires a visible browser and manual reCAPTCHA.
echo  Show the browser while the tests run?
echo    [1] Yes - watch the tests
echo    [2] No  - headless, faster
echo.
set "MODE="
set /p "MODE=Your choice (1/2): "
set "AUTO_TESTS_HEADLESS=0"
if "%MODE%"=="2" set "AUTO_TESTS_HEADLESS=1"

rem Remove driver files left by older versions; Selenium Manager chooses the driver.
for %%F in (net8.0 net48) do if exist "%cd%\src\AutoTests\bin\Release\%%F\chromedriver.exe" del /q "%cd%\src\AutoTests\bin\Release\%%F\chromedriver.exe"

if not exist "%cd%\data" mkdir "%cd%\data"
set "AUTO_TESTS_ARTIFACTS=%cd%\data\browser\artifacts"

echo.
echo === Running tests. Progress appears after each test finishes. ===
echo === Results: data\browser and data\unit ===
set "FAILED=0"
call :run_project "src\AutoTests\AutoTests.csproj" "%cd%\data\browser"
if errorlevel 1 set "FAILED=1"
for %%N in (2 3 4 5 6 7 8 9) do if "%CHOICE%"=="%%N" goto :show_summary
call :run_project "independent\Ind1\Ind1.Tests\Ind1.Tests.csproj" "%cd%\data\unit"
if errorlevel 1 set "FAILED=1"

:show_summary
echo.
if "%FAILED%"=="0" (
  echo === Test commands completed. Check Passed, Failed and Skipped above. ===
) else (
  echo === Some tests FAILED - see the output above and data\browser or data\unit ===
)
pause
exit /b %FAILED%

:run_project
echo.
echo === Starting project: %~1 ===
echo === A browser test can take a while; please wait for its result. ===
if "%FILTER_EXPR%"=="" (
  "%DOTNET%" test "%~1" -c Release -f net8.0 --logger "console;verbosity=normal" --logger "trx" --results-directory "%~2"
) else (
  echo === Filter: %FILTER_EXPR% ===
  "%DOTNET%" test "%~1" -c Release -f net8.0 --filter "%FILTER_EXPR%" --logger "console;verbosity=normal" --logger "trx" --results-directory "%~2"
)
exit /b %ERRORLEVEL%

:err_dotnet
echo ERROR: .NET SDK not found in tools\dotnet.
echo Run scripts\install.bat first - it installs everything (one time).
pause
exit /b 1
