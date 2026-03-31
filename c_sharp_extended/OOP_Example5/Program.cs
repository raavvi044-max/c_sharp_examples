class Student_OOP
{
    static void Main()
    {
        Student[] students = new Student[4];

        for(int i = 0; i < students.Length; i++)
        {
            System.Console.WriteLine($"Please enter details for student #: {(i+1)}");
            System.Console.Write("Name: ");
            string name=System.Console.ReadLine();

            System.Console.Write("Student ID: ");
            int id=int.Parse(System.Console.ReadLine());

            System.Console.Write("Roll No: ");
            int roll_no=int.Parse(System.Console.ReadLine());

            System.Console.Write("Student Age: ");
            int age=int.Parse(System.Console.ReadLine());
        }
    }
}
