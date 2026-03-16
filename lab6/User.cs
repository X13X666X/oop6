using System;

public class User
{
    private string name;
    private string email;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    public void Display()
    {
        Console.WriteLine($"User: {name}, Email: {email}");
    }
}