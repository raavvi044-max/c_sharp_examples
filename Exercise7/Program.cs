class Program
{
    static void Main()
    {
        string[] players = new string[4];

        players[0] = "Rahul";
        players[1] = "Kiran";
        players[2] = "Suraj";
        players[3] = "Abhishek";


        //string[] players2 = new string[] {"Harry","Sam","Jennifer","Nikhil"};
        System.Console.WriteLine("************Using for loop******************");
        for (int i = 0; i < players.Length; i++)
        {
            System.Console.WriteLine(players[i]);
        }

        System.Console.WriteLine("************Using for each loop********************");
        foreach (string playerName in players)
        {
            System.Console.WriteLine(playerName);
        }

        System.Console.WriteLine("***************************************");

        System.Console.WriteLine("Please enter the size of the array: ");

        //defines the array at this point it is null;
        string[] names;

        int size = int.Parse(System.Console.ReadLine());

        //instantiates the array by using the value that the user entered
        names = new string[size];


        for(int i = 0; i < names.Length; i++)
        {
            //Asks the user to enter a name

            System.Console.WriteLine("Please enter the names for index: " + i);

            names[i] = System.Console.ReadLine();
        }

        System.Console.WriteLine("Displaring all the player names");

        foreach(string playerNames in names)
        {
            System.Console.WriteLine(playerNames);
        }




        System.Console.ReadKey();
    }
}