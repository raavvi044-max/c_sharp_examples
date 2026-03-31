class Program
{
    static void Main()
    {
        /* Star pattern*/
        /*
         
        *
        **
        ***
        ****
        *****


        */

        ////Outer for loop which task for each row
        //for(int i=1;i<=5;i++)
        //{
        //    //inner for loop task to print the star
        //    for(int j = 1; j <= i; j++)
        //    {
        //        System.Console.Write("*");
        //    }
        //    System.Console.WriteLine();


        //}

        /* Star pattern*/
        /*
  
        *****
        ****
        ***
        **
        *

        */

        //for(int i=1;i<=5;i++)
        //{
        //    for(int j=5;j>=i;j--)
        //    {
        //        System.Console.Write("*");
        //    }

        //    System.Console.WriteLine();
        //}

        /* Star pattern*/
        /*
  
              *
             * *
            * * *
           * * * *
          * * * * *

        */

        //Outer for loop
        //for(int i=1;i<=5;i++)
        //{
        //    //1st inner for loop
        //    for(int j=1;j<=5-i;j++)
        //    {
        //        System.Console.Write(" ");
        //    }
        //    //2nd inner for loop
        //    for(int a = 1; a <= i; a++)
        //    {
        //        System.Console.Write("* ");
        //    }
        //    System.Console.WriteLine();

        //}

        /* Star pattern*/
        /*
               
                   *
                 * * *
               * * * * *
             * * * * * * *
           * * * * * * * * *
             * * * * * * *
               * * * * *
                 * * *
                   *

        */

        int n = 5;
        for(int i=1;i<=n;i++)
        {
            //1st inner for loop
            for(int j=1;j<=n-i;j++)
            {
                System.Console.Write(" ");
            }
            //2nd inner for loop
            for(int k = 1; k <= 2 * i - 1; k++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();
        }
        for(int i = n - 1; i >= 1; i--)
        {
            for(int j = 1; j <= n - i; j++)
            {
                System.Console.Write(" ");
            }
            for (int k = 1; k <= 2 * i - 1; k++)
            {
                System.Console.Write("*");
            }
            System.Console.WriteLine();

        }


        System.Console.ReadKey();
    }
}