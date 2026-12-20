# Student Records (WinForms)

A Windows Forms desktop app for browsing and editing a small school database:
students, teachers and subjects, plus a view that joins students to their subjects.

Built while learning ADO.NET against SQL Server. The UI is Arabic, the code is English.

## What it does

- Lists **Students**, **Teachers**, **Subjects** and the `V_StudentSubjects` view in a data grid
- Adds a student or teacher through the `AddStudent` / `AddTeacher` stored procedures
- Deletes the selected student or teacher row
- Shows a connection message on start-up so a wrong connection string is obvious

## Stack

C# · .NET 8 · Windows Forms · ADO.NET (`System.Data.SqlClient`) · SQL Server

## Before you run it

The app expects a database called `NeuralLinkTeamDB` with these objects:

- Tables: `Students`, `Teachers`, `Subjects`
- View: `V_StudentSubjects`
- Stored procedures: `AddStudent`, `AddTeacher`

The connection string lives in `App.config` under the name `Default` and points at
`Data Source=.;Initial Catalog=NeuralLinkTeamDB;Integrated Security=True;`
Change it there if your SQL Server instance is different.

## Run

```
dotnet run --project WinFormsApp1/WinFormsApp1/WinFormsApp1.csproj
```

Requires Windows and the .NET 8 SDK.

## Licence

MIT
