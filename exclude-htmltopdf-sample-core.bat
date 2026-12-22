@echo off
REM ====================================================================
REM Batch file to exclude HTML to PDF sample from EJ2 Core Sample Browser
REM Compatible with Windows 7, 8, 10, 11, and Windows Server editions
REM All-in-one script - no separate PowerShell file needed
REM ====================================================================
setlocal enabledelayedexpansion

REM Change working directory to the script's own folder (fixes admin mode path issue)
cd /d "%~dp0"

echo.
echo ========================================================
echo Excluding HTML to PDF Sample from EJ2 Core Sample Browser
echo ========================================================
echo.

REM Check if PowerShell is available
where powershell >nul 2>nul
if %errorlevel% neq 0 (
    echo [ERROR] PowerShell is required but not found. Please install PowerShell.
    echo.
    pause
    exit /b 1
)

REM Delete the physical files
echo Step 1: Deleting physical files...
if exist "Controllers\PDF\HtmltoPDFController.cs" (
    del /F /Q "Controllers\PDF\HtmltoPDFController.cs" 2>nul
    if !errorlevel! equ 0 (
        echo   [OK] Deleted: Controllers\PDF\HtmltoPDFController.cs
    ) else (
        echo   [WARN] Could not delete Controllers\PDF\HtmltoPDFController.cs
    )
) else (
    echo   [INFO] File not found: Controllers\PDF\HtmltoPDFController.cs
)

if exist "Views\PDF\HtmltoPDF.cshtml" (
    del /F /Q "Views\PDF\HtmltoPDF.cshtml" 2>nul
    if !errorlevel! equ 0 (
        echo   [OK] Deleted: Views\PDF\HtmltoPDF.cshtml
    ) else (
        echo   [WARN] Could not delete Views\PDF\HtmltoPDF.cshtml
    )
) else (
    echo   [INFO] File not found: Views\PDF\HtmltoPDF.cshtml
)
echo.

REM Update configuration files using PowerShell
echo Step 2: Updating configuration files...
echo.

REM Create temporary PowerShell script
set "TEMP_PS_SCRIPT=%TEMP%\exclude_htmltopdf_%RANDOM%_%RANDOM%.ps1"

(
echo # PowerShell script to remove HtmltoPDF entries from configuration files
echo # Auto-generated temporary script - Compatible with PowerShell 2.0+
echo.
echo $ErrorActionPreference = 'Stop'
echo.
echo try {
echo     Write-Host "  - Processing wwwroot\scripts\samplelist.js..." -ForegroundColor Cyan
echo.    
echo     $sampleListPath = 'wwwroot\scripts\samplelist.js'
echo     if ^(Test-Path $sampleListPath^) {
echo         $content = [System.IO.File]::ReadAllText^($sampleListPath, [System.Text.Encoding]::UTF8^)
echo         $pattern = ',\s*\{\s*"url":\s*"HtmltoPDF"[\s\S]*?"sourceFiles":\s*\[[\s\S]*?\]\s*\}'
echo         $content = $content -replace $pattern, ''
echo         [System.IO.File]::WriteAllText^($sampleListPath, $content, [System.Text.Encoding]::UTF8^)
echo         Write-Host "  [OK] Removed HtmltoPDF entry from samplelist.js" -ForegroundColor Green
echo     } else {
echo         Write-Host "  [ERROR] samplelist.js not found" -ForegroundColor Red
echo         exit 1
echo     }
echo.
echo     exit 0
echo } catch {
echo     Write-Host "  [ERROR] $^($_.Exception.Message^)" -ForegroundColor Red
echo     exit 1
echo }
) > "%TEMP_PS_SCRIPT%"

REM Execute PowerShell script
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%TEMP_PS_SCRIPT%"
set PS_EXIT_CODE=%errorlevel%

REM Clean up temporary script
if exist "%TEMP_PS_SCRIPT%" del /F /Q "%TEMP_PS_SCRIPT%" 2>nul

:show_result
echo.
if %PS_EXIT_CODE% equ 0 (
    echo ========================================================
    echo SUCCESS: HTML to PDF sample has been successfully excluded!
    echo ========================================================
    echo.
    echo The following changes have been made:
    echo   1. Deleted Controllers\PDF\HtmltoPDFController.cs
    echo   2. Deleted Views\PDF\HtmltoPDF.cshtml
    echo   3. Removed entries from Scripts\samplelist.js
) else (
    echo ========================================================
    echo ERROR: Some operations failed. Please check the output above.
    echo ========================================================
)
echo.

REM ====================================================================
REM Smart Data Extractor exclusion
REM Excludes the Smart Data Extractor samples and the Smart Data
REM Extractor backed samples added by the Smart Data Extractor
REM migration (PR #280). The HTML to PDF exclusion logic above is
REM left untouched and keeps working exactly as before.
REM ====================================================================
echo.
echo ========================================================
echo Excluding Smart Data Extractor Samples from EJ2 Core Sample Browser
echo ========================================================
echo.

REM Delete the physical files
echo Step 3: Deleting Smart Data Extractor physical files...

for %%F in (
    "Pages\SmartDataExtractor\DataExtractor.cshtml"
    "Pages\SmartDataExtractor\DataExtractor.cshtml.cs"
    "Pages\SmartDataExtractor\FormRecognizer.cshtml"
    "Pages\SmartDataExtractor\FormRecognizer.cshtml.cs"
    "Pages\SmartDataExtractor\KeyValueExtractor.cshtml"
    "Pages\SmartDataExtractor\KeyValueExtractor.cshtml.cs"
    "Pages\SmartDataExtractor\PdfToExcel.cshtml"
    "Pages\SmartDataExtractor\PdfToExcel.cshtml.cs"
    "Pages\SmartDataExtractor\PdfToMarkdown.cshtml"
    "Pages\SmartDataExtractor\PdfToMarkdown.cshtml.cs"
    "Pages\SmartDataExtractor\PdfToPptx.cshtml"
    "Pages\SmartDataExtractor\PdfToPptx.cshtml.cs"
    "Pages\SmartDataExtractor\PdfToWord.cshtml"
    "Pages\SmartDataExtractor\PdfToWord.cshtml.cs"
    "Pages\SmartDataExtractor\TableExtractor.cshtml"
    "Pages\SmartDataExtractor\TableExtractor.cshtml.cs"
    "Pages\Excel\PdfToExcel.cshtml"
    "Pages\Excel\PdfToExcel.cshtml.cs"
    "Pages\Markdown\PDFToMarkdownConverter.cshtml"
    "Pages\Pdf\PdfToExcel.cshtml"
    "Pages\Pdf\PdfToExcel.cshtml.cs"
    "Pages\Pdf\PdfToHtml.cshtml"
    "Pages\Pdf\PdfToHtml.cshtml.cs"
    "Pages\Pdf\PdfToMarkdown.cshtml"
    "Pages\Pdf\PdfToPowerPoint.cshtml"
    "Pages\Pdf\PdfToPowerPoint.cshtml.cs"
    "Pages\Pdf\PdfToPptx.cshtml"
    "Pages\Pdf\PdfToPptx.cshtml.cs"
    "Pages\Pdf\PdfToWord.cshtml"
    "Pages\Pdf\PdfToWord.cshtml.cs"
    "Pages\PowerPoint\PdfToPptx.cshtml"
    "Pages\PowerPoint\PdfToPptx.cshtml.cs"
    "Pages\Word\PdfToWord.cshtml"
    "Pages\Word\PdfToWord.cshtml.cs"
    "Pages\SmartDataExtractor\DetectDocumentType.cshtml"
    "Pages\SmartDataExtractor\DetectDocumentType.cshtml.cs"
    "Views\SmartDataExtractor\Default.cshtml"
) do (
    if exist "%%~F" (
        del /F /Q "%%~F" 2>nul
        if !errorlevel! equ 0 (
            echo   [OK] Deleted: %%~F
        ) else (
            echo   [WARN] Could not delete %%~F
        )
    ) else (
        echo   [INFO] File not found: %%~F
    )
)

if exist "Pages\SmartDataExtractor" (
    rmdir /S /Q "Pages\SmartDataExtractor" 2>nul
    if !errorlevel! equ 0 (
        echo   [OK] Deleted folder: Pages\SmartDataExtractor
    ) else (
        echo   [WARN] Could not delete folder Pages\SmartDataExtractor
    )
) else (
    echo   [INFO] Folder not found: Pages\SmartDataExtractor
)

if exist "Views\SmartDataExtractor" (
    rmdir /S /Q "Views\SmartDataExtractor" 2>nul
    if !errorlevel! equ 0 (
        echo   [OK] Deleted folder: Views\SmartDataExtractor
    ) else (
        echo   [WARN] Could not delete folder Views\SmartDataExtractor
    )
) else (
    echo   [INFO] Folder not found: Views\SmartDataExtractor
)

if exist "wwwroot\SmartDataExtractor" (
    rmdir /S /Q "wwwroot\SmartDataExtractor" 2>nul
    if !errorlevel! equ 0 (
        echo   [OK] Deleted folder: wwwroot\SmartDataExtractor
    ) else (
        echo   [WARN] Could not delete folder wwwroot\SmartDataExtractor
    )
) else (
    echo   [INFO] Folder not found: wwwroot\SmartDataExtractor
)
echo.

REM Update configuration files using PowerShell
echo Step 4: Updating configuration files for Smart Data Extractor...
echo.

REM Create temporary PowerShell script
set "TEMP_SDE_PS_SCRIPT=%TEMP%\exclude_smartdataextractor_%RANDOM%_%RANDOM%.ps1"

(
echo # PowerShell script to remove the Smart Data Extractor entries from configuration files
echo # Auto-generated temporary script - Compatible with PowerShell 2.0+
echo.
echo $ErrorActionPreference = 'Stop'
echo.
echo # UTF-8 without a byte order mark, so the JSON configuration files stay readable by JSON.parse
echo $utf8NoBom = New-Object System.Text.UTF8Encoding -ArgumentList $false
echo.
echo try {
echo     Write-Host "  - Processing wwwroot/scripts/samplelist.js..." -ForegroundColor Cyan
echo     $sampleListPath = 'wwwroot/scripts/samplelist.js'
echo     if ^(Test-Path $sampleListPath^) {
echo         $content = [System.IO.File]::ReadAllText^($sampleListPath, [System.Text.Encoding]::UTF8^)
echo.
echo         # Remove the complete Smart Data Extraction sample group
echo         $groupPattern = ',\s*\{\s*"name":\s*"Smart Data Extraction",\s*"directory":\s*"SmartDataExtractor"[\s\S]*?"order":\s*0,\s*"uid":\s*"\d+"\s*\}'
echo         $content = $content -replace $groupPattern, ''
echo.
echo         # Remove the Smart Data Extractor backed samples
echo         $sampleUrls = @^('PdfToMarkdown', 'PdfToWord', 'PdfToExcel', 'PdfToPptx', 'PDFToMarkdownConverter'^)
echo         foreach ^($url in $sampleUrls^) {
echo             $entryPattern = ',\s*\{\s*"url":\s*"' + $url + '"[\s\S]*?"sourceFiles":\s*\[[\s\S]*?\]\s*\}'
echo             $content = $content -replace $entryPattern, ''
echo         }
echo.
echo         [System.IO.File]::WriteAllText^($sampleListPath, $content, [System.Text.Encoding]::UTF8^)
echo         Write-Host "  [OK] Removed Smart Data Extractor entries from samplelist.js" -ForegroundColor Green
echo     } else {
echo         Write-Host "  [ERROR] samplelist.js not found" -ForegroundColor Red
echo         exit 1
echo     }
echo.
echo     Write-Host "  - Processing wwwroot/scripts/sampleOrder.json..." -ForegroundColor Cyan
echo     $sampleOrderPath = 'wwwroot/scripts/sampleOrder.json'
echo     if ^(Test-Path $sampleOrderPath^) {
echo         $content = [System.IO.File]::ReadAllText^($sampleOrderPath, [System.Text.Encoding]::UTF8^)
echo         $content = $content -replace ',\s*"SmartDataExtractor"', ''
echo         [System.IO.File]::WriteAllText^($sampleOrderPath, $content, $utf8NoBom^)
echo         Write-Host "  [OK] Removed SmartDataExtractor from sampleOrder.json" -ForegroundColor Green
echo     } else {
echo         Write-Host "  [ERROR] sampleOrder.json not found" -ForegroundColor Red
echo         exit 1
echo     }
echo.
echo     Write-Host "  - Processing appsettings.json..." -ForegroundColor Cyan
echo     $appSettingsPath = 'appsettings.json'
echo     if ^(Test-Path $appSettingsPath^) {
echo         $content = [System.IO.File]::ReadAllText^($appSettingsPath, [System.Text.Encoding]::UTF8^)
echo         $content = $content -replace ',\s*"SmartDataExtractor":\s*\{[\s\S]*?\}', ''
echo         [System.IO.File]::WriteAllText^($appSettingsPath, $content, $utf8NoBom^)
echo         Write-Host "  [OK] Removed SmartDataExtractor settings from appsettings.json" -ForegroundColor Green
echo     } else {
echo         Write-Host "  [ERROR] appsettings.json not found" -ForegroundColor Red
echo         exit 1
echo     }
echo.
echo     Write-Host "  - Processing web.config..." -ForegroundColor Cyan
echo     $webConfigPath = 'web.config'
echo     if ^(Test-Path $webConfigPath^) {
echo         $content = [System.IO.File]::ReadAllText^($webConfigPath, [System.Text.Encoding]::UTF8^)
echo         $content = $content.Replace^(' https://livedataextractionapp-hacjfkcrasgre8ca.eastus-01.azurewebsites.net', ''^)
echo         [System.IO.File]::WriteAllText^($webConfigPath, $content, $utf8NoBom^)
echo         Write-Host "  [OK] Removed the Smart Data Extractor host from web.config" -ForegroundColor Green
echo     } else {
echo         Write-Host "  [ERROR] web.config not found" -ForegroundColor Red
echo         exit 1
echo     }
echo.
echo     Write-Host "  - Processing Pages/Shared/_Layout.cshtml..." -ForegroundColor Cyan
echo     $layoutPath = 'Pages/Shared/_Layout.cshtml'
echo     if ^(Test-Path $layoutPath^) {
echo         $content = [System.IO.File]::ReadAllText^($layoutPath, [System.Text.Encoding]::UTF8^)
echo         $content = $content -replace '\r?\n[ \t]*else if \(control == "smartdataextractor"\^)[ \t\r\n]*\{[\s\S]*?\}', ''
echo         [System.IO.File]::WriteAllText^($layoutPath, $content, $utf8NoBom^)
echo         Write-Host "  [OK] Removed the Smart Data Extractor canonical URL from _Layout.cshtml" -ForegroundColor Green
echo     } else {
echo         Write-Host "  [ERROR] _Layout.cshtml not found" -ForegroundColor Red
echo         exit 1
echo     }
echo.
echo     Write-Host "  - Processing the @inject IConfiguration directives..." -ForegroundColor Cyan
echo     $viewImportPaths = @^('Pages/_ViewImports.cshtml', 'Views/_ViewImports.cshtml'^)
echo     $configUsage = $false
echo     $remainingViews = Get-ChildItem -Path 'Pages','Views' -Recurse -ErrorAction SilentlyContinue ^| Where-Object { -not $_.PSIsContainer -and $_.Extension -eq '.cshtml' -and $_.Name -ne '_ViewImports.cshtml' }
echo     foreach ^($view in $remainingViews^) {
echo         $viewContent = [System.IO.File]::ReadAllText^($view.FullName^)
echo         if ^($viewContent.Contains^('Configuration['^)^) {
echo             $configUsage = $true
echo             break
echo         }
echo     }
echo     if ^(-not $configUsage^) {
echo         foreach ^($viewImportPath in $viewImportPaths^) {
echo             if ^(Test-Path $viewImportPath^) {
echo                 $content = [System.IO.File]::ReadAllText^($viewImportPath, [System.Text.Encoding]::UTF8^)
echo                 $content = $content -replace '@inject\s+Microsoft\.Extensions\.Configuration\.IConfiguration\s+Configuration\r?\n?', ''
echo                 [System.IO.File]::WriteAllText^($viewImportPath, $content, $utf8NoBom^)
echo                 Write-Host "  [OK] Removed the @inject IConfiguration directive from $viewImportPath" -ForegroundColor Green
echo             }
echo         }
echo     } else {
echo         Write-Host "  [INFO] Configuration is still referenced - keeping the @inject directives" -ForegroundColor Yellow
echo     }
echo.
echo     exit 0
echo } catch {
echo     Write-Host "  [ERROR] $^($_.Exception.Message^)" -ForegroundColor Red
echo     exit 1
echo }
) > "%TEMP_SDE_PS_SCRIPT%"

REM Execute PowerShell script
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%TEMP_SDE_PS_SCRIPT%"
set SDE_PS_EXIT_CODE=%errorlevel%

REM Clean up temporary script
if exist "%TEMP_SDE_PS_SCRIPT%" del /F /Q "%TEMP_SDE_PS_SCRIPT%" 2>nul

:show_sde_result
echo.
if %SDE_PS_EXIT_CODE% equ 0 (
    echo ========================================================
    echo SUCCESS: Smart Data Extractor samples have been successfully excluded!
    echo ========================================================
    echo.
    echo The following changes have been made:
    echo   1. Deleted the Smart Data Extractor sample pages and page models
    echo   2. Deleted the Smart Data Extractor backed sample pages
    echo   3. Deleted the Smart Data Extractor sample folders and assets
    echo   4. Removed entries from Scripts\samplelist.js
    echo   5. Removed SmartDataExtractor from Scripts\sampleOrder.json
    echo   6. Removed SmartDataExtractor settings from appsettings.json
    echo   7. Removed the Smart Data Extractor host from web.config
    echo   8. Removed the Smart Data Extractor canonical URL from Pages\Shared\_Layout.cshtml
) else (
    echo ========================================================
    echo ERROR: Some operations failed. Please check the output above.
    echo ========================================================
    exit /b 1
)
echo.
exit /b 0
