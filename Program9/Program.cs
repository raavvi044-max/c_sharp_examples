class Program
{
    static void Main()
    {
        //break statement
        //break statement terminates or stops the loop.
        System.Console.WriteLine("PLease enter above number 1 till number 10 " +
            "to stop the execution");
        int stopNumber = int.Parse(System.Console.ReadLine());
        for(int i=1;i<=10;i++)
        {
            System.Console.WriteLine(i);
            if (i == stopNumber)
                break;
        }
        System.Console.ReadKey();
    }
}