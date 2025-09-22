namespace Linkup.domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    
    public string Fullname { get; private set; }
    
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public string Role { get; private set; }

    public string ImageUrl { get; private set; }

    public bool IsEmailVerified { get; private set; } 


    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    
    protected User(){}

    public User(string fullname,string email, string password, string role="user")
    {
        this.Id = Guid.NewGuid();
        this.Fullname = fullname;
        SetUserName(fullname);
        SetEmail(email);
        this.Password = password;
        this.Role = role;
        this.IsEmailVerified = false;
        var nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
        this.CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
        this.UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone);
        this.ImageUrl="Box"+new Random().Next(1,9)+".png";

    }
    
    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            throw new ArgumentException("Invalid email");
        }
        this.Email = email;
    }

    public void SetUserName(string fullname)
    {
        string firstName = fullname.Split(' ')[0];
        this.Username  = firstName.ToLower() + Guid.NewGuid().ToString("N").Substring(0, 6);
    }

    public void UpdateEmailVerificationStatus()
    {
        this.IsEmailVerified = true;

    }

    public ICollection<Notification> SentNotifications { get; private set; } = new List<Notification>();

   public ICollection<Notification> ReceivedNotifications { get; private set; } = new List<Notification>();

    public ICollection<Post> Posts { get; set; } = new List<Post>();

    public ICollection<Friendship> friendships { get; set; }=new List<Friendship>();

    public VerificationToken VerificationToken { get; set; }

}