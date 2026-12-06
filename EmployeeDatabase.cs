using Microsoft.Data.Sqlite;

// Developer: Tory Lawson
// Date: December 6, 2026
// Purpose: Initializes the SQLite database used by the
// Employee Management System.

public static class EmployeeDatabase
{
    private const string ConnectionString = "Data Source=employees.db";

    public static void Initialize()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Employees (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Department TEXT NOT NULL,
                EmploymentType TEXT NOT NULL,
                PayAmount REAL NOT NULL
            );
        ";

        command.ExecuteNonQuery();
    }

    // CREATE: Store a new employee in the SQLite database.
    public static void CreateEmployee(
        string name,
        string department,
        string employmentType,
        decimal payAmount)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
        INSERT INTO Employees
        (Name, Department, EmploymentType, PayAmount)
        VALUES
        ($name, $department, $employmentType, $payAmount);
    ";

        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$department", department);
        command.Parameters.AddWithValue("$employmentType", employmentType);
        command.Parameters.AddWithValue("$payAmount", (double)payAmount);

        command.ExecuteNonQuery();
    }

    // READ: Retrieve all employees from SQLite.
    public static List<Employee> GetAllEmployees()
    {
        List<Employee> employees = new List<Employee>();

        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
        SELECT Id, Name, Department, EmploymentType, PayAmount
        FROM Employees
        ORDER BY Id;
    ";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string department = reader.GetString(2);
            string employmentType = reader.GetString(3);
            decimal payAmount = Convert.ToDecimal(reader.GetDouble(4));

            // POLYMORPHISM AND INHERITANCE:
            // Reconstruct the correct employee type from SQLite.
            if (employmentType == "Hourly")
            {
                employees.Add(
                    new HourlyEmployee(id, name, department, payAmount)
                );
            }
            else if (employmentType == "Salaried")
            {
                employees.Add(
                    new SalariedEmployee(id, name, department, payAmount)
                );
            }
        }

        return employees;
    }

    // UPDATE: Modify an existing employee record in SQLite.
    public static bool UpdateEmployee(
        int id,
        string name,
        string department,
        string employmentType,
        decimal payAmount)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
        UPDATE Employees
        SET Name = $name,
            Department = $department,
            EmploymentType = $employmentType,
            PayAmount = $payAmount
        WHERE Id = $id;
    ";

        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$department", department);
        command.Parameters.AddWithValue("$employmentType", employmentType);
        command.Parameters.AddWithValue("$payAmount", (double)payAmount);

        int rowsAffected = command.ExecuteNonQuery();

        return rowsAffected > 0;
    }

    // DELETE: Remove an employee record from SQLite.
    public static bool DeleteEmployee(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"
        DELETE FROM Employees
        WHERE Id = $id;
    ";

        command.Parameters.AddWithValue("$id", id);

        int rowsAffected = command.ExecuteNonQuery();

        return rowsAffected > 0;
    }
}