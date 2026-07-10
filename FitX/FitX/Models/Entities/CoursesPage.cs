using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("CoursesPages")]
    public class CoursesPage : BaseEntity
    {
      


        // Goals
        public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();
        // Our Courses
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        // Testimonial
        public virtual ICollection<Testimonial> Testimonials { get; set; } = new List<Testimonial>();

    }
}
