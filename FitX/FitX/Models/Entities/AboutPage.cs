using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("AboutPages")]
    public class AboutPage : BaseEntity 
    {

        // About Section
        public virtual ICollection<AboutSection> Sections { get; set; } = new List<AboutSection>();
        // Goals
        public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();
        // Highlights
        public virtual ICollection<Highlight> Highlights { get; set; } = new List<Highlight>();
        // Banner
        public virtual ICollection<Banner> Banners { get; set; } = new List<Banner>();
        // Our Trainer
        public virtual ICollection<OurTrainer> OurTrainers { get; set;} = new List<OurTrainer>();

    }
}
