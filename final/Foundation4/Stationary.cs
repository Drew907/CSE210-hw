using System;
namespace Activity;


public class Stationary : Activity
{
    private float _distance;
    private float _speed;
    public Stationary(string date,float length, float speed)
    : base(date,length,"Stationary")
    {
        _speed = speed;
        _distance = 0;
    }


    public override void GetSummary()
        {
            float length = getLength();
            string date = getDate();
            _distance = _speed * length/60;          

            Console.WriteLine($"{date} Stationary Cycling ({length} min): Distance {_distance} miles, Speed {_speed} mph");

        }


}