# MediLink

MediLink is a WPF desktop hospital management system built with C# and .NET 8. It is designed as a learning-friendly project using MVVM, Entity Framework Core, repositories, services, validators, and separate XAML views.

## Current Features

- Dashboard page for hospital overview information
- Patient management screen
- Doctor management screen
- Appointment management screen with calendar date selection
- Billing and invoice structure
- Settings screen
- MVVM navigation between screens
- SQL Server database setup through Entity Framework Core
- Unit tests for database context, navigation, and key view model actions

## Technology Stack

- C#
- .NET 8
- WPF
- MVVM
- Entity Framework Core
- SQL Server
- CommunityToolkit.Mvvm
- FluentValidation
- xUnit
- QuestPDF
- ClosedXML

## Project Location

The main runnable project is:

```text
C:\Users\ARUVINTEN RAMANATAHN\Dropbox\MediLink\MediLink
```

Use this solution file for the actual WPF application:

```text
MediLink.Wpf.slnx
```

The actual desktop application code is inside:

```text
MediLink.Desktop
```

## Folder Structure

```text
MediLink
├── MediLink.Desktop
│   ├── Commands
│   ├── Data
│   ├── Helpers
│   ├── Interfaces
│   ├── Models
│   ├── Repositories
│   ├── Services
│   ├── Validators
│   ├── ViewModels
│   ├── Views
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── appsettings.json
│   └── MediLink.Desktop.csproj
├── MediLink.Tests
│   ├── Data
│   ├── Validators
│   ├── ViewModels
│   └── MediLink.Tests.csproj
├── docs
├── Documentation
├── MediLink.Wpf.slnx
└── README.MD
```

Some root-level folders are learning/scaffold folders. For the working desktop app, focus mainly on `MediLink.Desktop` and `MediLink.Tests`.

## Architecture Flow

```text
User Interface XAML Views
        ↓
ViewModels
        ↓
Commands
        ↓
Services / Repositories
        ↓
Entity Framework DbContext
        ↓
SQL Server Database
```

## Main Entities

- `User`
- `Patient`
- `Doctor`
- `Appointment`
- `Invoice`

These are configured in:

```text
MediLink.Desktop\Data\MediLinkDbContext.cs
```

## Requirements

- Windows
- .NET 8 SDK
- Visual Studio 2022 or Visual Studio Code
- SQL Server, SQL Server Express, or LocalDB

Check your .NET SDK:

```powershell
dotnet --version
```

## Database Configuration

The connection string is stored in:

```text
MediLink.Desktop\appsettings.json
```

Current connection string:

```json
{
  "ConnectionStrings": {
    "MediLinkDb": "Server=localhost;Database=MediLinkDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

If your SQL Server name is different, update `Server=localhost`.

Examples:

```text
Server=localhost
Server=.\SQLEXPRESS
Server=(localdb)\MSSQLLocalDB
```

No EF migration folder is currently committed. When you are ready to create the database, run:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project .\MediLink.Desktop\MediLink.Desktop.csproj --startup-project .\MediLink.Desktop\MediLink.Desktop.csproj
dotnet ef database update --project .\MediLink.Desktop\MediLink.Desktop.csproj --startup-project .\MediLink.Desktop\MediLink.Desktop.csproj
```

## How To Run

Open PowerShell in the project root:

```powershell
cd "C:\Users\ARUVINTEN RAMANATAHN\Dropbox\MediLink\MediLink"
```

Restore packages:

```powershell
dotnet restore .\MediLink.Wpf.slnx
```

Build the solution:

```powershell
dotnet build .\MediLink.Wpf.slnx
```

Run the desktop app:

```powershell
dotnet run --project .\MediLink.Desktop\MediLink.Desktop.csproj
```

## How To Test

Run all tests:

```powershell
dotnet test .\MediLink.Wpf.slnx
```

Current test areas include:

- Database context model creation
- Navigation view model behavior
- Patient add behavior
- Doctor add behavior
- Appointment date and time behavior
- Patient validator behavior

## Important UI Notes

### Patients

The Patients screen has fields for patient number, full name, phone, emergency contact, address, and medical notes. Click `Add Patient` to add the row to the table.

### Doctors

The Doctors screen has fields for doctor number, full name, department, specialization, phone, and email. Click `Add Doctor` to add the row to the table.

### Appointments

The Appointments screen uses a calendar `DatePicker` for appointment date selection. Time is entered separately, for example:

```text
09:30
14:00
```

If the time is invalid, the app shows a message instead of crashing.

## Troubleshooting

### App opens but data is not saved permanently

Check that SQL Server is running and that the connection string in `appsettings.json` matches your machine.

### SQL connection error

Try changing the server name in `appsettings.json`:

```json
"MediLinkDb": "Server=.\\SQLEXPRESS;Database=MediLinkDb;Trusted_Connection=True;TrustServerCertificate=True"
```

or:

```json
"MediLinkDb": "Server=(localdb)\\MSSQLLocalDB;Database=MediLinkDb;Trusted_Connection=True;TrustServerCertificate=True"
```

### Appointment date crashes

Use the calendar picker on the Appointments screen. The date is selected from the calendar and the time is entered separately.

### Build fails after adding files

Run:

```powershell
dotnet clean .\MediLink.Wpf.slnx
dotnet restore .\MediLink.Wpf.slnx
dotnet build .\MediLink.Wpf.slnx
```

## Development Guide

When adding a new feature:

1. Create or update the model in `Models`.
2. Add database configuration in `Data\MediLinkDbContext.cs`.
3. Create repository logic in `Repositories`.
4. Add service logic in `Services` if needed.
5. Add validation in `Validators`.
6. Create or update the view model in `ViewModels`.
7. Create or update the XAML screen in `Views`.
8. Add tests in `MediLink.Tests`.

## Project Status

MediLink is currently a work-in-progress desktop application. The main structure is ready, and the core screens are available for continued development.
