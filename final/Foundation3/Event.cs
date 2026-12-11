using System;
namespace Event; 


public class Event
{
    protected string _type;
    protected string _title;
    protected string _description;
    protected string _date;
    protected string _time;
    protected string _address;

    public Event(string title,string description,string date,string time,string address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;

    }

    public void standardDetails()
    {
        Console.WriteLine($"{_title}\n{_description}\n{_date}\n{_time}\n{_address}");

    }
    public void shortDetails()
    {
        Console.WriteLine($"{_type}\n{_title}\n{_date}");
    }

}