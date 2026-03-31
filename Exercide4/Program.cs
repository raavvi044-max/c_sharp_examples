using System;

class Program
{
    static void Main()
    {

        bool greenkey = true;
        bool redkey = false;
        bool bluekey = false;

        if (redkey)
        {
            System.Console.WriteLine("You can enter the red door.");
        }
        if (bluekey)
        {
            System.Console.WriteLine("You can enter blue door.");
        }
        if(greenkey)
        {
            System.Console.WriteLine("You can enter the green door.");
        }

        if(bluekey && greenkey && redkey)
        {
            System.Console.WriteLine("You can enter the rainbow door.");
        }

        if(bluekey || redkey || greenkey)
        {
            System.Console.WriteLine("You can enter the universal door.");
        }

        //Creates random object for generating random numbers
        Random rnd = new Random();

        int first = rnd.Next(1, 11);
        int second = rnd.Next(1, 11);

        //Checks if the numbers are even or odd
        if((first==2 || first==4 || first==6 || first==8 || first==10)
            &&(second==2 || second==4 || second==6 || second==8 || second==10))
        {
            System.Console.WriteLine("Both numbers are even");

        }else if ((first == 1 || first == 3 || first ==5 || first == 7 ||
            first == 9) && (second ==1 || second == 3 || second == 5 ||
            second == 7 || second == 9))
        {
            System.Console.WriteLine("Both numbers are odd");
        }
        else
        {
            if(first==2 || first==4 || first==6 || first==8 || first==10)
            {
                System.Console.WriteLine("The first number is even");
            }
            else
            {
                System.Console.WriteLine("The first number is odd");
            }
            if (second == 2 || second == 4 || second == 6 || second == 8 ||
                second == 10)
            {
                System.Console.WriteLine("The second number is even");
            }
            else
            {
                System.Console.WriteLine("The second number is odd");
            }
        }

        System.Console.ReadKey();

    }
}