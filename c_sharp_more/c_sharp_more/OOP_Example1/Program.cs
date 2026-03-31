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
         *
         *
         *
         * 
         */
    }
}
