class Program
{
    static void Main()
    {
        //creating array of string
        string[] tasks = new string[10];
        int taskCount = 0;

        while(true)
        {
            System.Console.WriteLine("To-Do List");
            for(int i = 0; i < taskCount; i++)
            {
                System.Console.WriteLine($"{(i + 1)}. {tasks[i]} ");
            }
            System.Console.WriteLine($"Enter 'add' to add a task, 'remove' to remove a task, 'exit' to quit");

            string input = System.Console.ReadLine();

            if(input.ToLower()=="add")
            {
                if(taskCount<tasks.Length)
                {
                    System.Console.WriteLine("Enter the task you would like to add: ");
                    tasks[taskCount] = System.Console.ReadLine();
                    taskCount++;
                }
                else
                {
                    System.Console.WriteLine("To-Do List is full");
                }
            }
            else if (input.ToLower() == "remove")
            {
                System.Console.WriteLine("Enter the number of the task you would like to remove: ");
                int taskNumber = int.Parse(System.Console.ReadLine());

                if(taskNumber>0 && taskNumber<=taskCount)
                {
                    for(int i=taskNumber-1;i<taskCount-1;i++)
                    {
                        tasks[i] = tasks[i + 1];
                    }
                    taskCount--;
                }
                else
                {
                    System.Console.WriteLine("Invalid task number");
                }

            }else if (input.ToLower() == "exit")
            {
                break;
            }
            else
            {
                System.Console.WriteLine("Invalid Input");
            }
        }
        System.Console.ReadKey();
    }
}