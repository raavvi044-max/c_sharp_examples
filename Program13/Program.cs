//enum Days
//{
//    Monday,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday,
//    Saturday,
//    Sunday,
//}


//enum Seasons
//{
//    Spring,
//    Summer,
//    Winter
//}
using System;

enum Coin{
    Heads,
    Tails

}
class Program
{
    static void Main()
    {

        /* Enum and Array */
        /*
         
        An array and an enum are both data structures in C#, there are some differences which is as shown below:

        - Enumerations(enums) are a set of named constants, while arrays are a set of variables of the same type.
        
        - An enum has a fixed set of values, while an array can have any number of elements.

        - Enums are basically used to represent a fixed set of values like a set of days of the week, or 
        a set of months or set of seasons etc.

        - Arrays on the other hand are used to store a collection of data of the same type, it can be list
        of integers or list of strings etc.

        - Enums are value type, while arrays are reference type.THis means that when we assign an enum variable
        to another variable a new copy of the value is created.In case of array when we assign an array variable
        to another variable both the variables refer to the same underlying array.

        - Enums are more meory efficient compared to arrays because enums use integers as underlying type and
        its more memory efficient than using array of string.

        We should use enum when we have a fixed set of related values that a variable can take and  we
        can use an array when we have a collection of data of the same type that can change dynamically.



        */



        /*
         
        In C# enum (short for enumeration) is a data type that consists of a set of named constants.
        It is used to represent a set of predefined values, such as the days of the week,or name of the month 
        or some other names like named of cards etc.
        */



        // Days today = Days.Saturday;

        //System.Console.WriteLine(today);

        //switch(today)
        //{
        //    case Days.Monday:
        //        System.Console.WriteLine("Today is Monday");
        //        break;

        //    case Days.Tuesday:
        //        System.Console.WriteLine("Today is Tuesday");
        //        break;
        //    case Days.Wednesday:
        //        System.Console.WriteLine("Today is Wednesday");
        //        break;
        //    case Days.Thursday:
        //        System.Console.WriteLine("Today is Thursday");
        //        break;
        //    case Days.Friday:
        //        System.Console.WriteLine("Today is Friday");
        //        break;
        //    case Days.Saturday:
        //        System.Console.WriteLine("Today is Saturday");
        //        break;
        //    case Days.Sunday:
        //        System.Console.WriteLine("Today is Sunday");
        //        break;
        //    default:
        //        System.Console.WriteLine("Days not matching");
        //        break;

        //}


        //for(Days day = Days.Monday; day <= Days.Sunday; day++)
        //{
        //    System.Console.WriteLine(day);
        //}
        /*
        The for loop starts with the initializer Days day=Days.Monday (=0), the condition day<=Days.Sunday
        (0<=6) and the iteration day++ that means the variable day will be incremented in 1, this loop
        will run 7 times.

        */

        //2nd example
        //Seasons currentSeason = Seasons.Winter;

        //System.Console.WriteLine($"Current Season is {currentSeason} ");

        //switch(currentSeason)
        //{

        //    case Seasons.Summer:
        //        System.Console.WriteLine("It's Summer");
        //        break;
        //    case Seasons.Spring:
        //        System.Console.WriteLine("It's Spring");
        //        break;
        //    case Seasons.Winter:
        //        System.Console.WriteLine("It's Winter");
        //        break;
        //    default:
        //        System.Console.WriteLine("Not matching specified seasons");
        //        break;

        //}
        //Example 
        Random random = new Random();

        for(int i = 0; i <= 5; i++)
        {
            /*
      
            (Enum.GetNames(typeof(Coin)).Length is a method call that is used to get the number of elements 
            in an enumeration.It gets the name of the members of the 'coin' enumeration, and then it returns
            the length of the array.

            - Enum.GetNames(typeof(Coin), this method of the Enum class gets the name of the members of the
            coin enumeration and returns them as an array of strings.

            - Length property of an array returns the number of elements in the array, so in this
            case it returns the number of elements in the array of strings returned by the 
            Enum.GetNames(typeof(Coin),

            so the final result of this method call is the number of elements in the Coin enumeration
            which is Heads and Tails

            int x="String"
            */
            Coin toss = (Coin)random.Next(Enum.GetNames(typeof(Coin)).Length);

            System.Console.WriteLine($"Toss {(i+1)}: {toss}");
        }




        System.Console.ReadKey();


       
     }
    
}