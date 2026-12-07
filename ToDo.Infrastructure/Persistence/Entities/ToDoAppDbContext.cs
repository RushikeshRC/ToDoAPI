using Microsoft.EntityFrameworkCore;

namespace ToDo.Infrastructure.Persistence.Entities
{
    public class ToDoAppDbContext : DbContext
    {
        public ToDoAppDbContext(DbContextOptions<ToDoAppDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<ToDoList> ToDoLists { get; set; }
        public DbSet<ToDoItem> ToDoItems { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ToDoItemTag> ToDoItemTags { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply configurations from the assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ToDoAppDbContext).Assembly);

            // Comment -> ToDoItem (One-to-Many)
            // Deleting a ToDoItem automatically deletes its comments.
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.ToDoItem)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.ToDoItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Comment -> User (Many-to-One)
            // Prevent multiple cascade paths.
            // A User cannot be deleted while comments reference that User.
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
