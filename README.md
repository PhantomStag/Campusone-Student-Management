# Campus One – Student Management System

A Windows desktop app for managing student registrations, built with **C#**, **Windows Forms** and **Microsoft SQL Server**.

Built as my DITEC final project at ESOFT Metro Campus.

<!-- Add a screenshot: put it in a "screenshots" folder and uncomment the line below -->
<!-- ![Registration form](screenshots/registration.png) -->

## Features

- Admin login, with passwords stored as **salted PBKDF2-SHA256 hashes** (never plain text)
- Register, search, update and delete student records
- Pick a registration number to load that student's details automatically
- Creates the database and tables on first run if they don't exist
- All SQL queries use **parameters**, which protects against SQL injection

## Tech stack

| Area | Used |
|---|---|
| Language | C# (.NET 10) |
| UI | Windows Forms |
| Database | Microsoft SQL Server (works with SQL Express / LocalDB) |
| Data access | Microsoft.Data.SqlClient |

## Project structure

```
Program.cs                  App entry point – sets up the database, opens login
Forms/
  LoginForm.cs              Login screen
  RegistrationForm.cs       Student register / search / update / delete screen
Data/
  AcademyRepository.cs      All database queries (login + student CRUD)
  DatabaseInitializer.cs    Creates the database and tables if missing
  DatabaseConfig.cs         Connection string
  PasswordHasher.cs         Password hashing and checking
Database/
  StudentDatabase.sql       Manual setup script for SQL Server Management Studio
```

## Database

**Logins**: `username` (primary key), `password` (PBKDF2 hash)

**Registration**: `regNo` (primary key), first/last name, date of birth, gender, address, email, mobile phone, home phone, parent name, NIC, emergency contact number

Phone numbers are stored as text (`VARCHAR`), so a leading zero like `077…` is kept.

## How to run

You need Windows, the .NET 10 SDK (or Visual Studio 2022+) and SQL Server (Express or LocalDB is fine).

```powershell
git clone https://github.com/YOUR-USERNAME/campusone-student-management.git
cd campusone-student-management
dotnet run
```

The app finds your local SQL Server and creates the `Student` database by itself.
If you'd rather set it up by hand, run `Database/StudentDatabase.sql` in SQL Server Management Studio.

**Demo login:** `Admin` / `Campusone@123`

## What I learned

<!-- Write 3–4 lines in your own words. For example: separating the UI from the
data layer, using parameterised queries, why passwords must be hashed, and why
phone numbers should be stored as text. -->

## Possible improvements

- Input validation for email, NIC and phone number formats
- Let admins create other user accounts
- Unit tests for the data layer
