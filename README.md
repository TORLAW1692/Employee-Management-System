# Employee Management System

**Course:** SDC320L — Advanced Object-Oriented Programming Using C#  
**Assignment:** Week 3 Project — Abstraction, Constructors, & Access Specifiers  
**Developer:** Tory Lawson  
**Updated:** November 29, 2026  
**Platform:** C# console application targeting .NET 10

## Project overview

This Employee Management System is an evolving course project. It presents a console menu and an employee directory containing realistic hourly and salaried employee records. Week 3 extends the Week 2 inheritance, composition, interface, and polymorphism design with **abstraction**, **overloaded constructors**, and **controlled access to class members**.

The application demonstrates these concepts through working employee objects rather than isolated examples. It currently uses in-memory sample records; it does **not** connect to a database.

## Class design

```mermaid
classDiagram
    class IEmployeePay {
        <<interface>>
        +GetPayDetails() string
    }
    class Employee {
        <<abstract>>
        +Id int
        +Name string
        +Department Department
        +EmploymentType string
        +PayDisplay string
        #Employee(id, name, departmentName)
        #Employee(id, name, department)
        +GetPayDetails()* string
    }
    class HourlyEmployee {
        +HourlyRate decimal
        +HourlyEmployee(id, name, departmentName, hourlyRate)
        +HourlyEmployee(id, name, department, hourlyRate)
        +GetPayDetails() string
    }
    class SalariedEmployee {
        +AnnualSalary decimal
        +SalariedEmployee(id, name, departmentName, annualSalary)
        +SalariedEmployee(id, name, department, annualSalary)
        +GetPayDetails() string
    }
    class Department {
        +Name string
        +Department(name)
    }
    Employee ..|> IEmployeePay : implements
    Employee <|-- HourlyEmployee : inherits
    Employee <|-- SalariedEmployee : inherits
    Employee --> Department : references
```

**Source files and responsibilities**

| File | Responsibility |
| --- | --- |
| `Program.cs` | Displays the Week 3 menu and employee directory; instantiates sample objects. |
| `Employee.cs` | Abstract base class with shared identity, department information, protected constructors, and the abstract pay-display contract. |
| `HourlyEmployee.cs` | Derived employee type; provides an hourly rate and overrides the pay display. |
| `SalariedEmployee.cs` | Derived employee type; provides an annual salary and overrides the pay display. |
| `Department.cs` | Represents an employee's department. |
| `IEmployeePay.cs` | Interface declaring `GetPayDetails()`. |

## Week 3 design decisions

### Abstraction

`Employee` is an **abstract class**, so the program creates concrete `HourlyEmployee` and `SalariedEmployee` objects rather than generic employees. Its abstract `GetPayDetails()` method requires each derived type to provide the correct pay format. The `IEmployeePay` interface from Week 2 remains in place and expresses the same shared contract. This allows `Program.cs` to work with a `List<Employee>` while calling the appropriate implementation for each record (polymorphism).

### Constructors and composition

`Employee`, `HourlyEmployee`, and `SalariedEmployee` support **constructor overloads** accepting either a department name or an existing `Department` object. The base-class overload uses constructor chaining with `: this(...)`. Each derived class calls a base constructor and initializes its own pay information.

`Program.cs` creates shared `Department` objects and passes them to four realistic employees. Two employees reference Maintenance and two reference Human Resources. This is an in-memory object relationship, **not** a database relationship or persistent storage.

### Access specifiers and encapsulation

- **`public` getters with `private` setters** on `Id`, `Name`, and `Department` permit display outside the base class while preventing external reassignment after construction.
- **`protected` constructors** reserve base-class initialization for derived employee classes.
- **`public` getters with `protected` setters** on `EmploymentType` and `PayDisplay` allow derived classes to set these values while callers can read them.
- **`public` overrides** of `GetPayDetails()` expose the behavior the employee directory needs.

These visibility choices limit access without preventing the menu from displaying employee information.

## User interaction and current scope

On launch, the program displays the Week 3 assignment indicator, developer name, a welcome message, instructions, and a six-option menu.

1. **View All Employees:** Implemented. Displays four sample employees with IDs, names, departments, employment types, and pay; waits for a keypress before returning to the menu.
2. **View Employees by Type:** Under development.
3. **Add Employee:** Under development.
4. **Update Employee:** Under development.
5. **Remove Employee:** Under development.
6. **Exit:** Implemented.

The unfinished menu options are intentionally retained from the ongoing Week 2 project and are not represented as functional features.

## Running the application

Install the **.NET 10 SDK**, open a terminal in the repository root (where `EmployeeManagementSystem.csproj` is located), and run:

```console
dotnet build
dotnet run
```

Select **1** to view employee records, then press any key to return to the menu. Select **6** to exit.

## Evidence — Week 3

### Welcome screen

Shows the Week 3 indicator, assignment topic, developer name, instructions, and menu.

![Week 3 welcome screen](Screenshots/Welcome_Screen.png)

### Employee directory

Shows four instantiated employee records, department associations, both compensation types, and the pause prompt.

![Week 3 employee directory](Screenshots/Employee_Directory.png)

## Evolution from Week 2

| Week 2 foundation | Week 3 update |
| --- | --- |
| Concrete `Employee` base class with virtual pay-display behavior | Abstract `Employee` base class requiring derived implementations |
| Interface, inheritance, composition, and polymorphism | Preserved and exercised alongside abstraction |
| Constructors taking department names | Additional constructor overloads accepting existing department objects |
| Publicly writable identity and department properties | Private setters; protected base constructors |
| Two example employees | Four example employees sharing department objects |
| Week 2 menu | Week 3 title, instructions, and a pause after directory output |

**Instructor feedback on Week 2:** The project earned 100/100, with positive feedback and no requested code corrections. Week 3 builds on that approved foundation.

## Current limitations and future work

This is a **console-based educational project**. Employee filtering, creation, updates, and removal are placeholders. Employee records are recreated in memory when the directory option is selected, so changes are not persisted. Future project phases can implement those menu options, validation, persistent storage, and a more advanced interface.
