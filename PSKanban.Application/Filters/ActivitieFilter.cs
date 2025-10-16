using PSKanban.Filters;

namespace PSKanban.Application.Filters
{
    /// <summary>
    /// Filters that apply to the Activitie table
    /// </summary>
    public class ActivitieFilter : IFilter
    {
        public int? ActivityId { get; set; }
    }
}
