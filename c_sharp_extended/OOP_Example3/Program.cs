class Product_OOP
{
    static void Main()
    {
        //create reference variable of 3 products
        Product product1, product2, product3;

        //create objects
        product1= new Product();
        product2= new Product();
        product3= new Product();

        //initialize fields
        product1.productID = 1001;
        product1.productName = "Mobile";
        product1.cost = 20000;
        product1.quantityInStock = 1500;
        

        product2.productID = 1003;
        product2.productName = "Laptop";
        product2.cost = 45000;
        product2.quantityInStock = 5500;

        product3.productID = 1004;
        product3.productName = "Desktop";
        product3.cost = 67000;
        product3.quantityInStock = 10000;

        //get values from fields
        System.Console.WriteLine("****************************************************");

        System.Console.WriteLine("Product 1");
        System.Console.WriteLine($"Product ID: {product1.productID}");
        System.Console.WriteLine($"Product Name: {product1.productName}");
        System.Console.WriteLine($"Product Cost: {product1.cost}");
        System.Console.WriteLine($"Quantity In Stock: {product1.quantityInStock}");

        System.Console.WriteLine("****************************************************");

        System.Console.WriteLine("Product 2");
        System.Console.WriteLine($"Product ID: {product2.productID}");
        System.Console.WriteLine($"Product Name: {product2.productName}");
        System.Console.WriteLine($"Product Cost: {product2.cost}");
        System.Console.WriteLine($"Quantity In Stock: {product2.quantityInStock}");

        System.Console.WriteLine("****************************************************");

        System.Console.WriteLine("Product 3");
        System.Console.WriteLine($"Product ID: {product3.productID}");
        System.Console.WriteLine($"Product Name: {product3.productName}");
        System.Console.WriteLine($"Product Cost: {product3.cost}");
        System.Console.WriteLine($"Quantity In Stock: {product3.quantityInStock}");

        System.Console.WriteLine("****************************************************");

        System.Console.ReadKey();

    }
}