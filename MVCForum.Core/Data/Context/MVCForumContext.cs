namespace MvcForum.Core.Data.Context
{
    using System;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;
    using Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Models.Activity;
    using Models.Entities;
    using Models.General;

    public partial class MvcForumContext : DbContext, IMvcForumContext
    {
        public MvcForumContext(DbContextOptions<MvcForumContext> options) : base(options)
        {
            ChangeTracker.LazyLoadingEnabled = true;
        }

        public virtual DbSet<Activity> Activity { get; set; }
        public virtual DbSet<Badge> Badge { get; set; }
        public virtual DbSet<Block> Block { get; set; }
        public virtual DbSet<BadgeTypeTimeLastChecked> BadgeTypeTimeLastChecked { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Section> Section { get; set; }
        public virtual DbSet<CategoryNotification> CategoryNotification { get; set; }
        public virtual DbSet<CategoryPermissionForRole> CategoryPermissionForRole { get; set; }
        public virtual DbSet<Language> Language { get; set; }
        public virtual DbSet<LocaleResourceKey> LocaleResourceKey { get; set; }
        public virtual DbSet<LocaleStringResource> LocaleStringResource { get; set; }
        public virtual DbSet<MembershipRole> MembershipRole { get; set; }
        public virtual DbSet<MembershipUser> MembershipUser { get; set; }
        public virtual DbSet<MembershipUserPoints> MembershipUserPoints { get; set; }
        public virtual DbSet<Permission> Permission { get; set; }
        public virtual DbSet<Poll> Poll { get; set; }
        public virtual DbSet<PollAnswer> PollAnswer { get; set; }
        public virtual DbSet<PollVote> PollVote { get; set; }
        public virtual DbSet<Post> Post { get; set; }
        public virtual DbSet<PrivateMessage> PrivateMessage { get; set; }
        public virtual DbSet<Settings> Setting { get; set; }
        public virtual DbSet<Topic> Topic { get; set; }
        public virtual DbSet<TopicNotification> TopicNotification { get; set; }
        public virtual DbSet<TagNotification> TagNotification { get; set; }
        public virtual DbSet<Vote> Vote { get; set; }
        public virtual DbSet<TopicTag> TopicTag { get; set; }
        public virtual DbSet<BannedEmail> BannedEmail { get; set; }
        public virtual DbSet<BannedWord> BannedWord { get; set; }
        public virtual DbSet<UploadedFile> UploadedFile { get; set; }
        public virtual DbSet<Favourite> Favourite { get; set; }
        public virtual DbSet<GlobalPermissionForRole> GlobalPermissionForRole { get; set; }
        public virtual DbSet<PostEdit> PostEdit { get; set; }
        public virtual DbSet<TopicSlugAlias> TopicSlugAlias { get; set; }

        public override int SaveChanges()
        {
            try
            {
                return base.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(Flatten(ex), ex);
            }
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return SaveChangesAsyncCore(cancellationToken);
        }

        async Task<int> IMvcForumContext.SaveChangesAsync()
        {
            return await SaveChangesAsync(CancellationToken.None);
        }

        private async Task<int> SaveChangesAsyncCore(CancellationToken cancellationToken)
        {
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(Flatten(ex), ex);
            }
        }

        public void RollBack()
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                        entry.State = EntityState.Unchanged;
                        break;
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Unchanged;
                        break;
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("citext");
            ForumModel.Configure(modelBuilder);

            foreach (var entity in modelBuilder.Model.GetEntityTypes().ToList())
            {
                if (entity.ClrType == null
                    || entity.ClrType == typeof(ForumModel.TopicTagJoin)
                    || entity.ClrType == typeof(ForumModel.MembershipUserRoleJoin)
                    || entity.ClrType == typeof(ForumModel.MembershipUserBadgeJoin))
                {
                    continue;
                }
                entity.SetTableName(entity.ClrType.Name);
                foreach (var property in entity.GetProperties())
                {
                    if (property.ClrType == typeof(string))
                    {
                        property.SetColumnType("citext");
                    }
                }
            }

            base.OnModelCreating(modelBuilder);
        }

        private static string Flatten(Exception ex)
        {
            return string.Join("; ", new[] { ex.Message, ex.InnerException?.Message }.Where(x => !string.IsNullOrWhiteSpace(x)));
        }
    }

    public class ForumDesignTimeFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<MvcForumContext>
    {
        public MvcForumContext CreateDbContext(string[] args)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            var options = new DbContextOptionsBuilder<MvcForumContext>();
            options.UseLazyLoadingProxies();
            options.UseNpgsql("Host=localhost;Port=5432;Database=mvcforum;Username=mvcforum;Password=mvcforum");
            return new MvcForumContext(options.Options);
        }
    }
}
