using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.ViewModels
{
    /// <summary>
    /// This ViewModel was created for the data coming from the Activitie entity
    /// </summary>
    public class ActivitieViewModel
    {
        [Required]
        public required int ActivityId { get; set; }

        [Required]
        public required string ActivityName { get; set; }

        [Required]
        public required string ActivityDescription { get; set; }

        [Required]
        public required int StatusId { get; set; }

        [Required]
        public required DateTime EngagementDate { get; set; }

        [Required]
        public required int EstimatedHours { get; set; }

        [Required]
        public required int ResponsibleId { get; set; }
    }
}
