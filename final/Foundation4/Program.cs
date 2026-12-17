using System;
using System.Diagnostics;
namespace Activity;
class Program
{
    static void Main(string[] args)
    {
        List<Activity> _activities = new List<Activity>();


        _activities.Add(new Running("11/23/26",30,3));
        _activities.Add(new Stationary("4/6/2026",60,13));
        _activities.Add(new Swimming("7/19/2026",15,10));



        foreach(Activity activity in _activities)
        {
            activity.GetSummary();
            
            
        }
    }
}