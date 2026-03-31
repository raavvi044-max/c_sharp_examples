 class ProgramVariables
{
    static void Main()
    {
        
            /*
             - A variable is a named memory location in RAM to stor a particular type of value temporarily 
             while the program is running.
             
             - All the variables stored in temporary memory(RAM).

             - While declaring the variables data type should be mandatory.Based on the data type the amount
               of memory will be allocated.

             - Once we declare a variable we cannot change the variable name or its data type.

             - A variable can store only one value, if we assign another value the old value will be overwritten.

             - We can change the value of a variable any number of times.

             - The variable memory will be allocated when the program execution starts and all the variables 

               will be deleted or deallocated from memory automatically at the end of the program.


             Syntax to create a vairable

             datatype variableName;

             variableName=value;

            * Rules to be followed for declaring a variable
            * 
            * Variable name should not contain any spaces.
            * 
            * Variable name should not have special characters except underscore.
            * 
            * Duplicate variable names are not allowed.
            * 
            * Variable name cannot be same as keywords.
            * 
            * Variable name should not start with any numbers.
            */

        int roll_no;

        roll_no = 25;

        string student_name;

        student_name = "Rahul";

        System.Console.WriteLine("Variables Example");
        System.Console.Write("Student name is: ");
        System.Console.Write(student_name);
        System.Console.WriteLine();
        System.Console.Write("Roll no is: ");
        System.Console.Write(roll_no);
        System.Console.ReadKey();
        
    }
}

