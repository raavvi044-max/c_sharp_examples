class Program
{

    static void Main()
    {
        //array of food list
        string[] menuItems = { "Pizza", "Biryani", "Idly", "Burger", "Sandwich", "Roti Sabji","Mixed fried rice","Hot dogs" };
        double[] prices = { 125.55, 250.16, 88.55, 120.44, 66.66, 110.33,350.43,250.33 };

        System.Console.WriteLine("Welcome to our Food Menu");
        System.Console.WriteLine("Please select an item by number: ");

        //using for loop displaying all food items with prices
        for(int i=0;i<menuItems.Length;i++)
        {
            System.Console.WriteLine((i+1)+". "+menuItems[i]+ " - $" + prices[i]);
        }

        int userSelection = int.Parse(System.Console.ReadLine());

        if(userSelection>0 && userSelection <= menuItems.Length)
        {
            double price = prices[userSelection - 1];
            System.Console.WriteLine($"You selected {menuItems[userSelection-1]} for ${price}");
            if (price > 200)
            {
                System.Console.WriteLine("This is a premium Item");
            }
            else
            {
                System.Console.WriteLine("This is a standard Item");

            }
        }
        else
        {
            System.Console.WriteLine("Invalid Selection.Please try again...");
        }
        System.Console.ReadKey();
    }
}
