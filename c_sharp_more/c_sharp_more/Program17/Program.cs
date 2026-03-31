using System.Globalization;

class Program
{
    static void Main()
    {

        /*************************************************************************/
        //int[,] arr = new int[4,3];

        ////set values in the array using nested loops
        //for(int i=0;i<4;i++)
        //{
        //    for(int j=1;j<3;j++)
        //    {
        //        arr[i, j] = i * j;
        //    }
        //}


        //System.Console.WriteLine("Printing 2D Array");
        ////Print the values in the array
        //for(int i=0;i<4; i++)
        //{
        //    for(int j=0;j<3;j++)
        //    {
        //        System.Console.Write(arr[i, j] + " ");
        //    }
        //    System.Console.WriteLine();

        //}

        //arr[1, 1] = 12;
        //arr[0, 2] = 44;
        //arr[2, 1] = 33;

        //System.Console.WriteLine("------------------------------------------");
        //System.Console.WriteLine("Printing Again 2D Array");
        ////Print the values in the array
        //for (int i = 0; i < 4; i++)
        //{
        //    for (int j = 0; j < 3; j++)
        //    {
        //        System.Console.Write(arr[i, j] + " ");
        //    }
        //    System.Console.WriteLine();

        //}
        //System.Console.ReadKey();


        /*************************************************************************/

        //2D array of strings with 3 rows and 2 columns

        string[,] arr = new string[3, 2]
        {
            {"Apple","Orange" },
            {"Grapes","Pineapple" },
            {"Banana","Kiwi"}
        };

        System.Console.WriteLine("***********************************************");
        System.Console.WriteLine("Printing  2D Array Of Strings ");
        for (int i=0;i<3;i++)
        {
            for(int j=0;j<2;j++)
            {
                System.Console.Write(arr[i,j]+" ");
            }
            System.Console.WriteLine();
        }


        arr[0, 1] = "Lemon";
        arr[2, 1] = "Blackberries";

        System.Console.WriteLine("***********************************************");
        System.Console.WriteLine("Printing Again 2D Array Of Strings After Updating");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                System.Console.Write(arr[i, j] + " ");
            }
            System.Console.WriteLine();
        }
        System.Console.ReadKey();

    }
}