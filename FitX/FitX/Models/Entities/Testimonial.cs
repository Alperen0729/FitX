using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("Testimonials")]
    public class Testimonial : BaseEntity
    {
       

        public string? TestimonialTitle { get; set; }
        public string? TestimonialCustomerImageUrl { get; set; }
        public string? TestimonialCustomerComment { get; set; }
        public string? TestimonialCustomerName { get; set; }
        public string? TestimonialCustomerPosition { get; set; }
        public string? TestimonialCustomerRatings { get; set; }

    }
}
