using System.ComponentModel.DataAnnotations;

namespace PSKanban.Domain.ViewModels
{
    /// <summary>
    /// This ViewModel was created for the data coming from the ImageCollectionItem entity
    /// </summary>
    public class ImageCollectionItemViewModel
    {
        [Required]
        public required string CollectionItemId { get; set; }

        [Required]
        public required string CollectionId { get; set; }

        [Required]
        public required string ImageItemUrl { get; set; }
    }
}
