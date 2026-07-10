using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace FitX.Models.Entities
{
    [Table("HomePages")]
    public class HomePage : BaseEntity
    {
  

        // Slide
        public string? SlideUpperTitle { get; set; }
        public string? SlideTitle { get; set; }
        public string? SlideDescription { get; set; }
        public string? SlideButtonUrl { get; set; }
        public string? SlideButtonTitle { get; set; }
        public string? SlideButtonUrl2 { get; set; }
        public string? SlideButtonTitle2 { get; set; }

        // AboutSection
        public virtual ICollection<AboutSection> Sections { get; set; } = new List<AboutSection>();

        // Goals
        public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();

        // Highlights
        public virtual ICollection<Highlight> Highlights { get; set; } = new List<Highlight>();

        // Our Courses
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

        // Our Blogs
        public virtual ICollection<Blog> Blogs { get; set; } = new List<Blog>();

        // Banner
        public virtual ICollection<Banner> Banner { get; set; } = new List<Banner>();

        // Our Trainer
        public virtual ICollection<OurTrainer> OurTrainers { get; set; } = new List<OurTrainer>();

        // Testimonial 
        public virtual ICollection<Testimonial> Testimonials { get; set; } = new List<Testimonial>();

    }
}
