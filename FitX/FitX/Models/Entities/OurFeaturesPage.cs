using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("OurFeaturesPages")]
    public class OurFeaturesPage : BaseEntity
    {
        // Highlight
        public virtual ICollection<Highlight> Highlights { get; set; } = new List<Highlight>();
    }
}
