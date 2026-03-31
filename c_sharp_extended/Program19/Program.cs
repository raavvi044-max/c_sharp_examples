class Program
{
    static void Main()
    {
        string[,] students = new string[5, 4];

        for(int student=0;student<5;student++)
        {
            System.Console.WriteLine($"Please enter details for student ${student + 1}: ");
            System.Console.Write("Name: ");
            string name = System.Console.ReadLine();

            System.Console.Write("Age: ");
            int age = int.Parse(System.Console.ReadLine());

            System.Console.Write("Hobby: ");
            string hobby = System.Console.ReadLine();

            System.Console.Write("Ambition: ");
            string ambition = System.Console.ReadLine();


            //Store student details in array
            students[student, 0] = name;
            students[student, 1] = age.ToString();
            students[student, 2] = hobby;
            students[student, 3] = ambition;

        }

        System.Console.WriteLine("\nStudent Details: ");

        for(int student=0;student<5;student++)
        {
           
            for(int detail=0;detail<4;detail++)
            {
                System.Console.Write("| " + students[student, detail] + " ");
            }
            System.Console.Write(" | ");
            System.Console.WriteLine();
        }
        System.Console.ReadKey();

    }
}