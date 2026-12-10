using FAQs_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace FAQs_App.Models
{
    public class FaqsContext : DbContext
    {
        public FaqsContext(DbContextOptions<FaqsContext> options)
            : base(options)
        { }

        public DbSet<FAQ> FAQs { get; set; } = null!;
        public DbSet<Topic> Topics { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Topic>().HasData(
                new Topic { TopicId = "boot", Name = "Bootstrap" },
                new Topic { TopicId = "csharp", Name = "C#" },
                new Topic { TopicId = "js", Name = "JavaScript" }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = "gen", Name = "General" },
                new Category { CategoryId = "hist", Name = "History" }
            );

            modelBuilder.Entity<FAQ>().HasData(
                new FAQ
                {
                    FAQId = 1,
                    Question = "What is Bootstrap?",
                    Answer = "A CSS framework for creating responsive web apps for multiple screen sizes.",
                    TopicId = "boot",
                    CategoryId = "gen"
                },
                new FAQ
                {
                    FAQId = 2,
                    Question = "What is C#?",
                    Answer = "A general purpose object oriented language that uses a concise, Java-like syntax.",
                    TopicId = "csharp",
                    CategoryId = "gen"
                },
                new FAQ
                {
                    FAQId = 3,
                    Question = "What is JavaScript?",
                    Answer = "A general purpose scripting language that executes in a web browser.",
                    TopicId = "js",
                    CategoryId = "gen"
                },
                new FAQ
                {
                    FAQId = 4,
                    Question = "When was Bootstrap first released?",
                    Answer = "In 2011.",
                    TopicId = "boot",
                    CategoryId = "hist"
                },
                new FAQ
                {
                    FAQId = 5,
                    Question = "When was C# first released?",
                    Answer = "In 2002.",
                    TopicId = "csharp",
                    CategoryId = "hist"
                },
                new FAQ
                {
                    FAQId = 6,
                    Question = "When was JavaScript first released?",
                    Answer = "In 1995.",
                    TopicId = "js",
                    CategoryId = "hist"
                }
            );
        }
    }
}