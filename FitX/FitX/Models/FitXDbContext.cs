using FitX.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitX.Models
{
    public class FitXDbContext : DbContext
    {
        public FitXDbContext() { }

        public FitXDbContext(DbContextOptions<FitXDbContext> options) : base(options) { }

        public DbSet<AboutPage> AboutPages { get; set; }
        public DbSet<AboutSection> AboutSections { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogsPage> BlogsPages { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CoursesPage> CoursesPages { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Highlight> Highlights { get; set; }
        public DbSet<HomePage> HomePages { get; set; }
        public DbSet<OurFeaturesPage> OurFeaturesPages { get; set; }
        public DbSet<OurTeamPage> OurTeamPages { get; set; }
        public DbSet<OurTrainer> OurTrainers { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<TestimonialPage> TestimonialPages { get; set; }
        public DbSet<User> Users { get; set; }


    }
}
