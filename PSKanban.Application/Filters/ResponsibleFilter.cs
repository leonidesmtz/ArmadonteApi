using PSKanban.Filters;

namespace PSKanban.Application.Filters
{
    /// <summary>
    /// Filters that apply to the Responsible table
    /// </summary>
    public class ResponsibleFilter : IFilter
    {
        public int? ResponsibleId { get; set; }
    }
}