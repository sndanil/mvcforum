namespace MvcForum.Core.Models.General
{
    using Entities;

    public class MarkAsSolutionReminder
    {
        public virtual Topic Topic { get; set; }
        public int PostCount { get; set; }
    }
}
