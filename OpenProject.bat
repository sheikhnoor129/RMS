@echo off
title Rental Management System - Launcher
color 0B

:start_menu
cls
echo ============================================================
echo   RENTAL MANAGEMENT SYSTEM - Project Launcher
echo ============================================================
echo.

set "VS_PATH="
set "HAS_CURSOR=0"
set "HAS_CODE=0"

:: ─── 1. Detect Visual Studio 2022/2019/2017 via standard paths ───
for %%E in (Community Professional Enterprise) do (
    if exist "C:\Program Files\Microsoft Visual Studio\2022\%%E\Common7\IDE\devenv.exe" (
        set "VS_PATH=C:\Program Files\Microsoft Visual Studio\2022\%%E\Common7\IDE\devenv.exe"
        echo [OK] Found Visual Studio 2022 %%E
        goto :launch_vs
    )
    if exist "C:\Program Files (x86)\Microsoft Visual Studio\2019\%%E\Common7\IDE\devenv.exe" (
        set "VS_PATH=C:\Program Files (x86)\Microsoft Visual Studio\2019\%%E\Common7\IDE\devenv.exe"
        echo [OK] Found Visual Studio 2019 %%E
        goto :launch_vs
    )
    if exist "C:\Program Files (x86)\Microsoft Visual Studio\2017\%%E\Common7\IDE\devenv.exe" (
        set "VS_PATH=C:\Program Files (x86)\Microsoft Visual Studio\2017\%%E\Common7\IDE\devenv.exe"
        echo [OK] Found Visual Studio 2017 %%E
        goto :launch_vs
    )
)

:: ─── 2. Try vswhere fallback ───
if exist "C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe" (
    for /f "usebackq delims=" %%i in (`"C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe" -latest -property productPath`) do (
        set "VS_PATH=%%i"
        echo [OK] Found Visual Studio via vswhere: %%i
        goto :launch_vs
    )
)

:: ─── 3. Detect other editors (Cursor and VS Code) ───
where cursor >nul 2>nul
if %errorlevel% equ 0 (
    set "HAS_CURSOR=1"
)
where code >nul 2>nul
if %errorlevel% equ 0 (
    set "HAS_CODE=1"
)

:: ─── 4. Visual Studio not found menu ───
echo [INFO] Visual Studio IDE was not detected in standard installation paths.
echo.
echo Please choose an option below to open or run the project:
echo ------------------------------------------------------------

set "MENU_INDEX=1"
set "OPTION_CURSOR="
set "OPTION_CODE="
set "OPTION_EXPLORER="
set "OPTION_HELP="
set "OPTION_EXIT="

if "%HAS_CURSOR%"=="1" (
    echo   [%MENU_INDEX%] Open in Cursor ^(AI Code Editor^)
    set "OPTION_CURSOR=%MENU_INDEX%"
    set /a MENU_INDEX+=1
)
if "%HAS_CODE%"=="1" (
    echo   [%MENU_INDEX%] Open in Visual Studio Code
    set "OPTION_CODE=%MENU_INDEX%"
    set /a MENU_INDEX+=1
)
echo   [%MENU_INDEX%] Open Project Folder in Windows Explorer
set "OPTION_EXPLORER=%MENU_INDEX%"
set /a MENU_INDEX+=1

echo   [%MENU_INDEX%] How to install Visual Studio 2022 ^(Recommended^)
set "OPTION_HELP=%MENU_INDEX%"
set /a MENU_INDEX+=1

echo   [%MENU_INDEX%] Exit
set "OPTION_EXIT=%MENU_INDEX%"

echo ------------------------------------------------------------
echo.

set /p CHOICE="Enter your choice (1-%MENU_INDEX%): "

if "%CHOICE%"=="" goto :invalid_choice

if "%CHOICE%"=="%OPTION_CURSOR%" goto :open_cursor
if "%CHOICE%"=="%OPTION_CODE%" goto :open_code
if "%CHOICE%"=="%OPTION_EXPLORER%" goto :open_explorer
if "%CHOICE%"=="%OPTION_HELP%" goto :show_help
if "%CHOICE%"=="%OPTION_EXIT%" exit /b 0

:invalid_choice
echo.
echo [ERROR] Invalid choice. Please try again.
pause
goto :start_menu

:open_cursor
echo.
echo Opening project in Cursor...
start "" cursor "%~dp0"
exit /b 0

:open_code
echo.
echo Opening project in Visual Studio Code...
start "" code "%~dp0"
exit /b 0

:open_explorer
echo.
echo Opening project folder in Windows Explorer...
explorer "%~dp0"
exit /b 0

:show_help
cls
echo ============================================================
echo   HOW TO INSTALL VISUAL STUDIO 2022
echo ============================================================
echo.
echo 1. Download Visual Studio 2022 Community (Free) from:
echo    https://visualstudio.microsoft.com/downloads/
echo.
echo 2. During installation, make sure to select the workload:
echo    "[X] .NET desktop development"
echo    (This installs the WinForms designer and necessary compilers)
echo.
echo 3. Once installed, re-run this launcher or double click
echo    RentalManagement.sln directly.
echo.
echo Press any key to return to the menu...
pause >nul
goto :start_menu

:launch_vs
echo.
set "SLN_FILE=%~dp0RentalManagement.sln"
if not exist "%SLN_FILE%" (
    echo [ERROR] Solution file not found at:
    echo         %SLN_FILE%
    echo.
    pause
    exit /b 1
)

echo [OK] Solution found: %SLN_FILE%
echo Opening in Visual Studio...
start "" "%VS_PATH%" "%SLN_FILE%"
timeout /t 3 /nobreak >nul
exit /b 0
