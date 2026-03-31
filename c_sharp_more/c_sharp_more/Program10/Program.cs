class Program
{
    static void Main()
    {
        //continue statement
        //It skips the current iteration and jumps to the next iteration.
        //System.Console.WriteLine("PLease enter any number above number 1 till number 10 " +
        //   "to skip the execution");
        //int skipNumber = int.Parse(System.Console.ReadLine());
        //for (int i = 1; i <= 10; i++)
        //{

        //    if (i == skipNumber)
        //        continue;

        //    System.Console.WriteLine(i);
        //}
        //System.Console.ReadKey();


        //Goto statement
        //It jumps to the specified label within the same method.

        // Syntax: 
        // goto LabelName;

        //System.Console.WriteLine("List of Fruits");
        //System.Console.WriteLine("Apple");
        //System.Console.WriteLine("Orange");
        //System.Console.WriteLine("Grapes");
        //System.Console.WriteLine("Watermelon");

        //goto groceries;

        //System.Console.WriteLine("List of Vegetables");
        //System.Console.WriteLine("Potato");
        //System.Console.WriteLine("Cabbage");
        //System.Console.WriteLine("Onion");
        //System.Console.WriteLine("Cauliflower");

        //groceries:
        //System.Console.WriteLine("List of Groceries");
        //System.Console.WriteLine("Rice");
        //System.Console.WriteLine("Oil");
        //System.Console.WriteLine("Sugar");
        //System.Console.WriteLine("Medicine");

        //System.Console.ReadKey();


        //Nested for loop
        //The inner for loop executes "n" number of times, while the condition outer
        // for loop's condition is true.
        /*
         
        Syntax:

        //Outer for loop
        for(initialization;condition;iteration)
        {
             //Inner for loop
             for(initialization;condition;iteration)
             { 

             }
        }

        */

        System.Console.WriteLine("Nested For Loop Example");
        System.Console.WriteLine("Please enter any number for outer for loop");
        int outer_number = int.Parse(System.Console.ReadLine());
        System.Console.WriteLine("Please enter any number for inner for loop");
        int inner_number = int.Parse(System.Console.ReadLine());

        //Outer for loop
        for(int i=1;i<=outer_number;i++)
        {
            //Inner for loop
            for(int j=1;j<=inner_number;j++)
            {
                System.Console.Write(i);
                System.Console.Write(", ");
                System.Console.Write(j);
                
            }
            System.Console.WriteLine();
        }
        System.Console.ReadKey();


    }
}
