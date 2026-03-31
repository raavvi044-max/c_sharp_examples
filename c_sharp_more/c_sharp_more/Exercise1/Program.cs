

class Program
{

    static void Main()
    {
        float first = 0;
        float second = 0;
        System.Console.WriteLine("Please enter the first number: ");

        first = float.Parse(System.Console.ReadLine());

        System.Console.Clear();

        System.Console.WriteLine("Please enter the second number: ");

        second= float.Parse(System.Console.ReadLine());

        System.Console.Clear();

        float add = first + second;
        float sub = first - second;

        System.Console.WriteLine("Result of Arithmetic Operations: ");

        System.Console.WriteLine("The result of first+second is: {0}", add);
        System.Console.WriteLine("The result of first-second is: {0}", sub);
        System.Console.WriteLine("The result of first*second is {0}", first * second);
        System.Console.WriteLine("The result of first/second is {0}", first / second);

        System.Console.ReadKey();
        
    }
}