# Syncfusion Document SDK ASP.NET Core Demos

This repository contains an ASP.NET Core sample browser for Syncfusion Document SDK components and libraries. It demonstrates server-side document creation, editing, conversion, rendering, protection, extraction, and data import for Word, Excel, PDF, PowerPoint, Markdown, JavaScript PDF, and document chunking scenarios.

## Included demos

The sample browser includes demos for:

- **Word documents:** creation, conversion, mail merge, document protection, charts, images, tables, fields, bookmarks, headers and footers, SmartArt, equations, and Ink content.
- **PDF:** document creation, forms, annotations, signatures, encryption, merging, splitting, layering, redaction, accessibility, and image or text extraction.
- **Excel workbooks:** worksheets, charts, formulas, pivot tables, conditional formatting, data validation, protection, macros, imports, exports, and image conversion.
- **PowerPoint presentations:** slides, tables, charts, SmartArt, animations, comments, protection, images, and document conversion.
- **Markdown:** conversion between Markdown and Word, Excel, PDF, and PowerPoint formats.
- **JavaScript PDF:** PDF Viewer and server-side PDF processing examples.
- **Document chunking:** splitting documents into structured chunks for downstream processing.

## Prerequisites

- The matching .NET SDK:
  - .NET 8 SDK for `EJ2CoreSampleBrowser_NET8`
  - .NET 9 SDK for `EJ2CoreSampleBrowser_NET9`
  - .NET 10 SDK for `EJ2CoreSampleBrowser_NET10`
  - .NET 11 SDK for `EJ2CoreSampleBrowser_NET11`
- Access to NuGet.org for package restore.
- A valid Syncfusion license key.

Run `dotnet --list-sdks` to verify the installed SDKs.

## Configure the license

Place the license key in the root-level `SyncfusionLicense.txt` file:

```text
YOUR-SYNCFUSION-LICENSE-KEY
```

The application reads this file during startup and registers it through `SyncfusionLicenseProvider`. Do not commit a production license key to source control.

## Build and run

Run the commands below from the repository root in PowerShell. Select the project that matches the installed .NET SDK.

### .NET 8

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET8.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET8.csproj
```

### .NET 9

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET9.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET9.csproj
```

### .NET 10

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET10.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET10.csproj
```

### .NET 11

```powershell
dotnet build .\EJ2CoreSampleBrowser_NET11.sln
dotnet run --no-build --project .\EJ2CoreSampleBrowser_NET11.csproj
```

The project launch profile uses `http://localhost:61596/`. The root page redirects to the Word Update Fields demo at `/word/updatefields`. Stop the application with `Ctrl+C`.

To run a project while building it, omit `--no-build`:

```powershell
dotnet run --project .\EJ2CoreSampleBrowser_NET10.csproj
```

## Project dependencies

The projects use Syncfusion Document SDK packages version `35.2.12`, including:

- EJ2 ASP.NET Core
- DocIO and DocIO Renderer
- PDF, PDF imaging, and PDF-to-image conversion
- Presentation and Presentation Renderer
- XlsIO and XlsIO Renderer
- Markdown
- Document Chunking
- Compression, Office Chart, SkiaSharp, XPS-to-PDF, Metafile, and licensing helpers
