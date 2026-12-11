using System;
namespace Order;


public class Customer
{
    private string _name;
    private Address _address;

public Customer(string name,string street,string city,string state,string country)
    {
        _name = name;
        _address = new Address(street,city,state,country);
    }
public bool InUS()
    {
        bool temp = _address.InUS();
        return temp;
    }
public string GetInfo()
    {
        string address = _address.GetAdress();
        return ($"{_name}-{address}");
    }
}