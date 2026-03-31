class Employee_OOP
{
    static void Main()
    {
        //create an array to hold the employee objects

        Employee[] employees = new Employee[4];

        //get details for each employee and create a new object for them
        for(int i=0;i<employees.Length;i++)
        {
            System.Console.WriteLine($"Please enter details for employee #{(i+1)}: ");
            System.Console.Write("Employee Name: ");
            string name=System.Console.ReadLine();

            System.Console.Write("Employee ID: ");
            int id=int.Parse(System.Console.ReadLine());

            System.Console.Write("Employee Age: ");
            int age=int.Parse(System.Console.ReadLine());

            System.Console.Write("Employee Salary: ");
            int salary=int.Parse(System.Console.ReadLine());

            //create a new employee object and add it to the array
            employees[i] = new Employee();
            employees[i].employeeName = name;
            employees[i].employeeAge = age;
            employees[i].employeeID = id;
            employees[i].salary= salary;


            System.Console.WriteLine("****************************************");
            //Display details for employees
            System.Console.WriteLine("\n Employee Details");
            System.Console.WriteLine($"Employee Name: {employees[i].employeeName}");
            System.Console.WriteLine($"Employee ID: {employees[i].employeeID}");
            System.Console.WriteLine($"Employee Age: {employees[i].employeeAge}");
            System.Console.WriteLine($"Employee Salary: {employees[i].salary}");
            System.Console.WriteLine("****************************************");

            System.Console.ReadKey();
        }
    }
}