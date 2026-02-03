# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

SAMLTestHost is an ASP.NET Web Forms application written in Visual Basic .NET (VB.NET) that serves as a test host for SAML (Security Assertion Markup Language) authentication. The application receives SAML responses via HTTP POST, decodes and verifies them using an external SAMLVerifyLib library, and logs the results.

## Technology Stack

- **Framework**: ASP.NET Web Forms 4.7.2
- **Language**: Visual Basic .NET
- **Build System**: MSBuild (Visual Studio project)
- **Web Server**: IIS Express (localhost:60521)

## Key Dependencies

- **SAMLVerifyLib**: External library for SAML verification (referenced from `D:\repos\SAMLVerify\SAMLVerifyLib\bin\Debug\net472\SAMLVerifyLib.dll`)
- **MLSysLog** (NuGet): Logging framework (version 25.3.620.926)
- **System.Security.Cryptography.Xml**: XML cryptography for SAML signature verification
- **System.Data.SqlClient**: Database connectivity for logging

## Build and Run Commands

### Build the project
```bash
msbuild SAMLTestHost.sln /p:Configuration=Debug
```

### Run with IIS Express
The project is configured to run on IIS Express at `http://localhost:60521/`. Open the solution in Visual Studio and press F5, or configure IIS Express manually using the applicationhost.config in `.vs/SAMLTestHost/config/`.

### Package for deployment
```bash
msbuild SAMLTestHost.vbproj /t:Package /p:Configuration=Release
```

## Architecture

### ASPX Pages

1. **Default.aspx** - Empty landing page with no logic
2. **MLSAMLConnect.aspx** - SAML response handler that:
   - Accepts only HTTP POST requests
   - Receives Base64-encoded SAML responses via form field "SAMLResponse"
   - Decodes and verifies the SAML assertion using SAMLVerifyLib
   - Logs all requests using MLSysLog
   - Returns decoded XML or error messages

### Shared Modules (App_Code)

- **ApplicationManager.vb**: Provides shared application-level resources
  - `DbConnectionString`: Returns hardcoded database connection string for logging database (localhost/MLWorkOrders_import)

- **SessionManager.vb**: Provides session/user context
  - `UserEmail`: Returns hardcoded email for logging context (jlynds@follettsoftware.com)

### Data Flow

1. External SAML Identity Provider (IdP) POSTs to MLSAMLConnect.aspx
2. Application extracts "SAMLResponse" form field (Base64-encoded XML)
3. MLSysLog logs the incoming request with session context
4. SAMLResponse is Base64-decoded to XML
5. SAMLVerifyLib.VerifySAML().Verify() validates the SAML assertion against database
6. Decoded XML is displayed in response (or error message)

## Configuration Notes

- **Web.config**: Custom errors are disabled (`mode="Off"`) for debugging
- **Database**: Hardcoded connection to localhost SQL Server instance `MLWorkOrders_import`
- **External Dependencies**: SAMLVerifyLib is referenced from a local file path (`D:\repos\SAMLVerify\`) rather than NuGet
- **Compiler Options**: `Option Explicit On`, `Option Strict Off`, `Option Infer On`

## Development Workflow

When modifying this application:

1. The SAMLVerifyLib dependency path may need updating if working on a different machine
2. Database connection strings are hardcoded in ApplicationManager.vb
3. User email for logging is hardcoded in SessionManager.vb
4. All SAML verification logic is contained in the external SAMLVerifyLib - not in this codebase
5. The application is primarily a thin wrapper that logs, decodes, and delegates to SAMLVerifyLib
