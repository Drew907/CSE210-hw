using System;
using System.ComponentModel.DataAnnotations;
namespace Activity;


public class Running : Activity
{
     
     private float _distance;
     private float _pace;
     private float _speed;
    public Running(string date,float length, float distance)
    : base(date,length,"Running")
    {
        _distance = distance;
        _pace = 0;
        _speed = 0;
    }
    public override void GetSummary()
    {
        float length = getLength();
        string date = getDate();
        _speed = _distance/ length*60;
        _pace = length / _distance;

        Console.WriteLine($"{date} Running ({length} min): Distance {_distance} miles, Speed {_speed} mph, Pace {_pace}");

    }
}