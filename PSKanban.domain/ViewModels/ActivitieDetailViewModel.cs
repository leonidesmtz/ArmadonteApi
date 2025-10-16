using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.ViewModels
{
    /// <summary>
    /// This ViewModel was created for the data coming from Detail of Activitie entity
    /// </summary>
    public class ActivitieDetailViewModel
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
        public required string Description { get; set; }

        public DateTime? EngagementDate { get; set; }

        [Required]
        public int? EstimatedHours { get; set; }

        [Required]
        public required int ResponsibleId { get; set; }

        [Required]
        public required string ResponsibleName { get; set; }
    }
}