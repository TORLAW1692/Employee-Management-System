// Developer: Tory Lawson
// Date: November 15, 2026
// Purpose: Base class containing information shared by all employees.

public class Employee : IEmployeePay
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Department Department { get; set; }

    public string EmploymentType { get; protected set; }
    public string PayDisplay { get; protected set; }

    public Employee(int id, string name, string departmentName)
    {
        Id = id;
        Name = name;

        // COMPOSITION:
        // An Employee contains a Department object.
        Department = new Department(departmentName);

        EmploymentType = "Employee";
        PayDisplay = "N/A";
    }

        // INTERFACE IMPLEMENTATION:
    // Provides a common method for retrieving employee pay information.
    // Derived classes can override this method to demonstrate polymorphism.
    public virtual string GetPayDetails()
    {
        return PayDisplay;
    }
}

