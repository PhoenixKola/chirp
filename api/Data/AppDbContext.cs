using Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Like> Likes => Set<Like>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Follow> Follows => Set<Follow>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(x => x.Username).IsUnique();
        b.Entity<Post>().HasOne(p => p.User).WithMany(u => u.Posts).HasForeignKey(p => p.UserId);
        b.Entity<Like>().HasKey(x => new { x.UserId, x.PostId });
        b.Entity<Like>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        b.Entity<Like>().HasOne(x => x.Post).WithMany(p => p.Likes).HasForeignKey(x => x.PostId);
        b.Entity<Comment>().HasOne(x => x.Post).WithMany(p => p.Comments).HasForeignKey(x => x.PostId);
        b.Entity<Comment>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        b.Entity<Follow>().HasKey(x => new { x.FollowerId, x.FollowingId });
        b.Entity<Follow>().HasOne(x => x.Follower).WithMany(u => u.Following).HasForeignKey(x => x.FollowerId).OnDelete(DeleteBehavior.NoAction);
        b.Entity<Follow>().HasOne(x => x.Following).WithMany(u => u.Followers).HasForeignKey(x => x.FollowingId).OnDelete(DeleteBehavior.NoAction);
    }
}