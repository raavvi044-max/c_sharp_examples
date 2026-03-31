
//Operators
class Program
{
    static void Main()
    {

        /*
         * Assignment Operators
         * = -> Assigns to
         += ->Add and assigns to
         -= -> Subtract and assigns to
        *= -> Multiply and assigns to
        %= -> Remainder and assigns to
        */
        //Created 2 variables of int data type
        //int x = 120;
        //int y;
        //assigning value of x to y
        //y = x;
        //System.Console.WriteLine(x);
        //System.Console.WriteLine(y);
        //x = x + 5;
        //x += 5;
        //System.Console.WriteLine(x);
        //x=x-10
        //x -= 10;
        //System.Console.WriteLine(x);
        //y=y*5
        //y*= 5;
        //System.Console.WriteLine(y);
        //y=y%12
        //y %= 11;
        //System.Console.WriteLine(y);
        //System.Console.ReadKey();

        /************************************************/
        /*Increment and Decrement Operators*/

        // ++ - Increment
        // -- - Decrement
        //int x = 10;
        ////x=x+10
        //x++;
        //System.Console.WriteLine(x);
        //x--;
        //System.Console.WriteLine(x);


        // a++ - Post Incrementation (First it returns value , then increments)
        // ++a - Pre Incrementation (First it increments value, then returns)
        // a-- - Post Decrementation (First it returns value, then decrements)
        // --a - Pre Decrementation (First it decrements value, then returns)

        //int a = 10;
        //System.Console.WriteLine(++a);
        //System.Console.WriteLine(a++);
        //System.Console.WriteLine(a);
        //System.Console.WriteLine(--a);
        //System.Console.WriteLine(a--);
        //System.Console.WriteLine(a);

        /************************************************/

        /*Comparison Operators*/

        //Used to compare two values and returns either true or false based on the 
        // condition
        // == equal to
        // != not equal to
        // < less then
        // > greater than
        // <= less then or equal to
        // >= greater than or equal to
        //int x = 100, y = 200;
        //bool b1;
        //here checking whether x and y are equal
        //b1 = (x == y);
        //System.Console.WriteLine(b1);
        ////here checking x and y are not equal
        //b1 = (x != y);
        //System.Console.WriteLine(b1);
        //here checking whether x is less than y
        //b1 = (x < y);
        //System.Console.WriteLine(b1);
        //here checking x is greater than y
        //b1 = (x > y);
        //System.Console.WriteLine(b1);
        //here checking whether x is less than or equal to y
        //b1 = (x <= y);
        //System.Console.WriteLine(b1);
        //here checking x is greater than or equal to y
        //b1 = (x >= y);
        //System.Console.WriteLine(b1);

        /*************************************************/
        /*Logical Operators*/
        // && - And operator(both conditions must be true)
        // || - Or operator(Any one conditions must be true)
        // ! - Not(Given condition will be reverse)

        //int x = 10, y = 15, z = 10;
        ////and
        //bool and_result = ((x==y)&&(y>z));
        //System.Console.WriteLine(and_result);
        ////or
        //bool or_result = ((x == y) || (y > z));
        //System.Console.WriteLine(or_result);
        ////not
        //bool not_result = !(x==y);
        //System.Console.WriteLine(not_result);

        //Concatenation Operator
        //+ operator is concatenation operator which attaches two values and returns
        // a string.
        // String+Number
        // String + String
        // Number + String

        //Example 1

        //string name1 = "Rajesh";

        //string name2 = "Suresh";

        //string combined_names;

        //concatenate name 1 and name2 and store the result in combined_names

        //combined_names = name1 + " "+ name2;
        //System.Console.WriteLine(name1);
        //System.Console.WriteLine(name2);
        //System.Console.WriteLine(combined_names);

        //Second Example
        //string name = "Raj";
        //int age = 21;
        //int roll_no = 55;
        //string message1 = "Hello " + name;
        //string message2 = "Your age is " + age;
        //string message3 = name + " " + " your roll number is " + roll_no;
        //System.Console.WriteLine(message1);
        //System.Console.WriteLine(message2);
        //System.Console.WriteLine(message3);

        //Ternary Operator
        /* Syntax:
         (condition)?value1:value2;
        */
        // Checks for the given condition , it returns the value1 if the given 
        // condition is true, and it returns value2 if the given condition is
        // false.
        //Example 1
        //int x = 155;
        //int x = 90;
        //string s = ((x>100) ? "Greater than 100" : "Less than 100 ");
        //System.Console.WriteLine(s);

        //Example 2
        int age = 14;
        string eligible = ((age > 18) ? "Eligible to vote" : "Not eligible to vote");
        System.Console.WriteLine(eligible);


    }
}