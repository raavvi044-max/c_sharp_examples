class StudentRegistration
{

    static void Main()
    {


        //Maximum number of students to register

        int MaxStudents = 5;

        string[] studentNames = new string[MaxStudents];

        int[] studentIDs=new int[MaxStudents];

        for(int i = 0;i < MaxStudents; i++)
        {

            //Ask the user for the student's name
            System.Console.WriteLine("Please enter the name of the student #{0}: ", i + 1);
            studentNames[i] = System.Console.ReadLine();

            //Ask the user for the student's ID
            System.Console.WriteLine("Please enter the ID of student #{0}: ", i + 1);
            studentIDs[i] = int.Parse(System.Console.ReadLine());


            //using an if statement to check if the student's ID is already registered
            if (Array.IndexOf(studentIDs, studentIDs[i]) < i)
            {

            System.Console.WriteLine("Student with ID {0} is already registered. Please try again.", 
                studentIDs[i]);
                i--;
            }
            System.Console.WriteLine();

        }

        //Display all registered students

        System.Console.WriteLine("The following students are registered: ");

        for(int i = 0; i < MaxStudents; i++)
        {
            System.Console.WriteLine("{0}:{1}", studentIDs[i], studentNames[i]);
        }
        System.Console.ReadLine();


            System.Console.ReadKey();
    }
    

}