namespace PSKanban.Helpers
{
    /// <summary>
    /// Generic structure for response
    /// </summary>
    public class JsonMessageResult
    {
        /// <summary>
        /// If all is OK Success = 1
        /// Not is OK then Success = 0
        /// </summary>
        public int Success { get; set; }
        /// <summary>
        /// Generic object 
        /// </summary>
        public object Detail { get; set; }
    }
}