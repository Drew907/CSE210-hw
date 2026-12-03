
using System.ComponentModel.DataAnnotations;

namespace Foundation1;


public class Video
{

    public string _title;
    public string _author;
    public string _length;
    public List<Comments> _comments = new List<Comments>();



public void Display()
    {
        Console.WriteLine($"\r\n{_author}\r\n{_title}\r\n{_length}\r\nComments:");
        foreach (Comments comment in _comments)
        {
            comment.Display();
        }

    }
}