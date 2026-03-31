
/* Syntax of c sharp program
  class ClassName
  {
        static void Main()
        {



         }

  }

->  We should have Main() method, where M is in uppercase,every c sharp program
should have a class with Main() method.

-> Main() method should be static method, here static means static method can be
executed without creating any object for the class.

->Main() method should return void, here void is a keyword thats pecifies that the 
method does not return any value to the caller.
  
 */

using System.Security.Cryptography.X509Certificates;

class AnyName
{

    static void Main()
    {
        /*
         * Here Console is a class in System namespace,which provided a set of
         * methods and propertirs to perform Input/Output operations in Console
         * Applications.
         * It is a static class, so all the members of COnsole class are
         * accessible without creating any object for the Console class.
         * 
         * Some of the important methods of System.Console class.
         * 
         * a) System.Console.Write()
         *    This statement is used to display the given value on the command 
         *    prompt window.After printing the value, the cursor will be kept 
         *    in the same line.
         *    Syntax: System.Console.Write(value)
         * 
         */

        //System.Console.Write(500);
        //System.Console.Write("Learning C#");
        /*
         * b) System.Console.WriteLine()
         * -Here this statement is also used to display the value on the command
         * prompt window,after printing the value, the cursor will be automatically
         * moved to the next line.
         * Syntax: System.Console.WriteLine(value)
         */
        //System.Console.WriteLine(100);
        //System.Console.Write("This is WriteLine() method");

        /*c) System.Console.ReadKey()
         * 
         * The statement is used to wait until the user presses any key on the 
         * keyboard.
         * 
         * 
         */
        //System.Console.ReadKey();

        /*
         * d)System.Console.ReadLine()
         * This statement is used to accept a string value from the keyboard
         */
        /*
         * e) System.Console.Clear()
         * This statement is used to clear the screen.
         * 
         */

        System.Console.WriteLine("Hello Thanush");
        System.Console.WriteLine("Welcome to C# language");
        System.Console.Write("Learn");
        System.Console.Write("C#");
        System.Console.Write("Step By Step");
        System.Console.ReadKey();
        System.Console.Clear();
        System.Console.WriteLine("All the Best");
        System.Console.ReadKey();


    }

}


