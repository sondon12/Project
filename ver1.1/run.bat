@echo off
cd /d "%~dp0"
if not exist "StudyOrganizer.exe" (
    echo Building StudyOrganizer.exe...
    powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1"
    if errorlevel 1 (
        echo.
        echo Build failed.
        pause
        exit /b 1
    )
)
start "" "%~dp0StudyOrganizer.exe"
