using System;
namespace Activity;

public class Swimming : Activity
{
    private int _laps;
    private float _distance;
public Swimming(string date,float length, int laps)
    : base(date,length,"Running")
    {
        _laps = laps;
    }
     public override void GetSummary()
    {
        float length = getLength();
        string date = getDate();
        _distance = _laps * 10/31;

        Console.WriteLine($"{date} Swimming ({length} min): Distance {_distance} miles, Laps: {_laps}");

    }


}