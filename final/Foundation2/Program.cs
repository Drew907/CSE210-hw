using System;
using System.Data;
using System.Reflection.Emit;
namespace Order;

class Program
{
    static void Main(string[] args)
    {
        List<Order> _orders = new List<Order>();

        List<Product> products1 = new List<Product>();

        products1.Add(new Product("White Gravy", "66739562", 4.98m, 3));
        products1.Add(new Product("Baked Beans", "12095892", 1.64m, 2));

        _orders.Add(new Order("Franklin D. Roosevelt","4097 Albany Post Road","Hyde Park","NY","US",products1));




        List<Product> products2 = new List<Product>();
        products2.Add(new Product("Potatoes", "4612424", 0.31m, 300));
        products2.Add(new Product("Ground Beef", "53957384", 4.34m, 20));
        _orders.Add(new Order("Dick McDonald","1398 N. 'E' Street","San Bernardino","CA","US",products2));


        List<Product> products3 = new List<Product>();
        products3.Add(new Product("Beans", "4435356", 2.56m, 4));
        products3.Add(new Product("White Bread", "35354363", 2.73m, 2));
        _orders.Add(new Order("Dick McDonald","70 Sandford Rd"," Birmingham","B13 9BS","UK",products3));





        foreach (Order order in _orders)





        {   Console.WriteLine("Packing Lable:");
            string packinglabel = order.getPackingLabel();
            Console.WriteLine(packinglabel);


            Console.WriteLine("Shipping Lable:");
            string shippingLable = order.getShippingLable();
            Console.WriteLine($"{shippingLable}\n");

            Console.WriteLine("Billing Info:");
            string billingInfo = order.getBillingInfo();
            Console.WriteLine($"{billingInfo}\n");

        }
    
    


    }
    
    
        
    
}