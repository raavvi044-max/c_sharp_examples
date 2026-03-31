class Program
{
    static void Main()
    {

        int[,] myArray= new int[3, 4];

        Random rand = new Random();

        for(int i=0; i<3;i++)
        {
            for(int j=0;j<4;j++)
            {
                myArray[i, j] = rand.Next(1, 101);
            }
        }

        System.Console.WriteLine("Printing Random Numbers in 2D Array");
        for(int i=0;i<3;i++)
        {
            for(int j=0;j<4;j++)
            {
                System.Console.Write(myArray[i, j] + " ");
            }
            System.Console.WriteLine();
        }


        //Find the maximum value in the array

        int min = int.MinValue;
        int max = 0;
        for(int i=0;i<3;i++)
        {
            for(int j=0;j<4;j++)
            {
                if (myArray[i,j]>min)
                {
                    max = myArray[i, j];
                }
            }
        }
        System.Console.WriteLine("The maximum value in the array is: " + max);

        System.Console.WriteLine("The average value of each row: ");
        
        for(int i=0;i<3;i++)
        {
            int sum = 0;

            for(int j=0;j<4;j++)
            {
                sum += myArray[i,j];
            }
            double average = (double)sum / 4.0;
            System.Console.WriteLine("Row" + (i + 1) + ": " + average);
        }

        System.Console.WriteLine("Press any key to exit....");

        System.Console.ReadKey();


    }
}
