using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("AboutSections")]
    public class AboutSection : BaseEntity
    {
        

        public string? AboutSectionUpperTitle { get; set; }
        public string? AboutSectionTitle { get; set; }
        public string? AboutSectionDescription { get; set; }
        public string? AboutSectionMissionTitle { get; set; }
        public string? AboutSectionMissionText { get; set; }
        public string? AboutSectionVisionTitle { get; set; }
        public string? AboutSectionVisionText { get; set; }
        public string? AboutSectionGoalTitle { get; set; }
        public string? AboutSectionGoalText { get; set; }

        public string? AboutSectionButtonTitle { get; set; }
        public string? AboutSectionButtonUrl { get; set; }
        public string? AboutSectionPhoneNumber { get; set; }
    }
}
