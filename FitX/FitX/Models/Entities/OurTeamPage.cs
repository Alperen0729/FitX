using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("OurTeamPages")]
    public class OurTeamPage : BaseEntity
    {
      
        // Our Team
       public virtual ICollection<OurTrainer> Trainers { get; set; } = new List<OurTrainer>();
    }
}
