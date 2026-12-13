// Developer: Tory Lawson
// Date: November 15, 2026
// Purpose: Provides the main menu and displays employee information.

// DATABASE: Create the SQLite database and Employees table if needed.
EmployeeDatabase.Initialize();

bool running = true;

while (running)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("       EMPLOYEE MANAGEMENT SYSTEM");
    Console.WriteLine("========================================");
    Console.WriteLine("Week 4 | Database Interactions | Tory Lawson");
    Console.WriteLine("\nWelcome to the Employee Management System!");
    Console.WriteLine("This application manages employee records using C# and SQLite.");
    Console.WriteLine("Use the menu to create, view, update, or delete employees.");
    Console.WriteLine("Employee records are saved in the database between sessions.");
    Console.WriteLine("Enter a menu number and press Enter to continue.");

    Console.WriteLine("\nMAIN MENU");
    Console.WriteLine("----------------------------------------");
    Console.WriteLine("1. View All Employees");
    Console.WriteLine("2. View Employees by Type");
    Console.WriteLine("3. Add Employee");
    Console.WriteLine("4. Update Employee");
    Console.WriteLine("5. Remove Employee");
    Console.WriteLine("6. Exit");

    Console.Write("\nEnter your selection: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowEmployeeDirectory(
                EmployeeDatabase.GetAllEmployees(),
                "EMPLOYEE DIRECTORY",
                "No employee records found in the database.");
            break;

        case "2":
            {
                Console.WriteLine("\nVIEW EMPLOYEES BY TYPE");
                Console.Write("Employment type (Hourly/Salaried): ");
                string? selection = Console.ReadLine()?.Trim();

                string? employmentType = selection?.ToUpperInvariant() switch
                {
                    "HOURLY" => "Hourly",
                    "SALARIED" => "Salaried",
                    _ => null
                };

                if (employmentType is null)
                {
                    Console.WriteLine("Employment type must be Hourly or Salaried.");
                    break;
                }

                List<Employee> employees = EmployeeDatabase.GetAllEmployees()
                    .Where(employee => employee.EmploymentType == employmentType)
                    .ToList();

                ShowEmployeeDirectory(
                    employees,
                    $"{employmentType.ToUpperInvariant()} EMPLOYEES",
                    $"No {employmentType.ToLowerInvariant()} employee records found.");
                break;
            }

        case "3":
            {
                Console.WriteLine("\nADD NEW EMPLOYEE");
                Console.WriteLine("----------------------------");

                Console.Write("Employee Name: ");
                string name = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Department: ");
                string department = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Employment Type (Hourly/Salaried): ");
                string employmentType = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Hourly Rate or Annual Salary: ");
                string payInput = Console.ReadLine()?.Trim() ?? "";

                // Validate user input before inserting a database record.
                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(department))
                {
                    Console.WriteLine("Name and department are required.");
                    break;
                }

                if (!employmentType.Equals("Hourly", StringComparison.OrdinalIgnoreCase) &&
                    !employmentType.Equals("Salaried", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Employment type must be Hourly or Salaried.");
                    break;
                }

                if (!decimal.TryParse(payInput, out decimal payAmount) || payAmount <= 0)
                {
                    Console.WriteLine("Please enter a valid positive pay amount.");
                    break;
                }

                // Keep employee types consistent in SQLite.
                employmentType = employmentType.Equals("Hourly", StringComparison.OrdinalIgnoreCase)
                    ? "Hourly"
                    : "Salaried";

                // CREATE: Store the employee permanently in SQLite.
                EmployeeDatabase.CreateEmployee(
                    name,
                    department,
                    employmentType,
                    payAmount
                );

                Console.WriteLine("\nEmployee successfully saved to SQLite!");
                break;
            }

        case "4":
            {
                Console.WriteLine("\nUPDATE EMPLOYEE");
                Console.WriteLine("----------------------------");

                Console.Write("Enter Employee ID: ");
                string idInput = Console.ReadLine()?.Trim() ?? "";

                if (!int.TryParse(idInput, out int employeeId) || employeeId <= 0)
                {
                    Console.WriteLine("Invalid employee ID.");
                    break;
                }

                Console.Write("Updated Employee Name: ");
                string name = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Updated Department: ");
                string department = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Employment Type (Hourly/Salaried): ");
                string employmentType = Console.ReadLine()?.Trim() ?? "";

                Console.Write("Updated Hourly Rate or Annual Salary: ");
                string payInput = Console.ReadLine()?.Trim() ?? "";

                // Validate the updated information.
                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(department))
                {
                    Console.WriteLine("Name and department are required.");
                    break;
                }

                if (!employmentType.Equals("Hourly", StringComparison.OrdinalIgnoreCase) &&
                    !employmentType.Equals("Salaried", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Employment type must be Hourly or Salaried.");
                    break;
                }

                if (!decimal.TryParse(payInput, out decimal payAmount) || payAmount <= 0)
                {
                    Console.WriteLine("Please enter a valid positive pay amount.");
                    break;
                }

                employmentType = employmentType.Equals("Hourly", StringComparison.OrdinalIgnoreCase)
                    ? "Hourly"
                    : "Salaried";

                // UPDATE: Modify the existing SQLite record.
                bool updated = EmployeeDatabase.UpdateEmployee(
                    employeeId,
                    name,
                    department,
                    employmentType,
                    payAmount
                );

                if (updated)
                {
                    Console.WriteLine("\nEmployee updated successfully!");
                }
                else
                {
                    Console.WriteLine("\nEmployee not found. No changes were made.");
                }

                break;
            }

        case "5":
            {
                Console.WriteLine("\nREMOVE EMPLOYEE");
                Console.WriteLine("----------------------------");

                Console.Write("Enter Employee ID to remove: ");
                string idInput = Console.ReadLine()?.Trim() ?? "";

                if (!int.TryParse(idInput, out int employeeId) || employeeId <= 0)
                {
                    Console.WriteLine("Invalid employee ID.");
                    break;
                }

                Console.Write($"Are you sure you want to delete employee #{employeeId}? (Y/N): ");
                string confirmation = Console.ReadLine()?.Trim() ?? "";

                if (!confirmation.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Deletion cancelled.");
                    break;
                }

                // DELETE: Remove the selected employee from SQLite.
                bool deleted = EmployeeDatabase.DeleteEmployee(employeeId);

                if (deleted)
                {
                    Console.WriteLine("\nEmployee successfully deleted from SQLite!");
                }
                else
                {
                    Console.WriteLine("\nEmployee not found. No changes were made.");
                }

                break;
            }

        default:
            Console.WriteLine("\nInvalid selection. Please try again.");
            break;
        case "6":
            Console.WriteLine("\nThank you for using the Employee Management System!");
            running = false;
            break;
    }
}

static void ShowEmployeeDirectory(
    List<Employee> employees,
    string heading,
    string emptyMessage)
{
    Console.WriteLine($"\n{heading}");
    Console.WriteLine("--------------------------------------------------------------------------");

    Console.WriteLine(
        $"{"ID",-6} {"Name",-20} {"Department",-24} {"Type",-10} {"Pay",-15}"
    );

    Console.WriteLine("--------------------------------------------------------------------------");

    if (employees.Count == 0)
    {
        Console.WriteLine(emptyMessage);
    }
    else
    {
        foreach (Employee employee in employees)
        {
            // POLYMORPHISM:
            // Each employee type displays its own pay information.
            Console.WriteLine(
                $"{employee.Id,-6} {employee.Name,-20} " +
                $"{employee.Department.Name,-24} " +
                $"{employee.EmploymentType,-10} " +
                $"{employee.GetPayDetails(),-15}"
            );
        }
    }

    Console.WriteLine("--------------------------------------------------------------------------");

    Console.WriteLine("\nPress any key to return to the main menu...");
    Console.ReadKey(intercept: true);
}
