using System.ComponentModel;

class OOP_Example1
{
    static void Main()
    {
        /*
         * Object Oriented Programming
         * 
         * - Object Oriented Programming is a programming style/paradigm which provides necesssary guidelines 
         * 
         * for the programmers to write the programs in a well organized,secured, efficient,clean, 
         * 
         * maintainable manner.
         * 
         * - OOP is followed in almost all programming languages such as Java, C++, C# etc.
         * 
         * - As a .NET developer we should know OOP concepts clearly.
         * 
         * - Advantages:
         * 
         *   * Modularity - We can divide large programs into multiple parts called classes.
         *   
         *   * Re-usability - The class created once can be called many times.
         *   
         *   * Security - The members of a class can be public or private.We cannot access private members
         *     outside the class.
         * 
         * 
         * ****************************************************************************************************
         * 
         * Object
         * 
         * - A car can be object, house can be object, laptop can be object, city can be object, so
         * object represents a real world item.
         * 
         * Details are called fields.
         * 
         * An object consists of functionality and details.
         * 
         * Functionality is called as functions or methods or operations.
         * 
         * All objects will be stored in memory area called heap in RAM.
         * 
         *    Object        -----------------
         *                  | Data members   |
         *                   ---------------
         *                  | Methods        |
         *                   ---------------
         *                   
         * 
         * **************************************************************************************************
         * 
         * 
         * Fields
         * 
         * The variables inside objects are called as fields, which is also called as details.
         * 
         * Fields are used to store data.
         * 
         * *************************************************************************************************
         * 
         * Methods
         * 
         * A method is a set of statements to do a particular task in the program.
         * 
         * Methods are also called as functions or operations.
         * 
         * Methods are used to manipulate fields.
         * 
         * Example:
         * 
         *               Object "car1"
         *             
         *            -----------------------------
         *            |   Data members:           |
         *            |    Model   Camry          |
         *            |    Make    Toyota         |
         *            |    Year    2021           |
         *            ----------------------------- 
         *            |    Methods:               |
         *            |    start()                |
         *            |    stop()                 |
         *            |    brake()                |
         *            ------------------------------
         *            
         *            
         ********************************************************************************************
         *
         *
         * Class
         * 
         * A class is a blueprint or a model of object.
         * 
         * A class is used to define the common members of similar objects
         * 
         * For example suppose there are 5 students, each student is an objectm so 5 students are 5 objects.
         * In each student, we want to store "studentid", "studentname", "marks".
         * 
         * So first we have to create a class called Student and we have to create "studentid","studentname",
         * "marks" as members of the "Student" class.
         * 
         * Then we have to create objects based on the class.
         * 
         * A class specifies the list of fields and methods that we want to store in every object.
         * 
         * Memory will not be allocated for a class, so we must create an object for the class in order
         * to access its members.
         * 
         * Class is a model only , no actual data will be stored in the class, whereas Object is the 
         * real instance, actual data will be stored in object only.
         * 
         * We can create any number of objects based on the class.
         * 
         * When an object is created, the following process happens
         * 
         *      * Memory will be allocated in RAM for the object.
         *      * All the fields of the class will be stored in the object.
         *      * Fields of the object will be initialized with default values.
         *             Numerical Fields : 0
         *             Char/string      : null
         *             Bool             : false
         *             DateTime         : 1/1/0001 12:00:00 AM
         *             
         *      * Constructor will be called , constructors will be discussed later.
         *      
         *      
         * All objects are stored in RAM temporarily, objects are created when the program execution starts.
         * Objects are automatically deleted when the program execution ends.
         * 
         * Each objects memory will be allocated separately in RAM.
         * 
         * 
         *                                class "Student"
         *                     -----------------------------------------        
         *                     |         Data members
         *                     |         studentID
         *                     |         studentName
         *                     |         marks1
         *                     |         marks2
         *                     |         marks3
         *                     |         totalmarks
         *                     |         averagenarks
         *                      ---------------------------------------------        
         *                     |         Methods
         *                     |         
         *                     |         calculateTotalMarks()
         *                     |         calculateAverageMarks()
         *                     |  
         *                      ---------------------------------------------
         *
         *
         *
         *
         *                         Object "student1"
         *      
         *                      --------------------------        
         *                     |         Data members
         *                     |         studentID 1
         *                     |         studentName Raj
         *                     |         marks1      54
         *                     |         marks2      65
         *                     |         marks3      75
         *                     |         totalmarks  194
         *                     |         averagenarks 64.66
         *                      ---------------------------------------------        
         *                     |         Methods
         *                     |         
         *                     |         calculateTotalMarks()
         *                     |         calculateAverageMarks()
         *                     |  
         *                      ---------------------------------------------
         *                      
         *                      
         *                      
         *                         Object "student2"
         *      
         *                      --------------------------        
         *                     |         Data members
         *                     |         studentID  2
         *                     |         studentName Rahul
         *                     |         marks1      45
         *                     |         marks2      88
         *                     |         marks3      92
         *                     |         totalmarks  225
         *                     |         averagenarks 75
         *                      ---------------------------------------------        
         *                     |         Methods
         *                     |         
         *                     |         calculateTotalMarks()
         *                     |         calculateAverageMarks()
         *                     |  
         *                      ---------------------------------------------
         *
         *
         *
         *   Syntax for creating a class
         *   
         *   accessModifier modifier class ClassName
         *   {
         *   
         *         Fields
         *         
         *         Methods
         *         
         *         Constructor
         *         
         *         Properties
         *         
         *         Events
         *         
         *         Destructors
         *      
         *   
         *   
         *   }
         *
         *
         * Here class is a keyword.
         * accessModifier can be of two types:
         *  - internal
         *  - public
         *  
         *  Internal class is accessible within the same assembly.
         *  
         *  Public class is accessible in the same assembly and also in other assemblies.
         *  
         *  modifier can be of
         *  
         *   - static
         *   - abstract
         *   - sealed
         *   - partial
         *   
         *   static class contains only static members.
         *   
         *   abstract class can additionally contain abstract methods
         *   
         *   sealed class can't be inherited.
         *   
         *   Multiple partial classes that have same name are combined into single class.
         *   
         *   
         *  Syntax for creating reference variables
         *  -----------------------------------------------
         *  Classname ReferenceVariablename;
         *  
         *  Syntax for creating object (in heap):
         *  -------------------------------------------------
         *  new Classname();
         *  
         *  
         *  We can write like this also
         *  
         *  ReferenceVariablename= new Classname();
         *  
         *           OR
         *  We can write like this also
         *  
         *  ClassName ReferenceVariblename = new Classname();
         *  
         *  Here new is a keyword
         * 
         * 
         * 
         * Memory allocation Of Objects
         * 
         *  - All the reference variables are stored in a memory area called "stack" in RAM.
         *    For every method call a "stack" will be created automatically.
         *    
         *  - All the objects are stored in a meory area called "heap" in RAM.
         *    For entire application a "heap" memory will be created.
         *    
         *  - We must store the address of an object into the reference variable, otherwise we can't
         *    access the object.
         *    
         *    
         *    
         *       Stack                                                  Managed Heap
         *         
         *    -------------------------                    -----------------------------      
         *   |                         |                   |                           |   
         *   |         variable        |                   |                           | 
         *   | ....................    |                   |                           |
         *   | | address of object.|------------------------------->   object          |
         *   | |...................|   |                   |         | member1   |     |
         *   |                         |                   |         | member2   |     | 
         *   |                         |                   |         --------------    |
         *    --------------------------                   -----------------------------
         *    
         *    
         *    Fields:
         *    
         *    Syntax for creating a field:
         *    
         *    accessModiFier modiFier type FieldName;
         *    
         *    Here we will have different access modifier 
         *    - private
         *    - protected
         *    - private protected
         *    - internal
         *    - protected internal
         *    - public
         *    
         *    Here we will have modifier:
         *    
         *    - static
         *    - const
         *    - readonly
         *    
         *    static fields are common to all objects, which are accessible with class name.
         *    
         *    const field's value can't be modified.
         *    Compiler replaces al constant names with respective value.
         *    const is by default static.
         *    
         *    readonly field's value can't be modified.
         *    
         *    modifier is optional while declaring the fields.
         *    
         *    type can be integer, string char, structures, delegates etc.
         *    
         *    fieldname can be any variablename or identifier name.
         *    
         *    
         *    
         *  Add a class library to main sample project
         *  ----------------------------------------------
         *  - First right click on the top solution and add new project.
         *  
         *  - Then select class library , give project name in this example we have renamed to Fieldclass1.
         *  If you don't want to rename class library by default it will come ClassLibrary1.
         *  
         *  - Right click on the main sample project and select Add Project reference , there you 
         *  need to select the class library which you have just created which will available under 
         *  the Project section.
         *  - Select checkbox tick then continue.
         *  
         *  - Once its done then go to main sample project , verify its added or not by going to 
         *  Dependencies then select Project where you can see the class library name.
         *  
         *  
         *  
         
         *  
         *           OR
         *  We can write like this also
         *  
         *  ClassName ReferenceVariblename = new Classname();
         *  
         *  Here new is a keyword
         *  
         */

        //create reference variables
        //*Syntax for creating reference variables
        // * -----------------------------------------------
        // *Classname ReferenceVariablename;
        //*
        //*Syntax for creating object(in heap):

        //*-------------------------------------------------
        //*new Classname();
        //*
        //*
       
        //Employee employee1, employee2;

        //*ReferenceVariablename = new Classname();
        //create objects
        //employee1 = new Employee();
        //employee2 = new Employee();

        //We can write like this also
        // *
        // * ClassName ReferenceVariblename = new Classname();
        //*
        //*Here new is a keyword

        //*We can write like this also
        //*
        
        Employee employee1  = new Employee();
        Employee employee2 = new Employee();

        employee1.employeeID = 1001;
        employee1.employeeName = "Rakesh";
        employee1.employeeAge = 32;
        employee1.salary = 25000;

        employee2.employeeID = 2001;
        employee2.employeeName = "Suresh";
        employee2.employeeAge = 24;
        employee2.salary = 15000;

        //get values from fields
        System.Console.WriteLine("Employee 1: ");
        System.Console.WriteLine($"Employee Name:{employee1.employeeName}");
        System.Console.WriteLine($"Employee ID: {employee1.employeeID}");
        System.Console.WriteLine($"Employee Age: {employee1.employeeAge}");
        System.Console.WriteLine($"Employee Salary: {employee1.salary}");

        System.Console.WriteLine("Employee 2: ");
        System.Console.WriteLine($"Employee Name:{employee2.employeeName}");
        System.Console.WriteLine($"Employee ID: {employee2.employeeID}");
        System.Console.WriteLine($"Employee Age: {employee2.employeeAge}");
        System.Console.WriteLine($"Employee Salary: {employee2.salary}");


        System.Console.ReadKey();


    }
}
