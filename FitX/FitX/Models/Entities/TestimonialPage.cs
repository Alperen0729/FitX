using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("TestimonialPages")]
    public class TestimonialPage : BaseEntity
    {
        // Testimonial
        public virtual ICollection<Testimonial> Testimonials { get; set; } = new List<Testimonial>();
    }
}
