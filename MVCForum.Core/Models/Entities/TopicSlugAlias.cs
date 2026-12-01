namespace MvcForum.Core.Models.Entities
{
    using System;
    using Interfaces;
    using Utilities;

    /// <summary>
    /// Старый адрес темы (например, кириллический) — для 301-редиректа на актуальный.
    /// </summary>
    public class TopicSlugAlias : IBaseEntity
    {
        public TopicSlugAlias()
        {
            Id = GuidComb.GenerateComb();
        }

        public Guid Id { get; set; }

        public string Slug { get; set; }

        public virtual Topic Topic { get; set; }
    }
}
