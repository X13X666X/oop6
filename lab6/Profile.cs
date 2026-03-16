using System;
using System.Collections.Generic;

public class Profile
{
    private string photo;
    private string bio;
    private List<string> interests = new List<string>();
    private User user;

    public Profile(User user, string photo, string bio)
    {
        this.user = user;
        this.photo = photo;
        this.bio = bio;
    }

    public void AddInterest(string interest)
    {
        interests.Add(interest);
    }

    public void Display()
    {
        user.Display();

        Console.WriteLine($"Photo: {photo}");
        Console.WriteLine($"Bio: {bio}");

        Console.WriteLine("Interests:");
        foreach (var i in interests)
            Console.WriteLine("- " + i);
    }
}