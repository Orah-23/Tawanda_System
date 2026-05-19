# Tawanda System

A Windows desktop application for managing children records, sponsorships, and donations for a charitable organization. Built with C# WinForms and SQL Server.

## Overview

The Tawanda System provides a centralized platform for tracking children in the organization's care, recording donor and sponsor information, and generating detailed reports for administrative and fundraising purposes.

## Features

- **Children Management** — Record and manage profiles for children in care
- **Donation Tracking** — Log donations by type and generate donation summaries
- **Sponsor Management** — Maintain sponsor records and link sponsors to children
- **Reporting** — Built-in SSRS reports for children, donations, donation types, donation details, and sponsors
- **Database Integration** — SQL Server local database with structured schema

## Reports

| Report | Description |
|---|---|
| Children Report | Lists all children currently registered in the system |
| Donation Report | Summary of all donations received |
| Donation Detail Report | Itemized breakdown of individual donations |
| Donation Type Report | Donations grouped by category/type |
| Sponsor Report | List of sponsors and their contributions |

## Tech Stack

- **Language:** C# (.NET Framework 4.7.2)
- **UI Framework:** Windows Forms (WinForms)
- **Database:** SQL Server (LocalDB — `.mdf` files)
- **Reporting:** Microsoft Report Viewer (SSRS `.rdlc` reports)
- **IDE:** Visual Studio

## Prerequisites

- Windows OS
- Visual Studio 2019 or later
- .NET Framework 4.7.2
- SQL Server or SQL Server Express / LocalDB
- Microsoft Report Viewer runtime

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/Orah-23/Tawanda_System.git
   cd Tawanda_System
   ```

2. **Open the solution**
   Open `GUI/Tawanda System/Tawanda System.sln` in Visual Studio.

3. **Set up the database**
   - Run the SQL schema script located at `Schema/TawandaSQLQuery.sql` against your SQL Server instance.
   - Update the connection string in `App.config` to point to your database if needed.

4. **Restore NuGet packages**
   In Visual Studio: `Tools → NuGet Package Manager → Restore NuGet Packages`

5. **Build and run**
   Press `F5` or select `Debug → Start Debugging`.

## Project Structure

```
Tawanda_System/
├── GUI/
│   └── Tawanda System/       # WinForms application
│       ├── *.cs               # Form source files
│       ├── *.rdlc             # Report definition files
│       ├── DBTawanda.mdf      # SQL Server local database
│       └── Resources/         # Application assets (logo, etc.)
├── Models/
│   ├── Logical Data Model.pdf
│   ├── Physical Data Model.pdf
│   ├── Logical Process Model.pdf
│   ├── Physical Process Model.pdf
│   └── Use Case.pdf
└── Schema/
    └── TawandaSQLQuery.sql    # Database schema script
```

## Database Schema

The full schema is available in `Schema/TawandaSQLQuery.sql`. Data models and process diagrams are documented in the `Models/` folder as PDFs, covering logical and physical views of both the data and process layers, as well as use case diagrams.

## License

This project is not currently under an open-source license. All rights reserved.
