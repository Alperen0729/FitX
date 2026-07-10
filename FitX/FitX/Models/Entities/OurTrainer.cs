using FitX.Models.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitX.Models.Entities
{
    [Table("OurTrainers")]
    public class OurTrainer : BaseEntity
    {

        public string? OurTrainerTitle { get; set; }
        public string? OurTrainerDescription { get; set; }
        public string? OurTrainerCardImageUrl { get; set; }
        public string? OurTrainerCardFacebookUrl { get; set; }
        public string? OurTrainerCardTwitterUrl { get; set; }
        public string? OurTrainerCardInstragramUrl { get; set; }
        public string? OurTrainerCardLinkedInUrl { get; set; }
        public string? OurTrainerCardName { get; set; }
        public string? OurTrainerCardPosition { get; set; }
    }
}
