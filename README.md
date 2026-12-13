# Employee Management System

**Course:** SDC320L — Advanced Object-Oriented Programming Using C#  
**Assignment:** Final Project — Application Delivery  
**Developer:** Tory Lawson  
**Updated:** December 13, 2026  
**Platform:** C# / .NET 10 / SQLite

## Project Overview

The Employee Management System is a C# console application that manages employee records using a SQLite database.

The project builds upon previous coursework involving inheritance, abstraction, interfaces, polymorphism, constructors, and access specifiers.

The console menu supports full CRUD against SQLite and filters saved records by employment type.

## Application Features

The application provides the following capabilities:

- **Create:** Add hourly or salaried employees to SQLite.
- **Read:** Retrieve and display employee records from the database.
- **Update:** Modify an existing employee's information using their ID.
- **Delete:** Remove an employee record after user confirmation.
- **Persistence:** Employee information remains available after restarting the application.

The console interface includes input validation and feedback for database operations.

**View Employees by Type** filters the saved employee directory by Hourly or Salaried.

## Object-Oriented Programming Concepts

The application preserves the object-oriented structure developed in previous weeks.

- **Abstraction:** `Employee` is an abstract base class.
- **Inheritance:** `HourlyEmployee` and `SalariedEmployee` extend `Employee`.
- **Polymorphism:** Each employee type implements its own pay-display behavior.
- **Interfaces:** `IEmployeePay` establishes a shared contract.
- **Constructors:** Overloaded constructors support employee initialization.
- **Encapsulation:** Access specifiers control how employee information is accessed and modified.
- **Composition:** Employee objects reference department information.

## Database Implementation

SQLite provides local, persistent storage through the `Microsoft.Data.Sqlite` library.

The `Employees` table contains:

- Employee ID
- Employee Name
- Department
- Employment Type
- Pay Amount

The application uses parameterized SQL statements for its database operations.

The database is automatically initialized when the application starts.

## Project Files

| File | Purpose |
|---|---|
| `Program.cs` | Console menu, user interaction, and CRUD workflows |
| `EmployeeDatabase.cs` | SQLite initialization and database operations |
| `Employee.cs` | Abstract employee base class |
| `HourlyEmployee.cs` | Hourly employee implementation |
| `SalariedEmployee.cs` | Salaried employee implementation |
| `Department.cs` | Department representation |
| `IEmployeePay.cs` | Employee pay interface |
| `employees.db` | SQLite database containing sample employee records |

## Running the Application

Requirements:

- .NET 10 SDK
- Visual Studio Code or another compatible development environment

Open a terminal in the project directory and run:

```bash
dotnet restore
dotnet run
```

The application initializes the SQLite database and displays the main menu.

Users can create, view, filter, update, and remove employee records.

## Testing and Evidence

All four database operations were tested successfully.

Database persistence was verified by restarting the application and retrieving previously saved employee information.

Evidence is available in:

- `Screenshots/` — Application screenshots demonstrating CRUD operations.
- `Week4_Database_Interactions.docx` — Consolidated screenshot evidence document.

## Project Development

This project has evolved throughout the course:

- **Week 1:** Initial project structure and user interaction.
- **Week 2:** Inheritance, composition, interfaces, and polymorphism.
- **Week 3:** Abstraction, constructors, and access specifiers.
- **Week 4:** SQLite database integration and CRUD functionality.

The application demonstrates how object-oriented programming principles can be combined with persistent relational database storage.

## Final Project Documents

- [User Interaction Document](User_Interaction_Document.docx)
- [Software Design Document](Software_Design_Document.docx)
- [SQLite workflow screenshots](Week4_Database_Interactions.docx)

## Project Summary

I built a C# console application that manages employee records in SQLite. I designed a six-option menu, modeled hourly and salaried employees using a shared abstract class, and used an interface to display pay consistently. I implemented persistent CRUD with parameterized SQL and added a filter that reads saved employees by type. The project gave me practice connecting object-oriented design to database operations, verifying behavior through the console, and documenting a project through Git and GitHub.
