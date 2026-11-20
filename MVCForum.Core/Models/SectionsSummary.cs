namespace MvcForum.Core.Models
{
    using System.Collections.Generic;
    using Entities;

    /// <summary>
    /// Used when listing summaries
    /// </summary>
    public class SectionSummary
    {
        public virtual Section Section { get; set; }
        public virtual List<CategorySummary> CategorySummaries { get; set; }
    }
}