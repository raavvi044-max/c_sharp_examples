using System;

class Program
{
    static void Main()
    {
        System.Console.WriteLine("Welcome to Guess My Number App");

        System.Console.WriteLine("Hello What is your name? ");
        string name = System.Console.ReadLine();

        System.Console.WriteLine($"Hi {name} I am thinking of a number between 1 and 20  ");

        Random rnd = new Random();

        int number = rnd.Next(1, 21);

        System.Console.WriteLine($"Hi {name}\nHow much time required by you to " +
            $"guess the number\nMake sure the number should be positive number  ");

        int guess_num = int.Parse(System.Console.ReadLine());

        int guess=0;

        for(int i=1;i<=guess_num;i++)
        {
            System.Console.WriteLine($"{name} can you guess the number between 1 and 20");

             guess = int.Parse(System.Console.ReadLine());

            if (guess<number)
            {

                System.Console.WriteLine("Your guess is too low.");

            }else if (guess > number)
            {

                System.Console.WriteLine("Your guess is too high");

            }
            else
            {
                break;
            }
        }

        if (guess == number)
        {
            System.Console.WriteLine($"Good job {name} You guessed number correctly {guess}");

        }
        else
        {
            System.Console.WriteLine($"Game Over. The number was {number}");
        }

        



        System.Console.ReadKey();
    }
}
