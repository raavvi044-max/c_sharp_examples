

using System.Configuration;

class Program
{
    static void Main()
    {




        //2 dimensional array
        /*

        In C#, a 2 dimensional array is an array of arrays where each element of the array is itself
        an array. We can visualize as a grid or matrix with rows and columns.

        int[,] var=new int[3,4];

        In this line , we declare and initialize a 2 dimensional array of type int named grid, which has
        3 rows and 4 columns, which means it can hold a total of 12 elements(3x4).

        So to access an element of an array we need to provide two indices,

        - one for the row 
        - one for the column

        To assign the value 5 to the element in the second row and third column, we can write

        grid[1,2]=5;


        Note that indices are zero based, which means the first row and first column have an index of 0.

        So we can also initialize a 2 dimensional array with initial values:

        int[,] grid={ {1,2,3,4}, {5,6,7,8}, {9,10,11,12} };

        In this example, we declare and initialize a 2 dimensional array of type int named grid.
        It has 3 rows and 4 columns and the initial values are specified using nested braces.
        The first set of braces represent the first row, the second set represents the second row,
        and so on.

        Two dimensional arrays are useful for storing data that has a natural two dimensional structure such
        as chess board, a maze, a map, a spreadsheet etc.

        */

        //First Example
        //Multiplication table using 2 dimensional array

        //    int[,] table= new int[10, 10];

        //    for(int i=0;i<10;i++)
        //    {
        //        for(int j = 0; j < 10; j++)
        //        {
        //            table[i, j] = (i + 1) * (j + 1);
        //        }
        //    }


        //    for(int i = 0; i < 10; i++)
        //    {
        //        for(int j = 0; j < 10; j++)
        //        {
        //            System.Console.Write("{0,4}", table[i, j]);
        //        }
        //        System.Console.WriteLine();
        //    }

        //    System.Console.ReadLine();

        //}
        /*


        In this program we declare 2 dimesional array with 10 rows and 10 columns , then we have used nested for 
        loops to fill the array with multiplication values where the value in the ith row and the jth column is
        equal to (i+1)*(j+1).

        We use nested for loops again to print the table using Console.Write() method with a width of 4 characters
        and we started a new line after each using Console.WriteLine().



        */

        //Second Example

        //    int[,] arr = new int[3, 4]
        //    {
        //        {1,2,3,4 },
        //        {5,6,7,8 },
        //        {9,10,11,12 }

        //    };


        //    for (int i = 0; i <3; i++)
        //    {
        //        for (int j = 0; j <4; j++)
        //        {
        //            System.Console.Write(arr[i, j]);
        //        }
        //        System.Console.WriteLine();
        //    }

        //    System.Console.ReadLine();
        //}

        //Third Example

        string[,] grid = new string[3, 3];

        grid[0, 0] = "Apple";
        grid[0, 1] = "Orange";
        grid[0, 2] = "Banana";
        grid[1, 0] = "Pineapple";
        grid[1, 1] = "Blueberries";
        grid[1, 2] = "Lemon";
        grid[2, 0] = "Mango";
        grid[2, 1] = "Potato";
        grid[2, 2] = "Cabbage";

        for(int row = 0; row < 3; row++)
        {
            for(int col = 0; col < 3; col++)
            {
                System.Console.Write(grid[row, col] + " ");
            }
            System.Console.WriteLine();
        }
        System.Console.ReadLine();

    }
}

