class Program
{
    static void Main()
    {
        int health = 20;

        System.Console.WriteLine($"We have {health} left");
        System.Console.WriteLine("******Warning System*********");

        if (health == 100)
        {
            System.Console.WriteLine("You have full health");
        }else if(health>=75 && health <= 99)
        {
            System.Console.WriteLine("You have almost at full health");
        }else if(health>=50 && health <= 74)
        {
            System.Console.WriteLine("You are at medium health");
        }else if(health>=25 && health <= 49)
        {
            System.Console.WriteLine("You health is low");

        }else if(health>=1 && health <= 24)
        {
            System.Console.WriteLine("Your health is critical");
        }else if (health <= 0)
        {
            System.Console.WriteLine("You are dead");
        }

        System.Console.ReadKey();
    }
}