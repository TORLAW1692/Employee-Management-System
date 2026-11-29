// Developer: Tory Lawson
// Date: November 15, 2026
// Purpose: Provides the main menu and displays employee information.

bool running = true;

while (running)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("       EMPLOYEE MANAGEMENT SYSTEM");
    Console.WriteLine("========================================");
    Console.WriteLine("Week 3 | Abstraction, Constructors, and Access Specifiers | Tory Lawson");
    Console.WriteLine("\nWelcome to the Employee Management System!");
    Console.WriteLine("Use the menu below to view employee records and explore employee types.");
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
            // Create realistic employee records using derived classes (inheritance).
            // CONSTRUCTORS:
            // Create department objects once and pass them to employees.
            // Demonstrates constructor overloading and shared object references.
            Department maintenance = new Department("Maintenance");
            Department humanResources = new Department("Human Resources");

            List<Employee> employees = new List<Employee>
            {
                new HourlyEmployee(1001, "Marcus Johnson", maintenance, 18.50m),
                new SalariedEmployee(1002, "Sarah Mitchell", humanResources, 58000m),
                new HourlyEmployee(1003, "James Carter", maintenance, 21.75m),
                new SalariedEmployee(1004, "Emily Davis", humanResources, 62500m)
            };

            Console.WriteLine("\nEMPLOYEE DIRECTORY");
            Console.WriteLine("--------------------------------------------------------------------------");
            Console.WriteLine($"{"ID",-6} {"Name",-20} {"Department",-18} {"Type",-10} {"Pay",-15}");
            Console.WriteLine("--------------------------------------------------------------------------");

            foreach (Employee employee in employees)
            {
                // POLYMORPHISM:
                // Calls the appropriate GetPayDetails() method based on the employee type.
                Console.WriteLine(
                    $"{employee.Id,-6} {employee.Name,-20} " +
                    $"{employee.Department.Name,-18} {employee.EmploymentType,-10} " +
                    $"{employee.GetPayDetails(),-15}"
                );
            }

            Console.WriteLine("--------------------------------------------------------------------------");

            // USER INTERACTION:
            // Keep the employee directory visible until the user is ready.
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey(intercept: true);

            break;

        case "2":
        case "3":
        case "4":
        case "5":
            Console.WriteLine("\nThis feature is under development.");
            break;

        default:
            Console.WriteLine("\nInvalid selection. Please try again.");
            break;
        case "6":
            Console.WriteLine("\nThank you for using the Employee Management System!");
            running = false;
            break;
    }
}