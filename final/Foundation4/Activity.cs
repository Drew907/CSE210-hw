using System;
using System.Dynamic;
using System.Reflection.Metadata.Ecma335;
namespace Activity;

public abstract class Activity
{
    private string _date;
    private float _length;
    private string _activityName;

    public Activity(string date, float length, string activityName)
    {
        _date = date;
        _length = length;
        _activityName = activityName;
    }

    public abstract void GetSummary();

    public string getDate()
    {
        return _date;
    }
    public float getLength()
    {
        return _length;
    }
    
    
}