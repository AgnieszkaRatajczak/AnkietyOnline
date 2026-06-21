using AnkietyOnline.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AnkietyOnline.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Survey> Surveys => Set<Survey>();
        public DbSet<Option> Options => Set<Option>();
        public DbSet<Vote> Votes => Set<Vote>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Survey>()
                .HasMany(s => s.Options)
                .WithOne(o => o.Survey)
                .HasForeignKey(o => o.SurveyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Option>()
                .HasMany(o => o.Votes)
                .WithOne(v => v.Option)
                .HasForeignKey(v => v.OptionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Vote>()
                .HasOne(v => v.Survey)
                .WithMany()
                .HasForeignKey(v => v.SurveyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Vote>()
                .Property(v => v.RespondentId)
                .HasMaxLength(450);

            builder.Entity<Vote>()
                .HasIndex(v => new { v.SurveyId, v.RespondentId })
                .IsUnique();
        }
    }
}
