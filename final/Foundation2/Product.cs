using System;
namespace Order;

public class Product
{
    private string _productName;
    private string _productId;
    private decimal _pricePer;
    private int _quantity;


    public Product(string productName, string productId, decimal pricePer,int quantity)
        {
            _productName = productName;
            _productId = productId;
            _pricePer = pricePer;
            _quantity = quantity;
        }


    public string GetInfo()
    {
        decimal total = _pricePer * _quantity;
        return ($"{_productName},{_productId},{_quantity},{_pricePer}, total: ${total}");
    }
    public decimal getTotal()
    {
        decimal total = _pricePer * _quantity;
        return total;
    }
}