using System;
namespace Event; 

class Program
{
    static void Main(string[] args)
    {
       List<Event> _events = new List<Event>();
       List<string> emails = new List<string>();
       emails.Add("Example1@email.com");
       emails.Add("Example2@email.com");
       emails.Add("Example3@email.com");
       _events.Add(new Reception("Ben & Laney's reception","Celebrate their wedding.","Jan 19 2026","5:00pm","2495 E Lincoln Rd, Idaho Falls, ID 83401",emails));
        _events.Add(new Lecture("Number Theory","Learn number theory with Leonhard Euler","Oct 14 1764","10:30am","Peterspl. 1, 4001 Basel, Switzerland","Leonhard Euler",32));
        _events.Add(new Outdoor("Mountain biking tournament","8 part slalum Mountain bikeing tournament, Dinner served","Jul 9 2027","3:00pm","5488 E Kelly Cyn Rd, Ririe, ID 83443","78 degrees and sunny."));



       foreach(Event events in _events)
       {
        Console.WriteLine("\nStandard Details:");
        events.standardDetails();
        Console.WriteLine("\nFull Details:");
        if (events is Reception reception)
            {
                reception.fullDetails();
                
            }
        if (events is Lecture lecture)
            {
                lecture.fullDetails();
            }
        if (events is Outdoor outdoor)
            {
                outdoor.fullDetails();
            }
            Console.WriteLine("\nShort Details:");
            events.shortDetails();
        }




    }
}