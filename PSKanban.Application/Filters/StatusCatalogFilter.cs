using PSKanban.Filters;

namespace PSKanban.Application.Filters
{
    /// <summary>
    /// Filters that apply to the StatusCatalog table
    /// </summary>
    public class StatusCatalogFilter : IFilter
    {
        public int? StatusId { get; set; }
    }
}
