class OOP_Example2
{
    static void Main()
    {
        Student student1 = new Student();
        Student student2= new Student();
        Student student3 = new Student();
        Student student4 = new Student();


        System.Random rnd=new System.Random();
        //initialize fields
        student1.studentID = rnd.Next(1,10);
        student2.studentID = rnd.Next(10, 20);
        student3.studentID=rnd.Next(20, 30);
        student4.studentID = rnd.Next(30, 40);

        student1.studentName = "Rakesh Kumar";
        student2.studentName = "Seema Khan";
        student3.studentName = "Reema Gupta";
        student4.studentName = "Sam Kumar";

        student1.studentAge = rnd.Next(8, 12);
        student2.studentAge = rnd.Next(8, 12);
        student3.studentAge=rnd.Next(8, 12);
        student4.studentAge=rnd.Next(8, 12);

        student1.studentRollno = rnd.Next(1, 20);
        student2.studentRollno = rnd.Next(21, 40);
        student3.studentRollno = rnd.Next(41, 60);
        student4.studentRollno = rnd.Next(61, 80);

        student1.studentBloodGroup = "A";
        student2.studentBloodGroup = "A+";
        student3.studentBloodGroup = "B";
        student4.studentBloodGroup = "O";


        student1.electiveSub1 = "Statistics";
        student2.electiveSub2 = "Mathematics";
        student3.electiveSub3 = "Economics";
        student4.electiveSub4 = "Physics";


        student1.isVaccinated = true;


        System.Console.WriteLine("*************Student Details******************");

        System.Console.WriteLine("First Student Details: ");
        System.Console.WriteLine($"ID: {student1.studentID}");
        System.Console.WriteLine($"Name: {student1.studentName}");
        System.Console.WriteLine($"Age: {student1.studentAge}");
        System.Console.WriteLine($"Roll No: {student1.studentRollno}");
        System.Console.WriteLine($"Blood Group: {student1.studentBloodGroup}");
        System.Console.WriteLine($"Elecive Subject: {student1.electiveSub1}");
        System.Console.WriteLine($"Vaccinated: {(student1.isVaccinated ?"Vaccinated":"Not Vaccinated")}");

        System.Console.WriteLine("**************************************************");

        System.Console.WriteLine("Second Student Details: ");
        System.Console.WriteLine($"ID: {student2.studentID}");
        System.Console.WriteLine($"Name: {student2.studentName}");
        System.Console.WriteLine($"Age: {student2.studentAge}");
        System.Console.WriteLine($"Roll No: {student2.studentRollno}");
        System.Console.WriteLine($"Blood Group: {student2.studentBloodGroup}");
        System.Console.WriteLine($"Elecive Subject: {student2.electiveSub2}");

        System.Console.WriteLine("**************************************************");

        System.Console.WriteLine("Third Student Details: ");
        System.Console.WriteLine($"ID: {student3.studentID}");
        System.Console.WriteLine($"Name: {student3.studentName}");
        System.Console.WriteLine($"Age: {student3.studentAge}");
        System.Console.WriteLine($"Roll No: {student3.studentRollno}");
        System.Console.WriteLine($"Blood Group: {student3.studentBloodGroup}");
        System.Console.WriteLine($"Elecive Subject: {student3.electiveSub3}");

        System.Console.WriteLine("**************************************************");

        System.Console.WriteLine("Fourth Student Details: ");
        System.Console.WriteLine($"ID: {student4.studentID}");
        System.Console.WriteLine($"Name: {student4.studentName}");
        System.Console.WriteLine($"Age: {student4.studentAge}");
        System.Console.WriteLine($"Roll No: {student4.studentRollno}");
        System.Console.WriteLine($"Blood Group: {student4.studentBloodGroup}");
        System.Console.WriteLine($"Elecive Subject: {student4.electiveSub4}");

        System.Console.ReadKey();


    }
}