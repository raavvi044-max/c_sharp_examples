class Program
{
    static void Main()
    {
        /*for loop*/
        /*
        Syntax:
        for(initialization;condition;iteration)
        {
        //body of for loop
        }
        Initialization,condition,iteration(increment/decrement) are written in 
        single line and after initialization the condition will be checked.
        Based on the condition, body of the for loop will be executed and then
        it will increment or decrement.So this is the overview of for loop 
        execution.
        SO initialization will be checked at the initial time or the
        beginning time after that only condition and iteration part will be checked 
        in every loop.
        */

        //Example 1
        //int x;

        //for(int x=1;x<=10;x++)
        //{
        //    System.Console.WriteLine(x);
        //}
        //System.Console.ReadKey();

        //Example 2

        //Counts from 10 to 1

        //for(int i=10;i>0;i--)
        //{
        //    System.Console.WriteLine(i);
        //}
        //System.Console.ReadKey();

        //Example 3
        //int firstValue, secondValue;
        //System.Console.WriteLine("For Loop");
        //System.Console.WriteLine("Remember starting value should be " +
        //"lower than the ending value");
        //System.Console.WriteLine("Please enter the starting integer value: ");
        //firstValue = int.Parse(System.Console.ReadLine());
        //System.Console.WriteLine("Please enter the ending integer value");
        //secondValue = int.Parse(System.Console.ReadLine());
        //int x;
        //for(x=firstValue;x<=secondValue;x++)
        //{
        //    System.Console.WriteLine(x);
        //}
        //System.Console.ReadKey();

        //Example 4
        System.Random rnd = new System.Random();

        int amount = rnd.Next(1, 15);

        for(int i=0;i<=amount;i++)
        {
            System.Console.WriteLine(i);
        }

        System.Console.WriteLine("Your loop just ran {0} number of times",amount);
        System.Console.ReadKey();



    }
}