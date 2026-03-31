class Program
{
    static void Main()
    {
        string[] menuItems = { "Pizza", "Biryani", "Idly", "Burger", "Sandwich", "Roti Sabji", "Mixed fried rice", "Hot dogs" };
        double[] prices = { 125.55, 250.16, 88.55, 120.44, 66.66, 110.33, 350.43, 250.33 };

        double total = 0;
        string input = "";
        string choice = "";

        System.Console.WriteLine("Welcome to our restaurant!Please select an item: ");
        for (int i = 0; i < menuItems.Length; i++)
        {
            System.Console.WriteLine($"{(i + 1)}. {menuItems[i]} - ${prices[i]}");
        }

        while(true)
        {
            System.Console.Write("Select item number or 0 to exit: ");
            input = System.Console.ReadLine();
            if (input == "0")
            {
                break;
            }
            else if (input == "1")
            {
                total += prices[0];

            }
            else if (input == "2")
            {
                total += prices[1];

            }
            else if (input == "3")
            {
                total += prices[2];

            }
            else if (input == "4")
            {
                total += prices[3];
            }
            else if (input == "5")
            {
                total += prices[4];
            }
            else if (input == "6")
            {
                total += prices[5];
            }
            else if (input == "7")
            {
                total += prices[6];
            }
            else if (input == "8")
            {
                total += prices[7];
            }
            else
            {
                System.Console.WriteLine("Invalid Selection.Please try again...");
            }
            System.Console.Write("Do you want to order more?(Y/N): ");
            choice = System.Console.ReadLine();
            if (choice.ToUpper() == "N")
            {
                break;
            }

        }
        System.Console.WriteLine($"Your total bill is: ${total}");
        System.Console.ReadKey();


    }
}