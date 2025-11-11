using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pomelo.EntityFrameworkCore.MySql.Metadata;
using TaskMates.Data.Entities;

namespace TaskMates.Data
{
    public class TaskMatesDbContext : DbContext
    {
        public TaskMatesDbContext(DbContextOptions<TaskMatesDbContext> options)
            : base(options)
        {
        }

        public DbSet<EventsDb> EventsDb { get; set; }
        public DbSet<IdeasDb> IdeasDb { get; set; }
        public DbSet<ProfileDb> ProfileDb { get; set; }
        public DbSet<CommentsDb> CommentsDb { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure table names to match database
            modelBuilder.Entity<EventsDb>().ToTable("eventsdb");
            modelBuilder.Entity<IdeasDb>().ToTable("ideasdb");
            modelBuilder.Entity<ProfileDb>().ToTable("profiledb");
            modelBuilder.Entity<CommentsDb>().ToTable("commentsdb");

            // Configure auto-increment for primary keys
            modelBuilder.Entity<EventsDb>()
                .Property(e => e.EventsID)
                .ValueGeneratedOnAdd()
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity<IdeasDb>()
                .Property(i => i.IdeasID)
                .ValueGeneratedOnAdd()
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity<ProfileDb>()
                .Property(p => p.ProfileID)
                .ValueGeneratedOnAdd()
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            modelBuilder.Entity<CommentsDb>()
                .Property(c => c.CommentsID)
                .ValueGeneratedOnAdd()
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);
        }
    }
}

