using Dapper;
using EmployeeManagementSystem.Dtos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services
{
    internal class EmployeeService
    {
        SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource =".",
            InitialCatalog = "EmployeeManagementDB",
            UserID="sa",
            Password="sasa@123",
            TrustServerCertificate = true

        };

        public void TestConnection()
        {
            using IDbConnection db = new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();
            Console.WriteLine("Connection Success");
        }

        public void Read()
        {

            using IDbConnection db =
        new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();
            List<EmployeeDto> lst = db.Query<EmployeeDto>(
        @"SELECT
            e.EmployeeId,
            e.EmployeeName,
            e.Age,
            e.Gender,
            e.Email,
            e.Salary,
            d.DepartmentName
          FROM Employees e
          INNER JOIN Departments d
            ON e.DepartmentId = d.DepartmentId"
    ).ToList();

            foreach (EmployeeDto employee in lst)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Employee ID: " + employee.EmployeeId);
                Console.WriteLine("Employee Name: " + employee.EmployeeName);
                Console.WriteLine("Age: " + employee.Age);
                Console.WriteLine("Gender: " + employee.Gender);
                Console.WriteLine("Email: " + employee.Email);
                Console.WriteLine("Salary: " + employee.Salary);
                Console.WriteLine("Department: " + employee.DepartmentName);
            }

            Console.WriteLine("--------------------------------");
        }

        public void Create()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.Write("Enter Employee Name: ");
            string employeeName = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Gender: ");
            string gender = Console.ReadLine()!;

            Console.Write("Enter Email: ");
            string email = Console.ReadLine()!;

            Console.Write("Enter Salary: ");
            decimal salary = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter Department ID: ");
            int departmentId = Convert.ToInt32(Console.ReadLine());

            string query = @"
        INSERT INTO Employees
        (EmployeeName, Age, Gender, Email, Salary, DepartmentId)
        VALUES
        (@EmployeeName, @Age, @Gender, @Email, @Salary, @DepartmentId)
    ";

            int result = db.Execute(query, new
            {
                EmployeeName = employeeName,
                Age = age,
                Gender = gender,
                Email = email,
                Salary = salary,
                DepartmentId = departmentId
            });

            string message = result > 0
                ? "Employee inserted successfully."
                : "Employee insertion failed.";

            Console.WriteLine(message);
        }


        public void Update()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.Write("Enter Employee ID: ");
            int employeeId = Convert.ToInt32(Console.ReadLine());

            EmployeeDto? item = db
                .Query<EmployeeDto>(
                    "SELECT * FROM Employees WHERE EmployeeId = @EmployeeId",
                    new { EmployeeId = employeeId }
                )
                .FirstOrDefault();

            if (item == null)
            {
                Console.WriteLine("Employee not found!");
                return;
            }

            Console.Write("Employee Name (" + item.EmployeeName + "): ");
            string employeeNameInput = Console.ReadLine()!;

            string employeeName = string.IsNullOrWhiteSpace(employeeNameInput)
                ? item.EmployeeName
                : employeeNameInput;

            Console.Write("Age (" + item.Age + "): ");
            string ageInput = Console.ReadLine()!;

            int age = string.IsNullOrWhiteSpace(ageInput)
                ? item.Age
                : Convert.ToInt32(ageInput);

            Console.Write("Gender (" + item.Gender + "): ");
            string genderInput = Console.ReadLine()!;

            string gender = string.IsNullOrWhiteSpace(genderInput)
                ? item.Gender
                : genderInput;

            Console.Write("Email (" + item.Email + "): ");
            string emailInput = Console.ReadLine()!;

            string email = string.IsNullOrWhiteSpace(emailInput)
                ? item.Email
                : emailInput;

            Console.Write("Salary (" + item.Salary + "): ");
            string salaryInput = Console.ReadLine()!;

            decimal salary = string.IsNullOrWhiteSpace(salaryInput)
                ? item.Salary
                : Convert.ToDecimal(salaryInput);

            Console.Write("Department ID (" + item.DepartmentId + "): ");
            string departmentIdInput = Console.ReadLine()!;

            int departmentId = string.IsNullOrWhiteSpace(departmentIdInput)
                ? item.DepartmentId
                : Convert.ToInt32(departmentIdInput);

            string query = @"
        UPDATE Employees
        SET
            EmployeeName = @EmployeeName,
            Age = @Age,
            Gender = @Gender,
            Email = @Email,
            Salary = @Salary,
            DepartmentId = @DepartmentId
        WHERE EmployeeId = @EmployeeId
    ";

            int result = db.Execute(query, new
            {
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                Age = age,
                Gender = gender,
                Email = email,
                Salary = salary,
                DepartmentId = departmentId
            });

            string message = result > 0
                ? "Employee updated successfully."
                : "Employee update failed.";

            Console.WriteLine(message);
        }

        public void Search()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.Write("Enter Employee ID: ");
            int employeeId = Convert.ToInt32(Console.ReadLine());

            EmployeeDto? item = db
                .Query<EmployeeDto>(
                    @"SELECT
                e.EmployeeId,
                e.EmployeeName,
                e.Age,
                e.Gender,
                e.Email,
                e.Salary,
                e.DepartmentId,
                d.DepartmentName
              FROM Employees e
              INNER JOIN Departments d
                ON e.DepartmentId = d.DepartmentId
              WHERE e.EmployeeId = @EmployeeId",
                    new { EmployeeId = employeeId }
                )
                .FirstOrDefault();

            if (item == null)
            {
                Console.WriteLine("Employee not found!");
                return;
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Employee ID   : " + item.EmployeeId);
            Console.WriteLine("Employee Name : " + item.EmployeeName);
            Console.WriteLine("Age           : " + item.Age);
            Console.WriteLine("Gender        : " + item.Gender);
            Console.WriteLine("Email         : " + item.Email);
            Console.WriteLine("Salary        : " + item.Salary);
            Console.WriteLine("Department    : " + item.DepartmentName);
            Console.WriteLine("--------------------------------");
        }

        public void Delete()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.Write("Enter Employee ID: ");
            int employeeId = Convert.ToInt32(Console.ReadLine());

            string query = @"
        DELETE FROM Employees
        WHERE EmployeeId = @EmployeeId
    ";

            int result = db.Execute(query, new
            {
                EmployeeId = employeeId
            });

            string message = result > 0
                ? "Employee deleted successfully."
                : "Employee not found!";

            Console.WriteLine(message);
        }
    }
}
