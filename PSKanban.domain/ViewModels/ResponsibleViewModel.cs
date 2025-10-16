using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.ViewModels
{
    /// <summary>
    /// This ViewModel was created for the data coming from the Responsible entity
    /// </summary>
    public class ResponsibleViewModel
    {
        [Required]
        public required int ResponsibleId { get; set; }

        [Required]
        public required string ResponsibleName { get; set; }
    }
}