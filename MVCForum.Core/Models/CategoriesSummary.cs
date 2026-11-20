namespace MvcForum.Core.Models
{
    using Entities;

    /// <summary>
    /// Used when listing Categories
    /// </summary>
    public class CategorySummary
    {
        public virtual Category Category { get; set; }
        public int TopicCount { get; set; }
        public int PostCount { get; set; }
        public virtual Topic MostRecentTopic { get; set; }
    }
}