class Program
{
    static void Main()
    {
        /*
         While Loop
        Syntax:

        initialization;
        while(condition)
        {

         body of while loop
         increment/decrement;

        }

        While loop is used to execute set of statements as long as the condition 
        is true.Once the condition is False, it will exit from the while loop.

        */

        //Example 1

        //int i = 1;

        ////print number 1 to 15 using while loop

        //while(i<16)
        //{
        //    System.Console.Write(i+"  ");
        //    i = i + 1;

        //}
        //System.Console.WriteLine();
        //System.Console.ReadKey();

        //Example 2
        //Print 10 to 1

        //int x = 10;
        //while(x>0)
        //{
        //    System.Console.Write(x + "  ");
        //    x = x - 1;
        //}
        //System.Console.WriteLine();
        //System.Console.ReadKey();
        //Print 25 to 35 using while loop


        /* do while loop
        Syntax:
        initialization;
        do
        {

        body of do while loop
        increment/decrement

        }while(condition);

        do while loop is used to execute a set of atatements as long as the 
        condition is True.
        It is same as while loop, but the difference is it executes at least
        one time even though the condition is false,because it does not check
        the condition for the first time.

         */

        int i = 1;

        do
        {
            System.Console.WriteLine(i);
            i++;

        } while (i <= 10);
        System.Console.ReadKey();
    }
}
