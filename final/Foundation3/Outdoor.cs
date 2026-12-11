using System;
namespace Event; 

public class Outdoor : Event
{
    private string _weatherStatement;



     public Outdoor(string title,string description,string date,string time,string address,string weatherStatement)
    : base(title,description,date,time,address)
    {
        _weatherStatement = weatherStatement;
        _type = "Outdoor";
    }

    public void fullDetails()
    {
        
        Console.WriteLine($"Outdoor Activity:\n{_title}\n{_description}\n{_date}\n{_time}\n{_address}\nWeather statement:{_weatherStatement}");
   
            
        
    }



}