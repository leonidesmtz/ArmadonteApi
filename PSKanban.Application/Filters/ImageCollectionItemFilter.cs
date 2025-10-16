using PSKanban.Filters;

namespace PSKanban.Application.Filters
{
    /// <summary>
    /// Filters that apply to the ImageCollectionItem table
    /// </summary>
    public class ImageCollectionItemFilter : IFilter
    {
        public string? CollectionItemId { get; set; }
        public string? CollectionId { get; set; }
    }
}