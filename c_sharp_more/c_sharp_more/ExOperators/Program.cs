class ExOperators
{
    static void Main()
    {


        //Asignment operators

        //int x = 120;
        //int y;

        //y = x;
        //System.Console.WriteLine(x);
        //System.Console.WriteLine(y);

        //x = x + 5;
        //x += 2;
        //y += 4;

        //System.Console.WriteLine(x);
        //System.Console.WriteLine(y);

        //x -= 4;
        //y -= 6;
        //System.Console.WriteLine(x);
        //System.Console.WriteLine(y);

        //y = y * 5;

        //y *= 2;//y=y*2

        //System.Console.WriteLine(y);

        //x = 12;
        //y = 5;

        //int z = x % y;

        //y %= 2;//y=y%2

        //System.Console.WriteLine(z);
        //System.Console.WriteLine(y);

        /******************************************************************/

        //Increment and Decrement Operators

        //++ - Increment
        //-- - Decrement

        //int x = 10;

        //x++;
        //System.Console.WriteLine(x);
        //x--;
        //System.Console.WriteLine(x);

        //a++ - Post Incrementation (First it returns value,then increments)
        //++a - Pre Incrementation (First it increments value, then returns)
        //a-- - Post Decrementation (First it returns value, then decrements)
        //--a - Pre Decrementation (First it decrements value, then returns)
        //int a = 10;

        //System.Console.WriteLine(++a);
        //System.Console.WriteLine(a++);
        //System.Console.WriteLine(a);
        //System.Console.WriteLine(--a);
        //System.Console.WriteLine(a--);
        //System.Console.WriteLine(a);
        /******************************************************************/

        //Comparison Operators
        //Used to compare two values and returns either true or false based on the condition

        // == equal to
        // != not equal to
        // < less than
        // > greater than
        // <= less than or equal to
        // >= greater than or equal to
        //int x = 100, y = 200;
        //bool b1;

        //b1 = (x == y);

        //System.Console.WriteLine(b1);
        //b1 = (x != y);
        //System.Console.WriteLine(b1);

        //b1=(x<y);
        //System.Console.WriteLine(b1);

        //b1 = (x > y);
        //System.Console.WriteLine(b1);

        //b1=(x<=y);
        //System.Console.WriteLine(b1);

        //b1= (x>=y);

        //System.Console.WriteLine(b1);
        /******************************************************************/


        // Logical Operators

        // && - AND operator( both conditions must be true - true)
        // || - OR operator (Any one conditions must be true - true)
        // ! - NOT Operator(Given condition will be reverse)

        //int x = 10, y = 15, z = 10;
        ////int x = 10, y = 10, z = 9;

        //// and

        //bool and_result = ((x == y) && (y > z));

        //System.Console.WriteLine(and_result);

        //bool or_result = ((x == y) || (y > z));

        //System.Console.WriteLine(or_result);

        //bool not_result = !(x == y);

        //System.Console.WriteLine(not_result);



        //Concatenation Operator
        // + operator is concatenation operator which attaches two values and returns a string.

        // String + number
        // String + String
        // Number + String

        //Example 1

        //string name1 = "Rajesh";

        //string name2 = "Suresh";

        //string combined_names;

        //concatenate name1 and name2 and store the result in combined_names
        //combined_names =name1 + " "+ name2;

        //System.Console.WriteLine(name1);
        //System.Console.WriteLine(name2);
        //System.Console.WriteLine(combined_names);

        //Example 2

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
        /*
         *   Syntax:
         *   
         *   (condition) ? value1 : value2;
         */

        //Example 1

        //int x = 155;

        //string s = ((x>100) ? "Greater than 100" : "Less than 100");
        //System.Console.WriteLine(s);

        //Example 2

        int age = 14;

        string eligible = ((age > 18) ? "Eligible to vote" : "Not eligible to vote");
        System.Console.WriteLine(eligible);

        System.Console.ReadKey();


    }
}