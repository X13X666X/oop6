import java.util.ArrayList;
import java.util.List;

public class Profile {

    private String photo;
    private String bio;
    private List<String> interests = new ArrayList<>();
    private User user;

    public Profile(User user, String photo, String bio) {
        this.user = user;
        this.photo = photo;
        this.bio = bio;
    }

    public void addInterest(String interest) {
        interests.add(interest);
    }

    public void display() {

        System.out.println("\n--- PROFILE ---");

        user.display();

        System.out.println("Photo: " + photo);
        System.out.println("Bio: " + bio);

        System.out.println("Interests:");
        for (String i : interests)
            System.out.println("- " + i);
    }
}
