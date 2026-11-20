namespace MvcForum.Core.Models.Entities
{
    using System;
    using Interfaces;
    using Utilities;

    public partial class Block : IBaseEntity
    {
        public Block()
        {
            Id = GuidComb.GenerateComb();
        }

        public Guid Id { get; set; }
        public virtual MembershipUser Blocker { get; set; }
        public virtual MembershipUser Blocked { get; set; }
        public DateTime Date { get; set; }
    }
}