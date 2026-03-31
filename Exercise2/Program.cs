using System.Text;

class Program
{

    static void Main()
    {
        System.Console.WriteLine("Please enter your age: ");

        int age = int.Parse(System.Console.ReadLine());

        System.Console.OutputEncoding = Encoding.UTF8;

        System.Console.Clear();
        //string happy = "😀";
        //string happy1 = "\u1F60";
        //string sad = "😒";

        if(age>=18)
        {
            
            System.Console.WriteLine("You are eligible to vote");
        }
        else
        {
   
            System.Console.WriteLine("Sorry you are not eligible to vote.");
        }
        System.Console.ReadKey();
    }
}