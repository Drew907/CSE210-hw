using System;
using System.Numerics;
using System.Text;
namespace Order;

public class Order
{
    private List<Product> _products;
    private Customer _customer;


    public Order(string name,string street,string city,string state,string country,List<Product> products)
    {

        _customer = new Customer( name, street,city,state,country);
        _products = products;
    }

    public string getPackingLabel()
    {
        string output = "";
        foreach (Product product in _products)
        {
            output += product.GetInfo() +"\n";
        }
        return output;
    }

    public string getShippingLable()
    {
        string info = _customer.GetInfo();
        return info;
    }
    public string getBillingInfo()
    {
        decimal total = 0;
        foreach (Product product in _products)
        {
            decimal price = product.getTotal();
            total += price;
            
        }
        decimal shipping = 0;
        bool InUS = _customer.InUS();
        if (InUS == true)
        {
            shipping = 5;
        }
        else
        {
            shipping = 35;
        }
        string address = _customer.GetInfo();

        return $"{address},Total: ${total+shipping}";
    }
}   