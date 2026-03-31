class Array2D
{
    static void Main()
    {

        int[,] matrix = new int[3, 4]
        {
            {1,2,3,4 },
            {5,6,7,8 },
            {9,10,11,12},
        };
        //Dimensions of the array displaying
        System.Console.WriteLine($"Dimensions:{matrix.GetLength(0)}x{matrix.GetLength(1)}");

        //Rank of the array displaying
        System.Console.WriteLine($"Rank:{matrix.Rank}");

        //GetValue() method for displaying the value an element at certain position
        int value = (int)matrix.GetValue(1, 2);
        System.Console.WriteLine($"Value at position (1,2):{value}");

        //Set the value of the element at certain position using SetValue() method
        matrix.SetValue(245, 1, 2);
        System.Console.WriteLine($"New value at position (1,2):{matrix[1,2]}");

        int[] numbers = { 22, 33, 44, 55, 66 };

        //Fill the original array with the value of 10
        Array.Fill(numbers, 10);
        System.Console.WriteLine($"Filled array:[{string.Join(",",numbers)}]");

        

        System.Console.ReadKey();
    }
}