/*
 * A data type is a concept which specifies the type of the data that is
 * stored in a variable.
 * 
 * In C# we have basically two type:
 * ->Primitive types
 * -> Non-primitive types.
 * 
 * Under primitive types we are having sbyte,byte,short,ushort,int,uint,long,
 * ulong,float,double,decimal
 * 
 * Primitive types stores strictly a single value.
 * 
 *    int roll_no;
        roll_no = 55;//primitive type
        string student_name;
        student_name = "Rahul //non primitive type because it contains multiple
        charcaters.

    
    sbyte is a 8 bit signed integer, its memory size is 1 byte.
     sbyte stores very small postive and negative integers.
     Minimum value this data type supports is -128 ,maximum is 127
     Default value is 0.

    byte is a 8bit which stores very small positive integers.It is unsigned integer.

     short is 16 bit signed integer
     ehich stores small positive or negative integers, and it is 2 bytes.

      ushort is a 16 bit unsigned integer which stores very small positive integers
       and it is 2 bytes.
      
      int is a 32 bit signed integer which is 4 bytes, and it stores
      medium positive or negative integers.

      uint is 32 bit unsigned integer which is 4 bytes and it stores medium
      positive integers.

     long is 64 bit signed integer which is 8 bytes and it stores large positive
      or negative integers.

     ulong is 64 bit unsigned integer which is 8 bytes, and it stores large 
     positive integers.

     float is a signed floating point number which is 4 bytes and it stores small
      floating point numbers.

      double is a signed floating point number which is 8 bytes and it stores
      medium floating point numbers.

      decimal is a signed floating point number which is 16 bytes and it stores
      large floating point numbers.

      If we use double data type we need to use D symbol while decalring variable.

      double d=100D;

      In case of decimal we need to mention M symbol.

     
       For float we need to mention 'F', for double we need to mention 'D'
       and for decimal we need to mention 'M'

     

        Non numerical Data types:

        char is used to store single character which is 2 bytes.

        string is used to store one or more characters which is (no of characters*2)

        bool is used to store true or false which is 1 bit.

        

 * Non Primitive types:
 * classes,interfaces,structures,enumerations and string
 * 
 */



class Program3
{
    
    static void Main()
    {
        sbyte a = sbyte.MaxValue;
        sbyte b = sbyte.MinValue;

        byte b1 = byte.MaxValue;

        short e = short.MaxValue;
        ushort f = ushort.MaxValue;
        int g = int.MaxValue;

        uint h = uint.MaxValue;

        long i = long.MaxValue;

        ulong j = ulong.MaxValue;

        float k = float.MaxValue;

        double l = double.MaxValue;

        decimal m = decimal.MaxValue;

        char c = 'W';

        string str1 = "C Sharp";

        bool bl = true;

        bool bq = false;
        System.Console.WriteLine("Data Types");
        System.Console.WriteLine("sbyte");
        System.Console.WriteLine(a);
        System.Console.WriteLine(b);
        System.Console.WriteLine("Maximum supports");
        System.Console.WriteLine("byte");
        System.Console.WriteLine(b1);
        System.Console.WriteLine("short");
        System.Console.WriteLine(e);
        System.Console.WriteLine("ushort");
        System.Console.WriteLine(f);
        System.Console.WriteLine("int");
        System.Console.WriteLine(g);
        System.Console.WriteLine("uint");
        System.Console.WriteLine(h);
        System.Console.WriteLine("long");
        System.Console.WriteLine(i);
        System.Console.WriteLine("ulong");
        System.Console.WriteLine(j);
        System.Console.WriteLine("float");
        System.Console.WriteLine(k);
        System.Console.WriteLine("double");
        System.Console.WriteLine(l);
        System.Console.WriteLine("decimal");
        System.Console.WriteLine(m);
        System.Console.WriteLine("char");
        System.Console.WriteLine(c);
        System.Console.WriteLine("String");
        System.Console.WriteLine(str1);
        System.Console.WriteLine("bool");
        System.Console.WriteLine(bl);
        System.Console.WriteLine(bq);
        System.Console.ReadKey();



    }
}
