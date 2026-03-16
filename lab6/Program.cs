using System;

class Program
{
    static void Main()
    {
        User user = new User();
        Profile profile = null;
        Post post = null;

        while (true)
        {
            Console.WriteLine("\nMENU");
            Console.WriteLine("1 - Create user");
            Console.WriteLine("2 - Create profile");
            Console.WriteLine("3 - Add interest");
            Console.WriteLine("4 - Create post");
            Console.WriteLine("5 - Show profile");
            Console.WriteLine("6 - Show post");
            Console.WriteLine("0 - Exit");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:

                    Console.Write("Name: ");
                    user.Name = Console.ReadLine();

                    Console.Write("Email: ");
                    user.Email = Console.ReadLine();

                    break;

                case 2:

                    Console.Write("Photo: ");
                    string photo = Console.ReadLine();

                    Console.Write("Bio: ");
                    string bio = Console.ReadLine();

                    profile = new Profile(user, photo, bio);

                    break;

                case 3:

                    if (profile == null)
                    {
                        Console.WriteLine("Create profile first");
                        break;
                    }

                    Console.Write("Interest: ");
                    profile.AddInterest(Console.ReadLine());

                    break;

                case 4:

                    Console.Write("Post content: ");
                    string content = Console.ReadLine();

                    post = new Post(user, content, DateTime.Now);

                    break;

                case 5:

                    if (profile != null)
                        profile.Display();
                    else
                        Console.WriteLine("Profile not created");

                    break;

                case 6:

                    if (post != null)
                        post.Display();
                    else
                        Console.WriteLine("Post not created");

                    break;

                case 0:
                    return;
            }
        }
    }
}