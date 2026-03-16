import java.util.*;

public class Main {

    public static void main(String[] args) {

        Scanner sc = new Scanner(System.in);

        User user = new User();
        Profile profile = null;
        Post post = null;

        while (true) {

            System.out.println("\nMENU");
            System.out.println("1 - Create user");
            System.out.println("2 - Create profile");
            System.out.println("3 - Add interest");
            System.out.println("4 - Create post");
            System.out.println("5 - Show profile");
            System.out.println("6 - Show post");
            System.out.println("0 - Exit");

            int choice = sc.nextInt();
            sc.nextLine();

            switch (choice) {

                case 1:

                    System.out.print("Enter name: ");
                    user.setName(sc.nextLine());

                    System.out.print("Enter email: ");
                    user.setEmail(sc.nextLine());

                    break;

                case 2:

                    System.out.print("Photo: ");
                    String photo = sc.nextLine();

                    System.out.print("Bio: ");
                    String bio = sc.nextLine();

                    profile = new Profile(user, photo, bio);

                    break;

                case 3:

                    if (profile == null) {
                        System.out.println("Create profile first");
                        break;
                    }

                    System.out.print("Interest: ");
                    profile.addInterest(sc.nextLine());

                    break;

                case 4:

                    System.out.print("Post content: ");
                    String content = sc.nextLine();

                    post = new Post(user, content, new Date());

                    break;

                case 5:

                    if (profile != null)
                        profile.display();
                    else
                        System.out.println("Profile not created");

                    break;

                case 6:

                    if (post != null)
                        post.display();
                    else
                        System.out.println("Post not created");

                    break;

                case 0:
                    return;
            }
        }
    }
}
