# ProjectUtilitiesForm

A Windows desktop application that brings together utilities for working with identifiers, querying available orders, and calculating dimensional tolerances.

## Features

- **Encrypt identifiers:** accepts a list of numeric values, one per line, and displays the original values alongside the output returned by the `Security` project.
- **Decrypt identifiers:** accepts a list of encrypted values, one per line, and displays the corresponding identifier returned by the `Security` project.
- **Query available NCPs:** connects to a local SQLite database and displays orders that do not have an associated shipment, along with product and project information.
- **Export reports to Excel:** exports the query results shown on screen to an `.xlsx` file.
- **Calculate measurements and tolerances:** takes a nominal measurement, upper and lower tolerances, and an actual measurement; calculates the permitted limits, indicates whether the actual measurement is within range, and draws a chart showing any out-of-tolerance difference.
- **Clear forms:** clears input fields and results in the utility windows.

## Demo

### Measurement calculator

<img src="https://github.com/danielzuibarra/ProjectUtilitiesForm/blob/master/DEMO/01-measure-out-of-tolerance.jpg" alt="measure-out-of-tolerance.jpg" width="480">

*The actual measurement exceeds the upper limit.*

<img src="https://github.com/danielzuibarra/ProjectUtilitiesForm/blob/master/DEMO/02-measure-in-tolerance.jpg" alt="measure-in-tolerance.jpg" width="480">

*The actual measurement falls within the permitted range.*

### Identifier tools

<img src="https://github.com/danielzuibarra/ProjectUtilitiesForm/blob/master/DEMO/03-decrypt.jpg" alt="decrypt.jpg" width="480">

*The decryption interface displays simulated results for multiple identifiers.*

<img src="https://github.com/danielzuibarra/ProjectUtilitiesForm/blob/master/DEMO/04-encrypt.jpg" alt="encrypt.jpg" width="480">

*The encryption interface displays simulated results for multiple numeric identifiers.*

### Reports

<img src="https://github.com/danielzuibarra/ProjectUtilitiesForm/blob/master/DEMO/05-reports-success-conn.jpg" alt="reports-success-conn.jpg" width="480">

*The reports screen confirms a successful connection to the local SQLite database.*

<img src="https://github.com/danielzuibarra/ProjectUtilitiesForm/blob/master/DEMO/06-listed-items.jpg" alt="listed-items.jpg" width="480">

*Available NCP records and their order details are displayed in the report.*

<img src="https://github.com/danielzuibarra/ProjectUtilitiesForm/blob/master/DEMO/07-export-items.jpg" alt="export-items.jpg" width="480">

*The report results are exported to an Excel workbook.*

## Technologies

- C# and .NET 9
- Windows Forms
- SQLite through `Microsoft.Data.Sqlite`
- Microsoft SQL Server through `Microsoft.Data.SqlClient` (a legacy query is present; the active report connection uses SQLite)
- Excel through Microsoft Office Interop
- ExcelDataReader and SQLitePCLRaw

## Requirements

- Windows
- .NET 9 SDK
- Microsoft Excel installed to generate reports through Office Interop
- A SQLite database with the tables and relationships required by the report

> **To be completed:** specify and verify supported Windows and Excel versions.

## Important notes about security and databases

The original version of this application used a separate DLL for its encryption and decryption functionality. That original DLL is not included in this repository for security reasons. The `Security` project included here is a simulation that allows the application structure and user interface to be demonstrated without the original DLL.

The current simulation is **not real encryption or decryption**: `Security.Encryp` always returns the fixed text `valorEncriptado`, and `Security.DecrypID` always returns `12345`. Do not use these outputs to protect data or in production workflows. To restore the original behavior, provide an authorized implementation of the security component and document its supported input/output format and key handling.

The original application connected to a Microsoft SQL Server database. For practicality and easier local use, this repository uses a local SQLite database instead. The report screen currently connects to SQLite. A SQL Server query remains in the source as a reference, but SQL Server is not the active report backend.

## Setup and run

Clone the repository and open a terminal in its root directory:

```powershell
dotnet restore .\ProjectUtilitiesForm.slnx
dotnet run --project .\ProjectUtilitiesForm\ProjectUtilitiesForm.csproj
```

You can also open `ProjectUtilitiesForm.slnx` in Visual Studio and run the `ProjectUtilitiesForm` project.

## Reports database

The reports form uses `ProjectUtilitiesForm/Data/ProjectUtilities.db` as its default local database. You can change the connection string in the form before connecting.

The available NCP query expects the `Orders`, `Shipments`, `Products`, and `Projects` tables, with the columns and keys referenced in [Reports.cs](ProjectUtilitiesForm/Reports.cs). It returns orders without an associated shipment and includes product and project information.

> **To be completed:** document the official database schema, how to obtain or create a sample database, and any environment-specific connection settings.

## Repository structure

```text
.
├── ProjectUtilitiesForm.slnx
├── ProjectUtilitiesForm/
│   ├── Data/ProjectUtilities.db
│   ├── Decrypt.cs
│   ├── Encrypt.cs
│   ├── MeasuresCalculator.cs
│   ├── Menu.cs
│   ├── Reports.cs
│   └── ProjectUtilitiesForm.csproj
└── Security/
    ├── Security.cs
    └── Security.csproj
```

## Additional considerations

- Excel export uses Microsoft Office Interop. Verify that Excel is installed and available on the computer running the application.
- The SQLite connection requires the database file and expected schema to exist at the configured location.
- The project includes a legacy SQL Server query, but the report UI and active query are configured for SQLite.

## Contact

- **Author:** [Daniel Zuñiga](https://danielzuibarra.com/)
- **GitHub:** [@danielzuibarra](https://github.com/danielzuibarra)
- **Email:** danielzuibarra@gmail.
- **LinkedIn:** [danielzuibarra](https://www.linkedin.com/in/danielzuibarra/)

