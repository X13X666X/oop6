using System;

public class Post
{
    private User author;
    private string content;
    private DateTime postDate;

    public Post(User author, string content, DateTime date)
    {
        this.author = author;
        this.content = content;
        this.postDate = date;
    }

    public int DaysSincePost()
    {
        return (DateTime.Now - postDate).Days;
    }

    public void Display()
    {
        Console.WriteLine("Post author:");
        author.Display();
        Console.WriteLine("Content: " + content);
        Console.WriteLine("Days since post: " + DaysSincePost());
    }
}