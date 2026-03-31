class Program
{
    static void Main()
    {
        while (true)
        {
            System.Console.WriteLine("Please enter the number to count from");

            int from = int.Parse(System.Console.ReadLine());

            System.Console.WriteLine("Please  enter the number to count to");

            int to = int.Parse(System.Console.ReadLine());


            System.Console.WriteLine("Counting...");

            System.Console.WriteLine(from);

            while(from!=to)
            {
                if (from < to)
                {
                    from++;
                }
                else
                {
                    from--;
                }

                System.Console.WriteLine(from);
            }

            System.Console.WriteLine("Do you want to try again? Type Yes or No ");

            string answer = System.Console.ReadLine();

            if (answer.ToLower() == "yes")
            {
                System.Console.WriteLine("Ok the continue...");
                System.Console.Clear();
            }
            else
            {
                break;
            }
        }
        System.Console.ReadKey();
    }
}