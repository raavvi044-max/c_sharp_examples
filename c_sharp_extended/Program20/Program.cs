class Program
{

    static void Main()
    {
        //Array class
        /*
         * 
         *  In C#, Array class is a built in class that provides static methods and properties for working with 
         *  arrays.
         *  
         *  The Array class is a part of the System namespace and provides a range of useful methods for
         *  manipulating arrays.
         *  
         *  Some of the most commonly used methods and properties of the Array class:
         *  
         *  Length - This property returns the number of elements in the array.
         *  
         *  Rank - This property returns the number of dimesions in the array.
         *  
         *  GetLength()  - This method returns the number of elements in a specified dimesion of the array.
         *  
         *  GetValue() - This method returns the value of the element at a specified position in the array.
         *  
         *  SetValue() - This method sets the value of the element at a specified position in the array.
         *  
         *  Copy() - This method copies a range of elements from one array to another.
         *  
         *  Sort() - This method sorts the elements of an array in ascending order.
         *  
         *  Reverse() - This method reverses the order of the elements in the array.
         *  
         *  IndexOf() - This method returns the index of the first occurence of a specified element in the array.
         *  
         *  Clear() - This method sets all elements in the array to their default value.
         *  
         *  
         *  Array class also provides other useful methods and properties for working with arrays, such as
         *  BinarySearch(), Concat(), Exists(), ForEach() and more.By using the methods and properties of the Array
         *  class  we can write more effective and efficient code for working with arrays.
         * 
         */

        int[] numbers = { 1, 2, 3, 4, 5 };

        int length = numbers.Length;
        System.Console.WriteLine($"Length:{length}");

        int rank = numbers.Rank;
        System.Console.WriteLine($"Rank: {rank}");

        int value = (int)numbers.GetValue(2);
        System.Console.WriteLine($"Value at index 2:{value}");

        numbers.SetValue(44, 2);
        System.Console.WriteLine($"New value at index 2:{numbers[2]}");


        //Copy the first three elements of the array to a new array
        //string.Join(",",numbers) is used to create a comma separated string of the elements in the array, which
        // is then wrapped in square brackets.
        int[] copy = new int[3];
        Array.Copy(numbers, copy, 3);
        System.Console.WriteLine($"Copy: {copy[0]} {copy[1]} {copy[2]}");
        System.Console.WriteLine($"Copy: [{string.Join(",",numbers)}]");

        //Sort the elements of the array
       
        Array.Sort(numbers);
        System.Console.WriteLine($"Sorted:[{string.Join(",",numbers)}]");

        //Reverse the order of the elements in the array

        Array.Reverse(numbers);
        System.Console.WriteLine($"Reversed: [{string.Join(",", numbers)}]");

        //Get the index of the first occurence of the value 4
        int index = Array.IndexOf(numbers, 4);
        System.Console.WriteLine($"Index of 4: {index}");

        //Set all elements in the array to their default value
        Array.Clear(numbers, 0, numbers.Length);
        System.Console.WriteLine($"Cleared:[{string.Join(",", numbers)}]");


        System.Console.ReadKey();
    }

}