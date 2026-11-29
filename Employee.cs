// Developer: Tory Lawson
// Date: November 29, 2026
// Purpose: Defines the abstract employee base class containing
// shared employee information and requiring derived classes
// to implement their own pay-display behavior.

public abstract class Employee : IEmployeePay
{
    // ACCESS SPECIFIERS:
    // Public getters allow employee information to be displayed.
    // Private setters prevent outside code from changing identity
    // and department assignments after construction.
    public int Id { get; private set; }
    public string Name { get; private set; }
    public Department Department { get; private set; }
    public string EmploymentType { get; protected set; }
    public string PayDisplay { get; protected set; }

    protected Employee(int id, string name, string departmentName)
    {
        Id = id;
        Name = name;

        // COMPOSITION:
        // An Employee contains a Department object.
        Department = new Department(departmentName);

        EmploymentType = "Employee";
        PayDisplay = "N/A";
    }

    // ABSTRACTION:
    // Implements the IEmployeePay contract by requiring derived classes
    // to provide their own pay-display behavior.
    public abstract string GetPayDetails();

    // CONSTRUCTOR OVERLOADING:
    // Allows an existing Department object to be supplied.
    protected Employee(int id, string name, Department department)
        : this(id, name, department.Name)
    {
        Department = department;
    }
}

