
using Dapper;
using EmployeeManagementSystem.Dtos;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;

namespace EmployeeManagementSystem.Services
{
    internal class DepartmentService
    {
        SqlConnectionStringBuilder _sqlConnectionStringBuilder =
            new SqlConnectionStringBuilder()
            {
                DataSource = ".",
                InitialCatalog = "EmployeeManagementDB",
                UserID = "sa",
                Password = "sasa@123",
                TrustServerCertificate = true
            };

        public void TestConnection()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.WriteLine("Connection Success");
        }

        public void Read()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            List<DepartmentDto> lst = db
                .Query<DepartmentDto>("SELECT * FROM Departments")
                .ToList();

            foreach (DepartmentDto department in lst)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine("Department ID: " + department.DepartmentId);
                Console.WriteLine("Department Name: " + department.DepartmentName);
            }

            Console.WriteLine("--------------------------------");
        }
        public void Create()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.Write("Enter Department Name: ");
            string departmentName = Console.ReadLine()!;

            string query = @"
                INSERT INTO Departments
                (DepartmentName)
                VALUES
                (@DepartmentName)
            ";

            int result = db.Execute(query, new
            {
                DepartmentName = departmentName
            });

            string message = result > 0
                ? "Department inserted successfully."
                : "Department insertion failed.";

            Console.WriteLine(message);
        }

        public void Update()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.Write("Enter Department ID: ");
            int departmentId = Convert.ToInt32(Console.ReadLine());

            DepartmentDto? item = db
                .Query<DepartmentDto>(
                    "SELECT * FROM Departments WHERE DepartmentId = @DepartmentId",
                    new { DepartmentId = departmentId }
                )
                .FirstOrDefault();

            if (item == null)
            {
                Console.WriteLine("Department not found!");
                return;
            }

            Console.Write("Department Name (" + item.DepartmentName + "): ");
            string departmentNameInput = Console.ReadLine()!;

            string departmentName = string.IsNullOrWhiteSpace(departmentNameInput)
                ? item.DepartmentName
                : departmentNameInput;

            string query = @"
                UPDATE Departments
                SET DepartmentName = @DepartmentName
                WHERE DepartmentId = @DepartmentId
            ";

            int result = db.Execute(query, new
            {
                DepartmentId = departmentId,
                DepartmentName = departmentName
            });

            string message = result > 0
                ? "Department updated successfully."
                : "Department update failed.";

            Console.WriteLine(message);
        }

       
        public void Delete()
        {
            using IDbConnection db =
                new SqlConnection(_sqlConnectionStringBuilder.ConnectionString);

            db.Open();

            Console.Write("Enter Department ID: ");
            int departmentId = Convert.ToInt32(Console.ReadLine());

            string query = @"
                DELETE FROM Departments
                WHERE DepartmentId = @DepartmentId
            ";

            int result = db.Execute(query, new
            {
                DepartmentId = departmentId
            });

            string message = result > 0
                ? "Department deleted successfully."
                : "Department not found!";

            Console.WriteLine(message);
        }
    }
}
