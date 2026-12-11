using System;
using System.Reflection;
namespace Event; 

public class Reception : Event
{
      private List<string> _rsvp = new List<string>();



    public Reception(string title,string description,string date,string time,string address,List<string> rsvp)
    : base(title,description,date,time,address)
    {
        _rsvp = rsvp;
        _type = "Reception";
    }

    public void fullDetails()
    {
        
        Console.WriteLine($"Reception:\n{_title}\n{_description}\n{_date}\n{_time}\n{_address}\nRSVP:");
        foreach (string rsvp in _rsvp)
        {
         Console.WriteLine(rsvp);
            
        }
    }
    
}