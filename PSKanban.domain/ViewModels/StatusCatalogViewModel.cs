using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.ViewModels
{
    /// <summary>
    /// This ViewModel was created for the data coming from the StatusCatalog entity
    /// </summary>
    public class StatusCatalogViewModel
    {
        [Required]
        public required int StatusId { get; set; }

        [Required]
        public required string Description { get; set; }
    }
}
