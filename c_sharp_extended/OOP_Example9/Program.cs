
class Program
{
    static void Main()
    {
        Product product1, product2;

        product1 = new Product();
       // product2 = new Product();

        //product1.productName = "Mobile"; - not accessible
        product1.quantityInStock = 1;
        //product1.productID=12 - not accessible
        //product1.cost=2000 - not accessible
    }
}

//child class at other project

public class InternationalProduct : Product
{
    public void Method1()
    {
        quantityInStock = 33;//accessible
        cost = 12;//accessible
        productName = "Mobile";//accessible
    }
}

//other class at other project

public class OtherClass
{
    public void Method2()
    {
        Product product1;
        product1 = new Product();
        product1.quantityInStock = 1;//accessible
        
    }
}