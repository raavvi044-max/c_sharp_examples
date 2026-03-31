class Program
{
    static void Main()
    {
        /*
         foreach loop in C# is used to iterate over a sequence such as array or a list.
        It allows you to perform a set of statements on each elemet of the sequence.
        Syntax:

        foreach(data_type var_name in array)
        {


        }

        In this example foreach loop will iterate over the numbers array and the variable number will take
        on the value of each element in the array.
        So the first time through the loop number will be 1, the second time will be 2 , then it will continue
        till last.The loop will continue until it has gone through all the elements in the numbers array.

        */

        //Example 1
        //int[] numbers = { 1, 2, 3, 4, 5 };

        //foreach(int number in numbers)
        //{
        //    System.Console.WriteLine(number);
        //}

        //Example 2

        int[] numbers = { 21, 34, 66, 88, 91 };

        foreach(int n in numbers)
        {
            if(n%2==0)
            {

                System.Console.WriteLine("Even Number"+n);
            }
            else
            {
                System.Console.WriteLine("Odd Number" + n);
            }
        }
        
    }
}