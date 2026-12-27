
using EmployeeManagementSystem.Services;

EmployeeService employeeService = new EmployeeService();
DepartmentService departmentService = new DepartmentService();

while (true)
{
    Console.WriteLine("====================================");
    Console.WriteLine("       MANAGEMENT SYSTEM");
    Console.WriteLine("====================================");
    Console.WriteLine("1. Employee Management");
    Console.WriteLine("2. Department Management");
    Console.WriteLine("0. Exit");
    Console.WriteLine("====================================");

    Console.Write("Enter your choice: ");
    string choice = Console.ReadLine()!;

    switch (choice)
    {
        case "1":
            // Employee Management Menu
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("====================================");
                Console.WriteLine("       EMPLOYEE MANAGEMENT");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. View All Employees");
                Console.WriteLine("3. Search Employee");
                Console.WriteLine("4. Update Employee");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("====================================");

                Console.Write("Enter your choice: ");
                string employeeChoice = Console.ReadLine()!;

                switch (employeeChoice)
                {
                    case "1":
                        employeeService.Create();
                        break;

                    case "2":
                        employeeService.Read();
                        break;

                    case "3":
                        employeeService.Search();
                        break;

                    case "4":
                        employeeService.Update();
                        break;

                    case "5":
                        employeeService.Delete();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                if (employeeChoice == "0")
                {
                    break;
                }

                Console.WriteLine();
            }
            break;

        case "2":
            // Department Management Menu
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("====================================");
                Console.WriteLine("       DEPARTMENT MANAGEMENT");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Create Department");
                Console.WriteLine("2. View Departments");
                Console.WriteLine("3. Update Department");
                Console.WriteLine("4. Delete Department");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("====================================");

                Console.Write("Enter your choice: ");
                string departmentChoice = Console.ReadLine()!;

                switch (departmentChoice)
                {
                    case "1":
                        departmentService.Create();
                        break;

                    case "2":
                        departmentService.Read();
                        break;

                    case "3":
                        departmentService.Update();
                        break;

                    case "4":
                        departmentService.Delete();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                if (departmentChoice == "0")
                {
                    break;
                }

                Console.WriteLine();
            }
            break;

        case "0":
            Console.WriteLine("Goodbye!");
            return;

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }

    Console.WriteLine();
}
