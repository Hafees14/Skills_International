# Skills International - Student Registration System

A Windows Forms desktop application built with C# (.NET Framework 4.8.1) for managing student registrations at Skills International institute.

## 📋 Features

- **Login System** – Admin login with credentials
- **Student Registration** – Add, update, delete student records
- **Student Grid View** – View all registered students in a data grid
- **SQL Server Integration** – Data stored in a local SQL Server database

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** .NET Framework 4.8.1
- **UI:** Windows Forms (WinForms)
- **Database:** Microsoft SQL Server (local)
- **IDE:** Visual Studio 2022

## ⚙️ Prerequisites

Before running this project, make sure you have:

- [Visual Studio 2022](https://visualstudio.microsoft.com/) (Community edition is free)
- [.NET Framework 4.8.1](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express edition is free)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)

## 🗄️ Database Setup

1. Open **SQL Server Management Studio (SSMS)**
2. Create a new database named `Skills_International`
3. Run the following SQL to create the required table:

```sql
CREATE TABLE StudentRegistration (
    RegNo        INT PRIMARY KEY,
    FirstName    NVARCHAR(100),
    LastName     NVARCHAR(100),
    NIC          NVARCHAR(20),
    DateOfBirth  DATE,
    Gender       NVARCHAR(10),
    Address      NVARCHAR(255),
    Email        NVARCHAR(100),
    MobileNo     NVARCHAR(15),
    HomeNo       NVARCHAR(15),
    ParentName   NVARCHAR(100),
    ParentNIC    NVARCHAR(20),
    ParentContactNo NVARCHAR(15)
);
```

## 🔧 Configuration

The database connection string is in `Form4.cs`:

```csharp
private string constring = @"Data Source=YOUR_PC_NAME;Initial Catalog=Skills_International;Integrated Security=True;TrustServerCertificate=True";
```

**Replace `YOUR_PC_NAME`** with your computer's name or use `localhost` / `.` (dot).

To find your PC name: open **Command Prompt** and type `hostname`.

## 🚀 How to Run

1. Clone or download this repository
2. Open `SkillsInternational.sln` in Visual Studio
3. Set up the database (see Database Setup above)
4. Update the connection string in `Form4.cs`
5. Press **F5** or click **Start** to run the application

## 🔑 Default Login Credentials

| Field    | Value        |
|----------|-------------|
| Username | `Admin`     |
| Password | `Skills@123` |

## 📁 Project Structure

```
SkillsInternational/
├── Form1.cs              # Login form
├── Form2.cs              # Student grid view
├── Form4.cs              # Student registration (CRUD)
├── Program.cs            # Application entry point
├── Properties/           # Assembly info and resources
└── SkillsInternational.csproj
```

## ⚠️ Important Notes

- This project uses **Windows Authentication** to connect to SQL Server (Integrated Security)
- The app is designed to run on **Windows only** (WinForms)
- Built as a **diploma project** — intended for learning purposes

## 👨‍🎓 About

This project was created as a diploma final project for Esoft Metro Campus, demonstrating student registration management using C# and SQL Server.
