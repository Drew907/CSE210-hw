using System;
using System.ComponentModel.DataAnnotations;
namespace Foundation1;


public class Comments
{
    public string _comment;
    public string _commentName;

    public void Display()
    {
        Console.WriteLine($"{_commentName}\r\n{_comment}");
    }
}
