using System;
namespace Order;


public class Address
{
    
    private string _street;
    private string _city;
    private string _state;
    private string _country;



    public Address(string street,string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }
    public bool InUS()
    {
        if(_country == "USA"  || _country == "US")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public string GetAdress()
    {
        return ($"{_street},{_city},{_state},{_country}");
    }
}

