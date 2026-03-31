class Program2
{

    static void Main()
    {

        /*
         * A variable is a named memory location in RAM to store a particular type
         * of value temporarily while the program is running.
         * 
         * All the varibales stored in temporary memory(RAM).
         * 
         * While declaring the variables data type should be mandatory.
         * Based on the data type the amount of memory will be allocated.
         * 
         * Once we declare a varibale we cannot change the variable name or its data
         * type.
         * A variable can store only one value, if we assign another value, the old value
         * will be overwritten.
         * 
         * We can chnage the value of a variable any number of times.
         * 
         * The variables memory will be allocated when the program execution starts and all the
         * variables will be deleted or deallocated from memory automatically at the end of
         * the program.
         * 
         * Syntax to create a variable:
         * 
         * datatype variableName;
         * 
         * Syntax to set value into a variable
         * 
         * variableName=value;
         * 
         * Syntax to get the value of a variable
         * 
         * variableName
         * 
         * We need to follow some rules for declaring a variable:
         * 
         * ->Variable name should not contain spaces.
         * 
         * ->Variable name should not have special characters except underscore.
         * 
         * -> Duplicate variable names are not allowed.
         * 
         * -> Variable names cannot be same as keywords.
         * 
         */

        int roll_no;
        roll_no = 55;
        string student_name;
        student_name = "Rahul";
        //Here roll_no is a variable
        //which is defined as integer type and student_name is a variable of string type.
        System.Console.WriteLine("Variables Example");
        System.Console.Write("Student name is: ");
        System.Console.Write(student_name);
        System.Console.WriteLine();
        System.Console.Write("Roll no is: ");
        System.Console.Write(roll_no);
        System.Console.ReadKey();
    }
}
