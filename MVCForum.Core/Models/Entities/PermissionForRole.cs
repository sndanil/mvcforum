namespace MvcForum.Core.Models.Entities
{
    public partial class PermissionForRole
    {
        public virtual Permission Permission { get; set; }
        public virtual MembershipRole MembershipRole { get; set; }
        public virtual Category Category { get; set; }
        public bool IsTicked { get; set; }
    }
}
