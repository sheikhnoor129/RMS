@echo off
title Property Rental Management System - Runner
color 0A
cls
echo ============================================================
echo   PROPERTY RENTAL MANAGEMENT SYSTEM - Application Runner
echo ============================================================
echo.
echo Checking dotnet environment...
where dotnet >nul 2>&1
if %errorlevel% neq 0 (
    echo [ERROR] .NET SDK is not installed or not in PATH.
    echo Please install the .NET SDK from https://dotnet.microsoft.com/
    pause
    exit /b 1
)

echo [OK] .NET SDK detected.
echo.
echo Starting the application in the background...
start "" dotnet run --project RentalManagement.WindowsApp
echo.
echo [SUCCESS] Launched the application runner.
echo You can close this console window or press any key to exit.
timeout /t 5 >nul
exit /b 0
