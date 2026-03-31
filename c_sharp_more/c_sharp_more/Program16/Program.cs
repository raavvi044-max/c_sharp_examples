class Program
{
    static void Main()
    {
        //5 weekdays and 6 periods per day
        string[,] timetable = new string[5, 6];

        for(int day = 0; day < 5; day++)
        {
            for(int period = 0; period < 6; period++)
            {
                bool validEntry = false;

                while (!validEntry)
                {
                    System.Console.Write($"Please enter the subject for {period+1} period ");
                    switch(day)
                    {
                        case 0:System.Console.Write("Monday: ");
                            break;

                        case 1:System.Console.Write("Tuesday: ");
                            break;

                        case 2:System.Console.Write("Wednesday: ");
                            break;

                        case 3:System.Console.Write("Thursday: ");
                            break;

                        case 4:System.Console.Write("Friday: ");
                            break;
                    }

                    string subject = System.Console.ReadLine();

                    bool alreadyScheduled = false;

                    for(int i = 0; i < period; i++)
                    {
                        if (timetable[day,i]==subject)
                        {
                            System.Console.WriteLine($"Subject ${subject} is already scheduled.Please try again");
                            alreadyScheduled = true;
                            break;
                        }
                    }
                    if (alreadyScheduled)
                    {
                        continue;
                    }


                    //Store subject in a time table
                    timetable[day, period] = subject;
                    validEntry = true;

                }
            }
        }

        //Print time table
        System.Console.WriteLine("*************************************************************");
        System.Console.WriteLine("\nSchool Timetable");
        System.Console.WriteLine("*************************************************************");
        for (int day = 0; day < 5; day++)
        {
            switch (day)
            {
                case 0:
                    System.Console.Write("Monday: ");
                    break;

                case 1:
                    System.Console.Write("Tuesday: ");
                    break;

                case 2:
                    System.Console.Write("Wednesday: ");
                    break;

                case 3:
                    System.Console.Write("Thursday: ");
                    break;

                case 4:
                    System.Console.Write("Friday: ");
                    break;
            }

            for(int period = 0; period < 6; period++)
            {
                System.Console.WriteLine($"{period+1} period {timetable[day,period]}");
            }

            System.Console.WriteLine();
        }
        System.Console.ReadKey();
    }
}
