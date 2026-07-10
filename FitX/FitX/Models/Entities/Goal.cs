using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("Goals")]
    public class Goal : BaseEntity
    {
      

        public string? GoalsUpperTitle { get; set; }
        public string? GoalsTitle { get; set; }
        public string? GoalsDescription { get; set; }
        public string? GoalsIcon { get; set; }
        public string? GoalsTitle2 { get; set; }
        public string? GoalsDescription2 { get; set; }
        public string? GoalsIcon2 { get; set; }
        public string? GoalsButtonTitle { get; set; }
        public string? GoalsButtonUrl { get; set; }

        public string? GoalsImage { get; set; }
    }
}
