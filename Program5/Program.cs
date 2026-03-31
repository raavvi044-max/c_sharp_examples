class Program
{
    static void Main()
    {
        /*
         Conditional Control Statements
         Control statements are used to control the program execution flow.
         This is used to make the execution flow Jump forward or backward.

         -simple if
         Syntax:

        if(condition)
        {
        //body of if statement

        }
        It executes the if block only if the given condition is ture, it does not execute
        anything if the condition is false.
         */

        //Example(simple if)

        //int x = 25;

        //if(x>0)
        //{
        //    System.Console.WriteLine("x is greater than 0");
        //}

        //if else statement
        /*
         Syntax:

        if(condition)
        {

          if block code

        }else
        {
           else block code

        }

        It executes if block if the given condition is True, it executes the
        else block if the given condition is False.

        */
        //if else

        //int a = -45;

        //if(a>0)
        //{
        //    System.Console.WriteLine("Number is Positive");
        //}else
        //{
        //    System.Console.WriteLine("Number is negative");
        //}
        //Find the number even or odd number using if else
        //In this below example we are Console.ReadLine() for taking the number 
        // from user.
        //System.Console.WriteLine("Even Odd Example using if else");
        //System.Console.WriteLine("*****************************");
        //System.Console.WriteLine("Please enter any number: ");
        //here converting string to integer using int.Parse() method, because
        //by default Console.ReadLine() is taking input as a string.
        //int number = int.Parse(System.Console.ReadLine());
        //if (number % 2 == 0)
        //{
        //    System.Console.WriteLine("Even Number");
        //}
        //else
        //{
        //    System.Console.WriteLine("Odd Number");
        //}

        //System.Console.WriteLine("*****************************");
        /*
         
        Else if
        Syntax:

        if(condition)
        {

          //statement
        }else if(condition)
        {
        //statement

        }
        else if(condition)
        {
        //statement

        }
        ...
        ...
        else{

        //statement
        }

        it executes if block if the first condition is true.
        It executes the first else if block if the second condition is true.
        It executes the second else if block if the third condition is ture..
        It executes else block if all the conditions are False.

        */

        //int marks = 35;
        //int marks;

        //string gradeLetter;

        //System.Console.WriteLine("Please enter your marks: ");
        //marks = int.Parse(System.Console.ReadLine());

        //marks >=85 = A+
        //marks>=60 and <85 = A
        //marks>=50 and <60 =B+
        //marks>=35 and <50 = C
        // else Fail

        //    if(marks>=85)
        //    {
        //        gradeLetter = "A+";
        //    }else if(marks>=60 && marks<85)
        //    {
        //        gradeLetter = "A";

        //    }else if(marks>=50 && marks<60)
        //    {
        //        gradeLetter = "B+";

        //    }else if(marks>=35 && marks<50)
        //    {
        //        gradeLetter = "C";
        //    }
        //    else
        //    {
        //        gradeLetter = "F";
        //    }

        //    System.Console.WriteLine("Your Grade is " + gradeLetter);
        //    System.Console.ReadKey();

        /*Nested if statement*/

        // if statement inside another if statement which is a nested if statement.

        /*
         Syntax:
        if(condition)
        {

            if(condition)
            {


            }else
            {


            }


        }else
        {

            if(condition)
            {


             }
             else
             {


              }


        }

        */

        //Example 1:

        //int x = 150, y = 100;
        //int x, y;

        //System.Console.WriteLine("Please enter the value of x: ");
        //x = int.Parse(System.Console.ReadLine());
        //System.Console.WriteLine("Please enter the value of y: ");
        //y = int.Parse(System.Console.ReadLine());

        //string message;

        //outer if statement
        //if(x>=y)
        //{

        //    //inner if
        //    if(x>y)
        //    {
        //        message = "x is greater than y";
        //    }
        //    else
        //    {
        //        message = "x is equal to y";
        //    }

        //}
        //else
        //{

        //    message = "x is less than y";

        //}
        //System.Console.WriteLine(message);
        //System.Console.ReadKey();


        //Example 2 
        //marks >=85 = A+
        //marks>=60 and <85 = A
        //marks>=50 and <60 =B+
        //marks>=35 and <50 = C
        // else Fail
        int marks = 35;
        string gradeLetter = "";
        System.Console.WriteLine("Please enter your marks: ");
        marks = int.Parse(System.Console.ReadLine());

        if(marks>=35)
        {
            if(marks>=85)
            {
                gradeLetter = "A+";
            }else if(marks>=60 && marks<85)
            {
                gradeLetter = "A";
            }else if(marks>=50 && marks<60)
            {
                gradeLetter = "B+";
            }

        }else
        {
            gradeLetter = "F";
        }

        System.Console.WriteLine("Your Grade is " + gradeLetter);
        System.Console.ReadKey();




    }
}
