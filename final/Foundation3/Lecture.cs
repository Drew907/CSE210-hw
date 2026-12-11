using System;
namespace Event; 

public class Lecture : Event
{
    private string _speakerName;
    private int _capacity;

    public Lecture(string title,string description,string date,string time,string address,string speakerName,int capacity)
    : base(title,description,date,time,address)
    {
        _speakerName = speakerName;
        _capacity = capacity;
        _type = "Lecture";
    }

     public void fullDetails()
    {
        
        Console.WriteLine($"Lecture Event:\n{_title}\n{_description}\n{_speakerName}\n{_date}\n{_time}\n{_address}\nCapacity: {_capacity}");
    }


}