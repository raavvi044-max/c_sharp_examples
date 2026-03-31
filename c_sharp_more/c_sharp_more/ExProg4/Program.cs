class Program
{
    static void Main()
    {

        /*
         
        A data type is a concept which specifies the type of the data that is stored in a variable.

        In C# we have basically two types:

        -Primitive types
        - Non-primitve types.

        Primitive types stores a strictly single value.

        int roll_no;//primitve type

        string student_name;//non primitve type because it contains multiple characters.

        


        */

        sbyte sbyte_minvalue = sbyte.MinValue;
        sbyte sbyte_maxvalue = sbyte.MaxValue;

        //sbyte is a 8 bit signed integer, its memory size is 1 byte, it stores very small positive and 
        //negative integers.Default value is 0.

        byte byte_minvalue = byte.MinValue;
        byte byte_maxvalue = byte.MaxValue;
        //byte is a 8 bit which stores very small positive integers.It is unsigned integers.

        ushort ushort_minvalue = ushort.MinValue;
        ushort ushort_maxvalue = ushort.MaxValue;
        //ushort is a 16 bit unsigned integer which stores very small positive integers and it is 2 bytes.

        int int_minvalue = int.MinValue;
        int int_maxvalue = int.MaxValue;
        //int is a 32 bit signed integer which is 4 bytes and it stoes medium positive or negative integers.

        uint uint_minvalue=uint.MinValue;
        uint uint_maxvalue = uint.MaxValue;
        //uint is a 32 bit unsigned integer which is 4bytes and it stores medium positive integers.

        long long_minvalue=long.MinValue;
        long long_maxvalue = long.MaxValue; 
        //long is 64 bit signed integer which is 8 bytes and it stores large positive or negative inetegers.

        ulong ulong_minvalue=ulong.MinValue;
        ulong ulong_maxvalue = ulong.MaxValue;
        //ulong is 64 but unsigned integer which is 8 bytes and it stores large positive integers.


        float float_minvalue = float.MinValue;
        float float_maxvalue = float.MaxValue;
        //float is a signed floating point number which is 4 bytes and it stores small floating point numbers.
        //For float we need to mention F

        double double_minvalue = double.MinValue;
        double double_maxvalue = double.MaxValue;
        //double is a signed floating point number which is 8 bytes and it stores medium floating point numbers.
        //if we use double data type we need to use D symbol while declaring variables.


        decimal decimal_minvalue = decimal.MinValue;    
        decimal decimal_maxvalue = decimal.MaxValue;
        //decimal is a signed floating point number which is 16 bytes and it stores large floating point numbers.
        //For decimal we need to mention M


        //char
        char c = 'C';
        //char is used to store single character which is 2 bytes.If we use char we should give single quote.

        string str = "C Sharp";
        //string is used to store one or more characters which is (no of characters * 2)
        //string literal should be written inside double quotes.
        //string may contains alphabets, numbers, spaces and also special symbols
        //Alpha-numerical valuea are also trated as strings.For ex: car number, ifsc code, bank account no etc.

        string str2 = "Praveen 456#$@*";

        bool b1 = true;
        bool b2 = false;
        //bool is used to store true or false which is 1 bit.

        System.Console.WriteLine("Data Types");

        System.Console.WriteLine("sbyte Min Value: " + sbyte_minvalue);
        System.Console.WriteLine("sbyte Max Value" + sbyte_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

       
        System.Console.WriteLine("byte Min Value: " + byte_minvalue);
        System.Console.WriteLine("byte Max Value" + byte_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("ushort Min Value: " + ushort_minvalue);
        System.Console.WriteLine("ushort Max Value" + ushort_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("int Min Value: " + int_minvalue);
        System.Console.WriteLine("int Max Value" + int_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("uint Min Value: " + uint_minvalue);
        System.Console.WriteLine("uint Max Value" + uint_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("long Min Value: " + long_minvalue);
        System.Console.WriteLine("long Max Value" + long_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("ulong Min Value: " + ulong_minvalue);
        System.Console.WriteLine("ulong Max Value" + ulong_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("float Min Value: " + float_minvalue);
        System.Console.WriteLine("float Max Value" + float_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("double Min Value: " + double_minvalue);
        System.Console.WriteLine("double Max Value" + double_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("decimal Min Value: " + decimal_minvalue);
        System.Console.WriteLine("decimal Max Value" + decimal_maxvalue);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("char: " + c);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("string: " + str);
        System.Console.WriteLine("string str2: " + str2);
        System.Console.WriteLine("--------------------------------------------");

        System.Console.WriteLine("bool b1: " + b1);
        System.Console.WriteLine("bool b2: " + b2);

        System.Console.WriteLine("--------------------------------------------");



        System.Console.ReadKey();
    }
}