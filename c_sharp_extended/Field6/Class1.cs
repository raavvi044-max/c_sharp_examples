public class Product
{

    private int productID;
    protected string productName;
    protected internal double cost;
    public int quantityInStock;
}

//Child class at same assembly/project

public class DomesticProduct:Product
{
    public void Method1()
    {
        //productID = 11;- it is not accessible because it is private
        productName = "ABCC";//accessible
        cost = 1000;//accessible
        quantityInStock = 10;//accessible
    }
}

//other class at same project/assembly
public class OtherClass
{
    public void Method2()
    {
        Product product = new Product();
        //product.productID = 1;//not accessible
       // product.productName = 'asas';
        product.cost = 2000;
        product.quantityInStock = 15;
    }
}