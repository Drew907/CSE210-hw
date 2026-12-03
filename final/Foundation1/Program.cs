
namespace Foundation1;
class Program
{
    static void Main(string[] args)
    {
        List<Video> _videos = new List<Video>();

        Comments comment1 = new Comments();
        comment1._commentName = "SanDieagoZoo";
        comment1._comment = "We're so honored that the first ever YouTube video was filmed here!";

        Comments comment2 = new Comments();
        comment2._commentName = "DaquanWiltshire";
        comment2._comment = "This started it all...... bruh 😳";

        Comments comment3 = new Comments();
        comment3._commentName = "Jeff-th5ob";
        comment3._comment = "This guys is the only person who has the rights to say 'first' on youtube.";
       
        Video video1 = new Video();
        video1._author = "jawed";
        video1._title = "Me at the zoo";
        video1._length = "0:19";

        video1._comments.Add(comment1);
        video1._comments.Add(comment2);
        video1._comments.Add(comment3);
        _videos.Add(video1);




        Comments comment4 = new Comments();
        comment4._commentName = "AshJhornsby_76";
        comment4._comment = "I printed ur thumbnail and stuck it to my wall bc this video was so good";

        Comments comment5 = new Comments();
        comment5._commentName = "imSkitz";
        comment5._comment = "KFC been real quiet since this dropped.";

        Comments comment6 = new Comments();
        comment6._commentName = "Diamondrag0n";
        comment6._comment = "I was hesitant clicking on this video, but now that I see it, I do not regret clicking on it.";
       
        Video video2 = new Video();
        video2._author = "M&Jmetal";
        video2._title = "How to make pickle pepsi at home for free";
        video2._length = "4:16";

        video2._comments.Add(comment4);
        video2._comments.Add(comment5);
        video2._comments.Add(comment6);
        _videos.Add(video2);
      

        Comments comment7 = new Comments();
        comment7._commentName = "thegaminglost7485";
        comment7._comment = "His mustache : +1000 Horsepowe";

        Comments comment8 = new Comments();
        comment8._commentName = "Konnen7354";
        comment8._comment = "For the guy in the Porsche, it was the most important race in his life. For Juan, it was a Tuesday.";

        Comments comment9 = new Comments();
        comment9._commentName = "QVR-ti7ce";
        comment9._comment = "Guy shifts through gears like he lost the divorce";
       
        Video video3 = new Video();
        video3._author = "Soy tony Araujo";
        video3._title = "Nissan MAXIMA 3.5 turbo VS Porshe turbo Jdm vs Germany";
        video3._length = "0:56";

        video3._comments.Add(comment7);
        video3._comments.Add(comment8);
        video3._comments.Add(comment9);
        _videos.Add(video3);


        foreach(Video video in _videos)
        {
            video.Display();
        }
    





    
    }
}