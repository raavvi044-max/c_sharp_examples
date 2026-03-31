class Goto_Example
{
    static void Main()
    {
        //Goto statement
        //it jumps to the specified label within the same method.

        //Syntax:
        //goto labelName;

        System.Console.WriteLine("List of Fruits");
        System.Console.WriteLine("Apple");
        System.Console.WriteLine("Orange");
        System.Console.WriteLine("Grapes");
        System.Console.WriteLine("Watermelon");

        goto groceries;

        System.Console.WriteLine("List of Vegetables");
        System.Console.WriteLine("Potato");
        System.Console.WriteLine("Cabbage");
        System.Console.WriteLine("Onion");
        System.Console.WriteLine("Cauliflower");


        groceries:
        System.Console.WriteLine("List of Groceries");
        System.Console.WriteLine("Rice");
        System.Console.WriteLine("Oil");
        System.Console.WriteLine("Sugar");
        System.Console.WriteLine("Medicine");

        System.Console.ReadKey();


    }
}