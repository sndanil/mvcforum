namespace MvcForum.Web.ViewModels.Topic
{
    using System;

    /// <summary>
    /// Элемент блока «Обновления в теме» — выделенное администратором сообщение.
    /// </summary>
    public class PostHighlightItem
    {
        public Guid PostId { get; set; }

        /// <summary>
        /// 1 — обновление, 2 — важно.
        /// </summary>
        public int Type { get; set; }

        public string UserName { get; set; }

        public DateTime DateCreated { get; set; }

        /// <summary>
        /// Версия, найденная в тексте сообщения (может быть null).
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Страница темы, на которой находится сообщение.
        /// </summary>
        public int Page { get; set; }
    }
}
