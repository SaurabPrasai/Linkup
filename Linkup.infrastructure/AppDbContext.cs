using Linkup.domain.Entities;
using Linkup.infrastructure.EfMapping;
using Microsoft.EntityFrameworkCore;

namespace Linkup.infrastructure;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users{ get; set; }
    public DbSet<Post> Posts{ get; set; }
    public DbSet<Like> Likes {  get; set; }

    public DbSet<Comment> Comments { get; set; }

    public DbSet<Notification> Notifications { get; set; }

    public DbSet<Friendship> Friendships { get; set; }

    public DbSet<Chat> Chats { get; set; }

    public DbSet<VerificationToken> VerificationTokens { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserAuthConfiguration());
        modelBuilder.ApplyConfiguration(new PostConfiguration());
        modelBuilder.ApplyConfiguration(new LikeConfiguration());
        modelBuilder.ApplyConfiguration(new CommentConfiguration());
        modelBuilder.ApplyConfiguration(new NotificationConfiguration());
        modelBuilder.ApplyConfiguration(new FriendshipConfiguration());
        modelBuilder.ApplyConfiguration(new ChatConfiguration());
        modelBuilder.ApplyConfiguration(new VerificationTokenConfiguration());

    }
}