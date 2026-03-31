
//class Class1
//{
//    private int a;//private member
//    protected int b;//protected member
//    internal int c;//internal member
//    protected internal int d;//protected internal member
//    public int e;//public member

//    public void Method1()
//    {

//        a = 10;//private member is accessible in the same class
//        b = 20;//protected member is accessible in the same class
//        c = 30;//internal member is accessible in the same class
//        d = 40;//protected internal member is accessible in the same class
//        e = 50;//public member is accessible in the same class

//    }


//}

////child class in the same project
//class Class2 : Class1
//{

//    public void Method2()
//    {
//        b = 20;//protected member is accessible in the child class at the same project
//        c = 30;//internal member is accessible in the child class at same project
//        d = 40;//protected internal member is accessible in the child class at same project
//        e = 50;//public memeber is accessible in the child class at same project
//        //a=12 - not accessible because it is private
//    }

//}

////other class in the same project
//class Class3
//{
//    public void Method3()
//    {
//        Class1 c1=new Class1();

//        c1.c = 12;//internal member is accessible in the other class at same project
//        c1.d = 11;//protected internal member is accessible in the other class at same project
//        c1.e = 10;//public member is accessible in the other class at same project


//    }
//}
//copied the above codes into class librarynames as Field5.

//other class in same project

class Program
{
    static void Main()
    {

        Class1 c1,c2, c3, c4;

        c1=new Class1();
        c2 = new Class1();
        c3 = new Class1();  
        c4 = new Class1();

        c1.e = 22;
        c1.Method1();
        
        //Class1 class1 = new Class1();
        //class1.c = 12;//internal member is accessible in the other class at same project
        //class1.d = 11;//protected internal member is accessible in the other class at same project
        //class1.e = 10;//public member is accessible in the other class at same project

        //Class2 class2 = new Class2();

        //System.Console.WriteLine($"c = {class1.c}, d = {class1.d}, e = {class1.e}");

        System.Console.ReadKey();


    }
   
}

public class ChildClass : Class1
{
    public void Method1()
    {
       

    }
}
