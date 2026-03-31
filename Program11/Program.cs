using System;

class Program
{
    static void Main()
    {
        //int studroll1 = 34;

        //int studroll2 = 45;

        //int studroll3 = 66;

        //int studroll4 = 12;

        //int[] students = { 34, 45, 66, 12 };

        /*
         * Syntax:
           data_type[] array_name={value1,...valueN}

           [] after the data type informs the compiler that the variable is an array and it allocates
            a block of memory as specified by the array.

        An array is a kind of data structure which is used to store the collection
        of items of the same type.
        We can define an array as a collection of similar types of values that are stored in a contiguous memory
        location under a single name.

        Above example shows that we have number of students roll number which is of type integer and the type is 
        same.

         * */

        //System.Console.WriteLine(students[0]);
        //System.Console.WriteLine(students[1]);
        //System.Console.WriteLine(students[2]);
        //System.Console.WriteLine(students[3]);
        //System.Console.ReadKey();

        /*
         
        We can declare array by mentioning the array size using another alternative syntax:

        <data type>[] variable_name=new <data type>[size of the array];
        */
        //int[] student_rollno = new int[5];

        //int[] student_rollno;
        //student_rollno = new int[5];

        //student_rollno[0] = 1;
        //student_rollno[1] = 2;
        //student_rollno[2] = 3;            
        //student_rollno[3] = 4;
        //student_rollno[4] = 5;

        //System.Console.WriteLine(student_rollno[0]);
        //System.Console.WriteLine(student_rollno[1]);
        //System.Console.WriteLine(student_rollno[2]);
        //System.Console.WriteLine(student_rollno[3]);
        //System.Console.WriteLine(student_rollno[4]);

        //System.Console.WriteLine("***************************************");
        //Change array elements

        //System.Console.WriteLine("Changing array elements");

        //student_rollno[2] = 34;

        //student_rollno[1] = 12;

        //student_rollno[4] = 44;

        //System.Console.WriteLine(student_rollno[0]);
        //System.Console.WriteLine(student_rollno[1]);
        //System.Console.WriteLine(student_rollno[2]);
        //System.Console.WriteLine(student_rollno[3]);
        //System.Console.WriteLine(student_rollno[4]);


        //System.Console.WriteLine("Accessing Array elements separately");

        //System.Console.WriteLine($"student_rollno[0]={student_rollno[0]}");
        //System.Console.WriteLine($"student_rollno[1]={student_rollno[1]}");
        //System.Console.WriteLine($"student_rollno[2]={student_rollno[2]}");
        //System.Console.WriteLine($"student_rollno[3]={student_rollno[3]}");
        //System.Console.WriteLine($"student_rollno[4]={student_rollno[4]}");

        //System.Console.WriteLine("***************************************");


        //System.Console.WriteLine("Accessing Array elements using for loop");

        //for(int i=0;i<student_rollno.Length-1;i++)
        //{
        //    System.Console.WriteLine($"student_rollno[{i}]={student_rollno[i]}");
        //}

        //System.Console.WriteLine("***************************************");
        ////for each loop in C#
        //foreach(int roll_no in student_rollno)
        //{
        //    System.Console.WriteLine(roll_no);
        //}



        //Example 2
        //int[] numbers = new int[4];

        //System.Console.WriteLine("Before initialization display the array elements");
        //for(int x=0;x<numbers.Length;x++)
        //{
        //    System.Console.WriteLine($"numbers[{x}]={numbers[x]}");
        //}

        //numbers[0] = 22;
        //numbers[1] = 44;
        //numbers[2] = 51;
        //numbers[3] = 11;

        //System.Console.WriteLine("After initialization display the array elements");
        //for (int x = 0; x < numbers.Length; x++)
        //{
        //    System.Console.WriteLine($"numbers[{x}]={numbers[x]}");
        //}

        //Example 3

        int[] numbers = new int[10];

        System.Console.WriteLine("*************Before Initialization****************");

        for (int x = 0; x < numbers.Length; x++)
        {
            System.Console.WriteLine(numbers[x] + " ");
        }
        System.Console.WriteLine("***************************************");
        System.Console.WriteLine();
        int newValue = 0;

        Random rnd = new Random();
        System.Console.WriteLine("************After initialization*********************");
        for (int i = 0; i < numbers.Length; i++)
        {
            newValue = rnd.Next(1, 101);
            numbers[i]=newValue;
        }
        System.Console.WriteLine("*********Displaying********************");
        for (int x = 0; x < numbers.Length; x++)
        {
            System.Console.WriteLine(numbers[x] + " ");
        }
        System.Console.WriteLine("***************************************");


        System.Console.ReadKey();
    }
}