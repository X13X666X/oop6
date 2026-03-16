import java.util.Date;

public class Post {

    private User author;
    private String content;
    private Date postDate;

    public Post(User author, String content, Date date) {
        this.author = author;
        this.content = content;
        this.postDate = date;
    }

    public long daysSincePost() {

        long diff = new Date().getTime() - postDate.getTime();

        return diff / (1000 * 60 * 60 * 24);
    }

    public void display() {

        System.out.println("\n--- POST ---");

        author.display();

        System.out.println("Content: " + content);

        System.out.println("Days since post: " + daysSincePost());
    }
}
