namespace MvcForum.Core.Data.Context
{
    using Microsoft.EntityFrameworkCore;
    using Models.Activity;
    using Models.Entities;
    using Models.General;

    public static class ForumModel
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().Ignore(x => x.Level);
            modelBuilder.Entity<Badge>().Ignore(x => x.Milestone);

            modelBuilder.Entity<MembershipUser>().HasIndex(x => x.UserName).IsUnique().HasDatabaseName("IX_MembershipUser_UserName");
            modelBuilder.Entity<MembershipUser>().HasIndex(x => x.Slug).IsUnique().HasDatabaseName("IX_MembershipUser_Slug");
            modelBuilder.Entity<Topic>().HasIndex(x => x.Slug).IsUnique().HasDatabaseName("IX_Topic_Slug");
            modelBuilder.Entity<TopicSlugAlias>().HasIndex(x => x.Slug).IsUnique().HasDatabaseName("IX_TopicSlugAlias_Slug");

            // Порядковый номер сообщения для коротких ссылок
            modelBuilder.HasSequence<long>("Post_Number_seq").StartsAt(1);
            modelBuilder.Entity<Post>().Property(x => x.Number).HasDefaultValueSql("nextval('\"Post_Number_seq\"')").ValueGeneratedOnAdd();
            modelBuilder.Entity<Post>().HasIndex(x => x.Number).IsUnique().HasDatabaseName("IX_Post_Number");
            modelBuilder.Entity<Category>().HasIndex(x => x.Slug).IsUnique().HasDatabaseName("IX_Category_Slug");
            modelBuilder.Entity<TopicTag>().HasIndex(x => x.Slug).IsUnique().HasDatabaseName("IX_Tag_Slug");

            Restrict(modelBuilder.Entity<Topic>().HasOne(t => t.Category).WithMany(c => c.Topics).HasForeignKey("Category_Id"));
            Restrict(modelBuilder.Entity<Topic>().HasOne(t => t.User).WithMany(u => u.Topics).HasForeignKey("MembershipUser_Id"));
            modelBuilder.Entity<Topic>().HasOne(t => t.LastPost).WithOne().HasForeignKey<Topic>("Post_Id").OnDelete(DeleteBehavior.Restrict).IsRequired(false);
            modelBuilder.Entity<Topic>().HasOne(t => t.Poll).WithOne().HasForeignKey<Topic>("Poll_Id").OnDelete(DeleteBehavior.Restrict).IsRequired(false);
            Restrict(modelBuilder.Entity<Topic>().HasMany(t => t.Posts).WithOne(p => p.Topic).HasForeignKey("Topic_Id"));
            Restrict(modelBuilder.Entity<Topic>().HasMany(t => t.TopicNotifications).WithOne(n => n.Topic).HasForeignKey("Topic_Id"));
            Restrict(modelBuilder.Entity<TopicSlugAlias>().HasOne(x => x.Topic).WithMany().HasForeignKey("Topic_Id"));

            modelBuilder.Entity<Topic>()
                .HasMany(t => t.Tags)
                .WithMany(t => t.Topics)
                .UsingEntity<TopicTagJoin>(
                    "Topic_Tag",
                    right => right.HasOne<TopicTag>().WithMany().HasForeignKey(join => join.TopicTag_Id),
                    left => left.HasOne<Topic>().WithMany().HasForeignKey(join => join.Topic_Id));

            Restrict(modelBuilder.Entity<Post>().HasOne(p => p.User).WithMany(u => u.Posts).HasForeignKey("MembershipUser_Id"));
            Restrict(modelBuilder.Entity<Post>().HasMany(p => p.Votes).WithOne(v => v.Post).HasForeignKey("Post_Id"));
            Restrict(modelBuilder.Entity<Post>().HasMany(p => p.PostEdits).WithOne(e => e.Post).HasForeignKey("Post_Id"));
            modelBuilder.Entity<UploadedFile>().HasOne(f => f.Post).WithMany(p => p.Files).HasForeignKey("Post_Id").OnDelete(DeleteBehavior.Restrict).IsRequired(false);
            Restrict(modelBuilder.Entity<UploadedFile>().HasOne(f => f.MembershipUser).WithMany(u => u.UploadedFiles).HasForeignKey("MembershipUser_Id"));

            Restrict(modelBuilder.Entity<Vote>().HasOne(v => v.User).WithMany(u => u.Votes).HasForeignKey("MembershipUser_Id"));
            modelBuilder.Entity<Vote>().HasOne(v => v.VotedByMembershipUser).WithMany(u => u.VotesGiven).HasForeignKey("VotedByMembershipUser_Id").OnDelete(DeleteBehavior.Restrict).IsRequired(false);

            Restrict(modelBuilder.Entity<TopicNotification>().HasOne(n => n.User).WithMany(u => u.TopicNotifications).HasForeignKey("MembershipUser_Id"));
            Restrict(modelBuilder.Entity<CategoryNotification>().HasOne(n => n.Category).WithMany(c => c.CategoryNotifications).HasForeignKey("Category_Id"));
            Restrict(modelBuilder.Entity<CategoryNotification>().HasOne(n => n.User).WithMany(u => u.CategoryNotifications).HasForeignKey("MembershipUser_Id"));
            Restrict(modelBuilder.Entity<TagNotification>().HasOne(n => n.Tag).WithMany(t => t.Notifications).HasForeignKey("TopicTag_Id"));
            Restrict(modelBuilder.Entity<TagNotification>().HasOne(n => n.User).WithMany(u => u.TagNotifications).HasForeignKey("MembershipUser_Id"));

            Restrict(modelBuilder.Entity<Poll>().HasOne(p => p.User).WithMany(u => u.Polls).HasForeignKey("MembershipUser_Id"));
            Restrict(modelBuilder.Entity<Poll>().HasMany(p => p.PollAnswers).WithOne(a => a.Poll).HasForeignKey("Poll_Id"));
            Restrict(modelBuilder.Entity<PollAnswer>().HasMany(a => a.PollVotes).WithOne(v => v.PollAnswer).HasForeignKey("PollAnswer_Id"));
            Restrict(modelBuilder.Entity<PollVote>().HasOne(v => v.User).WithMany(u => u.PollVotes).HasForeignKey("MembershipUser_Id"));

            Restrict(modelBuilder.Entity<MembershipUserPoints>().HasOne(p => p.User).WithMany(u => u.Points).HasForeignKey("MembershipUser_Id"));
            Restrict(modelBuilder.Entity<PrivateMessage>().HasOne(m => m.UserTo).WithMany(u => u.PrivateMessagesReceived).HasForeignKey("UserTo_Id"));
            Restrict(modelBuilder.Entity<PrivateMessage>().HasOne(m => m.UserFrom).WithMany(u => u.PrivateMessagesSent).HasForeignKey("UserFrom_Id"));
            Restrict(modelBuilder.Entity<BadgeTypeTimeLastChecked>().HasOne(b => b.User).WithMany(u => u.BadgeTypesTimeLastChecked).HasForeignKey("MembershipUser_Id"));
            Restrict(modelBuilder.Entity<PostEdit>().HasOne(e => e.EditedBy).WithMany(u => u.PostEdits).HasForeignKey("MembershipUser_Id"));

            Restrict(modelBuilder.Entity<Favourite>().HasOne(f => f.Post).WithMany(p => p.Favourites).HasForeignKey("PostId"));
            Restrict(modelBuilder.Entity<Favourite>().HasOne(f => f.Member).WithMany(u => u.Favourites).HasForeignKey("MemberId"));
            Restrict(modelBuilder.Entity<Favourite>().HasOne(f => f.Topic).WithMany(t => t.Favourites).HasForeignKey("TopicId"));

            Restrict(modelBuilder.Entity<Block>().HasOne(b => b.Blocker).WithMany(u => u.BlockedUsers).HasForeignKey("Blocker_Id"));
            Restrict(modelBuilder.Entity<Block>().HasOne(b => b.Blocked).WithMany(u => u.BlockedByOtherUsers).HasForeignKey("Blocked_Id"));

            modelBuilder.Entity<Category>().HasOne(c => c.ParentCategory).WithMany().HasForeignKey("Category_Id").OnDelete(DeleteBehavior.Restrict).IsRequired(false);
            modelBuilder.Entity<Category>().HasOne(c => c.Section).WithMany(s => s.Categories).HasForeignKey("Section_Id").OnDelete(DeleteBehavior.Restrict).IsRequired(false);

            Restrict(modelBuilder.Entity<CategoryPermissionForRole>().HasOne(x => x.Category).WithMany(c => c.CategoryPermissionForRoles).HasForeignKey("Category_Id"));
            Restrict(modelBuilder.Entity<CategoryPermissionForRole>().HasOne(x => x.Permission).WithMany(p => p.CategoryPermissionForRoles).HasForeignKey("Permission_Id"));
            Restrict(modelBuilder.Entity<CategoryPermissionForRole>().HasOne(x => x.MembershipRole).WithMany(r => r.CategoryPermissionForRoles).HasForeignKey("MembershipRole_Id"));
            Restrict(modelBuilder.Entity<GlobalPermissionForRole>().HasOne(x => x.Permission).WithMany(p => p.GlobalPermissionForRoles).HasForeignKey("Permission_Id"));
            Restrict(modelBuilder.Entity<GlobalPermissionForRole>().HasOne(x => x.MembershipRole).WithMany(r => r.GlobalPermissionForRole).HasForeignKey("MembershipRole_Id"));

            Restrict(modelBuilder.Entity<Language>().HasMany(l => l.LocaleStringResources).WithOne(s => s.Language).HasForeignKey("Language_Id"));
            Restrict(modelBuilder.Entity<LocaleResourceKey>().HasMany(k => k.LocaleStringResources).WithOne(s => s.LocaleResourceKey).HasForeignKey("LocaleResourceKey_Id"));

            modelBuilder.Entity<Settings>().HasOne(s => s.NewMemberStartingRole).WithOne(r => r.Settings).HasForeignKey<Settings>("NewMemberStartingRoleId").IsRequired();
            modelBuilder.Entity<Settings>().Property<System.Guid>("NewMemberStartingRoleId").HasColumnName("NewMemberStartingRole");
            modelBuilder.Entity<Settings>().HasOne(s => s.DefaultLanguage).WithOne().HasForeignKey<Settings>("DefaultLanguage_Id").IsRequired();

            modelBuilder.Entity<MembershipUser>()
                .HasMany(u => u.Roles)
                .WithMany(r => r.Users)
                .UsingEntity<MembershipUserRoleJoin>(
                    "MembershipUsersInRoles",
                    right => right.HasOne<MembershipRole>().WithMany().HasForeignKey(join => join.RoleIdentifier),
                    left => left.HasOne<MembershipUser>().WithMany().HasForeignKey(join => join.UserIdentifier));

            modelBuilder.Entity<MembershipUser>()
                .HasMany(u => u.Badges)
                .WithMany(b => b.Users)
                .UsingEntity<MembershipUserBadgeJoin>(
                    "MembershipUser_Badge",
                    right => right.HasOne<Badge>().WithMany().HasForeignKey(join => join.Badge_Id),
                    left => left.HasOne<MembershipUser>().WithMany().HasForeignKey(join => join.MembershipUser_Id));
        }

        public class TopicTagJoin
        {
            public System.Guid Topic_Id { get; set; }
            public System.Guid TopicTag_Id { get; set; }
        }

        public class MembershipUserRoleJoin
        {
            public System.Guid UserIdentifier { get; set; }
            public System.Guid RoleIdentifier { get; set; }
        }

        public class MembershipUserBadgeJoin
        {
            public System.Guid MembershipUser_Id { get; set; }
            public System.Guid Badge_Id { get; set; }
        }

        private static void Restrict<TRelated, TEntity>(Microsoft.EntityFrameworkCore.Metadata.Builders.ReferenceCollectionBuilder<TRelated, TEntity> builder)
            where TEntity : class
            where TRelated : class
        {
            builder.OnDelete(DeleteBehavior.Restrict);
        }
    }
}
