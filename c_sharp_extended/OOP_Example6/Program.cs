class OOP_Example6
{
    static void Main()
    {
        Product[] products = new Product[3];

        for(int i = 0; i < products.Length; i++)
        {
            System.Console.WriteLine($"Please enter details for product #: {(i + 1)}");
            System.Console.Write("Product Name: ");
            string name = System.Console.ReadLine();

            System.Console.Write("Product Cost: ");
            int cost = int.Parse(System.Console.ReadLine());

            System.Console.Write("Product ID: ");
            int id = int.Parse(System.Console.ReadLine());

            System.Console.Write("Quantity in Stock: ");
            int quantity = int.Parse(System.Console.ReadLine());

            products[i] = new Product();
            products[i].productName = name;
            products[i].cost=cost;
            products[i].productID = id;
            products[i].quantityInStock = quantity;



            System.Console.WriteLine("****************************************");
            //Display details for products
            System.Console.WriteLine("\n Product Details");
            System.Console.WriteLine($"Product Name: {products[i].productName}");
            System.Console.WriteLine($"Product ID: {products[i].productID}");
            System.Console.WriteLine($"Product Cost: {products[i].cost}");
            System.Console.WriteLine($"Quantity in Stock: {products[i].quantityInStock}");
            System.Console.WriteLine("****************************************");

            System.Console.ReadKey();
        }

       
    }
}