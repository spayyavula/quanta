@echo off
setlocal
echo ============================================
echo   Quanta - Build and Package
echo ============================================
echo.

set PUBLISH_DIR=build\publish
set INSTALLER_DIR=build\installer
set PROJECT=src\Quanta.App\Quanta.App.csproj

:: Clean previous builds
echo [1/3] Cleaning previous builds...
if exist build rmdir /s /q build
mkdir %PUBLISH_DIR%
mkdir %INSTALLER_DIR%

:: Publish self-contained
echo [2/3] Publishing self-contained application...
dotnet publish %PROJECT% -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o %PUBLISH_DIR%

if errorlevel 1 (
    echo.
    echo ERROR: Build failed!
    exit /b 1
)

echo.
echo Build successful! Output: %PUBLISH_DIR%\Quanta.exe
echo.

:: Check for Inno Setup
where iscc >nul 2>&1
if errorlevel 1 (
    echo [3/3] Inno Setup not found - skipping installer creation.
    echo       To create an installer:
    echo         1. Download Inno Setup from https://jrsoftware.org/isinfo.php
    echo         2. Add it to PATH
    echo         3. Run: iscc installer\QuantaSetup.iss
    echo.
    echo       Or distribute the exe directly from: %PUBLISH_DIR%\Quanta.exe
) else (
    echo [3/3] Creating installer with Inno Setup...
    iscc installer\QuantaSetup.iss
    if errorlevel 1 (
        echo ERROR: Installer creation failed!
        exit /b 1
    )
    echo.
    echo Installer created: %INSTALLER_DIR%\QuantaSetup-1.0.0.exe
)

echo.
echo ============================================
echo   Build complete!
echo ============================================
echo.
echo Distributable files:
echo   EXE: %PUBLISH_DIR%\Quanta.exe
if exist %INSTALLER_DIR%\QuantaSetup-1.0.0.exe (
    echo   Installer: %INSTALLER_DIR%\QuantaSetup-1.0.0.exe
)
echo.
