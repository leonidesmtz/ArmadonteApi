using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.ViewModels
{
    public class ImageCollectionViewModel
    {
        [Required]
        public required string CollectionId { get; set; }

        [Required]
        public required string ImageUrl { get; set; }
    }
}
