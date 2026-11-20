using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcForum.Core.Data.EfMigrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:citext", ",,");

            migrationBuilder.CreateTable(
                name: "Activity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "citext", nullable: true),
                    Data = table.Column<string>(type: "citext", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Badge",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "citext", nullable: true),
                    Name = table.Column<string>(type: "citext", nullable: true),
                    DisplayName = table.Column<string>(type: "citext", nullable: true),
                    Description = table.Column<string>(type: "citext", nullable: true),
                    Image = table.Column<string>(type: "citext", nullable: true),
                    AwardsPoints = table.Column<int>(type: "integer", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Badge", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BannedEmail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "citext", nullable: true),
                    DateAdded = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BannedEmail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BannedWord",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Word = table.Column<string>(type: "citext", nullable: true),
                    IsStopWord = table.Column<bool>(type: "boolean", nullable: true),
                    DateAdded = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BannedWord", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "citext", nullable: true),
                    LanguageCulture = table.Column<string>(type: "citext", nullable: true),
                    FlagImageFileName = table.Column<string>(type: "citext", nullable: true),
                    RightToLeft = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocaleResourceKey",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "citext", nullable: true),
                    Notes = table.Column<string>(type: "citext", nullable: true),
                    DateAdded = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocaleResourceKey", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MembershipRole",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleName = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipRole", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MembershipUser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserName = table.Column<string>(type: "citext", nullable: true),
                    Password = table.Column<string>(type: "citext", nullable: true),
                    PasswordSalt = table.Column<string>(type: "citext", nullable: true),
                    Email = table.Column<string>(type: "citext", nullable: true),
                    PasswordQuestion = table.Column<string>(type: "citext", nullable: true),
                    PasswordAnswer = table.Column<string>(type: "citext", nullable: true),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    IsLockedOut = table.Column<bool>(type: "boolean", nullable: false),
                    IsBanned = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastPasswordChangedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastLockoutDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastActivityDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FailedPasswordAttemptCount = table.Column<int>(type: "integer", nullable: false),
                    FailedPasswordAnswerAttempt = table.Column<int>(type: "integer", nullable: false),
                    PasswordResetToken = table.Column<string>(type: "citext", nullable: true),
                    PasswordResetTokenCreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Comment = table.Column<string>(type: "citext", nullable: true),
                    Slug = table.Column<string>(type: "citext", nullable: true),
                    Signature = table.Column<string>(type: "citext", nullable: true),
                    Age = table.Column<int>(type: "integer", nullable: true),
                    Location = table.Column<string>(type: "citext", nullable: true),
                    Website = table.Column<string>(type: "citext", nullable: true),
                    Twitter = table.Column<string>(type: "citext", nullable: true),
                    Facebook = table.Column<string>(type: "citext", nullable: true),
                    Avatar = table.Column<string>(type: "citext", nullable: true),
                    FacebookAccessToken = table.Column<string>(type: "citext", nullable: true),
                    FacebookId = table.Column<long>(type: "bigint", nullable: true),
                    TwitterAccessToken = table.Column<string>(type: "citext", nullable: true),
                    TwitterId = table.Column<string>(type: "citext", nullable: true),
                    GoogleAccessToken = table.Column<string>(type: "citext", nullable: true),
                    GoogleId = table.Column<string>(type: "citext", nullable: true),
                    MicrosoftAccessToken = table.Column<string>(type: "citext", nullable: true),
                    MicrosoftId = table.Column<string>(type: "citext", nullable: true),
                    IsExternalAccount = table.Column<bool>(type: "boolean", nullable: true),
                    TwitterShowFeed = table.Column<bool>(type: "boolean", nullable: true),
                    LoginIdExpires = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MiscAccessToken = table.Column<string>(type: "citext", nullable: true),
                    DisableEmailNotifications = table.Column<bool>(type: "boolean", nullable: true),
                    DisablePosting = table.Column<bool>(type: "boolean", nullable: true),
                    DisablePrivateMessages = table.Column<bool>(type: "boolean", nullable: true),
                    DisableFileUploads = table.Column<bool>(type: "boolean", nullable: true),
                    HasAgreedToTermsAndConditions = table.Column<bool>(type: "boolean", nullable: true),
                    IsTrustedUser = table.Column<bool>(type: "boolean", nullable: false),
                    Latitude = table.Column<string>(type: "citext", nullable: true),
                    Longitude = table.Column<string>(type: "citext", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipUser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "citext", nullable: true),
                    IsGlobal = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Section",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "citext", maxLength: 600, nullable: false),
                    Description = table.Column<string>(type: "citext", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Section", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TopicTag",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Tag = table.Column<string>(type: "citext", nullable: true),
                    Slug = table.Column<string>(type: "citext", nullable: true),
                    Description = table.Column<string>(type: "citext", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopicTag", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocaleStringResource",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LocaleResourceKey_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    ResourceValue = table.Column<string>(type: "citext", nullable: true),
                    Language_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocaleStringResource", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocaleStringResource_Language_Language_Id",
                        column: x => x.Language_Id,
                        principalTable: "Language",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LocaleStringResource_LocaleResourceKey_LocaleResourceKey_Id",
                        column: x => x.LocaleResourceKey_Id,
                        principalTable: "LocaleResourceKey",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ForumName = table.Column<string>(type: "citext", nullable: true),
                    ForumUrl = table.Column<string>(type: "citext", nullable: true),
                    PageTitle = table.Column<string>(type: "citext", nullable: true),
                    MetaDesc = table.Column<string>(type: "citext", nullable: true),
                    IsClosed = table.Column<bool>(type: "boolean", nullable: false),
                    EnableRSSFeeds = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayEditedBy = table.Column<bool>(type: "boolean", nullable: false),
                    EnablePostFileAttachments = table.Column<bool>(type: "boolean", nullable: false),
                    EnableMarkAsSolution = table.Column<bool>(type: "boolean", nullable: false),
                    MarkAsSolutionReminderTimeFrame = table.Column<int>(type: "integer", nullable: true),
                    EnableSpamReporting = table.Column<bool>(type: "boolean", nullable: false),
                    EnableMemberReporting = table.Column<bool>(type: "boolean", nullable: false),
                    EnableEmailSubscriptions = table.Column<bool>(type: "boolean", nullable: false),
                    ManuallyAuthoriseNewMembers = table.Column<bool>(type: "boolean", nullable: false),
                    NewMemberEmailConfirmation = table.Column<bool>(type: "boolean", nullable: true),
                    EmailAdminOnNewMemberSignUp = table.Column<bool>(type: "boolean", nullable: false),
                    TopicsPerPage = table.Column<int>(type: "integer", nullable: false),
                    PostsPerPage = table.Column<int>(type: "integer", nullable: false),
                    ActivitiesPerPage = table.Column<int>(type: "integer", nullable: false),
                    EnablePrivateMessages = table.Column<bool>(type: "boolean", nullable: false),
                    MaxPrivateMessagesPerMember = table.Column<int>(type: "integer", nullable: false),
                    PrivateMessageFloodControl = table.Column<int>(type: "integer", nullable: false),
                    EnableSignatures = table.Column<bool>(type: "boolean", nullable: false),
                    EnablePoints = table.Column<bool>(type: "boolean", nullable: false),
                    PointsAllowedForExtendedProfile = table.Column<int>(type: "integer", nullable: true),
                    PointsAllowedToVoteAmount = table.Column<int>(type: "integer", nullable: false),
                    PointsAddedPerPost = table.Column<int>(type: "integer", nullable: false),
                    PointsAddedPostiveVote = table.Column<int>(type: "integer", nullable: false),
                    PointsDeductedNagativeVote = table.Column<int>(type: "integer", nullable: false),
                    PointsAddedForSolution = table.Column<int>(type: "integer", nullable: false),
                    AdminEmailAddress = table.Column<string>(type: "citext", nullable: true),
                    NotificationReplyEmail = table.Column<string>(type: "citext", nullable: true),
                    SMTP = table.Column<string>(type: "citext", nullable: true),
                    SMTPUsername = table.Column<string>(type: "citext", nullable: true),
                    SMTPPassword = table.Column<string>(type: "citext", nullable: true),
                    SMTPPort = table.Column<string>(type: "citext", nullable: true),
                    SMTPEnableSSL = table.Column<bool>(type: "boolean", nullable: true),
                    Theme = table.Column<string>(type: "citext", nullable: true),
                    EnableSocialLogins = table.Column<bool>(type: "boolean", nullable: true),
                    SpamQuestion = table.Column<string>(type: "citext", nullable: true),
                    SpamAnswer = table.Column<string>(type: "citext", nullable: true),
                    EnableAkisment = table.Column<bool>(type: "boolean", nullable: true),
                    AkismentKey = table.Column<string>(type: "citext", nullable: true),
                    CurrentDatabaseVersion = table.Column<string>(type: "citext", nullable: true),
                    EnablePolls = table.Column<bool>(type: "boolean", nullable: true),
                    SuspendRegistration = table.Column<bool>(type: "boolean", nullable: true),
                    CustomHeaderCode = table.Column<string>(type: "citext", nullable: true),
                    CustomFooterCode = table.Column<string>(type: "citext", nullable: true),
                    EnableEmoticons = table.Column<bool>(type: "boolean", nullable: true),
                    DisableDislikeButton = table.Column<bool>(type: "boolean", nullable: false),
                    AgreeToTermsAndConditions = table.Column<bool>(type: "boolean", nullable: true),
                    TermsAndConditions = table.Column<string>(type: "citext", nullable: true),
                    DisableStandardRegistration = table.Column<bool>(type: "boolean", nullable: true),
                    NewMemberStartingRole = table.Column<Guid>(type: "uuid", nullable: false),
                    DefaultLanguage_Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Settings_Language_DefaultLanguage_Id",
                        column: x => x.DefaultLanguage_Id,
                        principalTable: "Language",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Settings_MembershipRole_NewMemberStartingRole",
                        column: x => x.NewMemberStartingRole,
                        principalTable: "MembershipRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BadgeTypeTimeLastChecked",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BadgeType = table.Column<string>(type: "citext", nullable: true),
                    TimeLastChecked = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BadgeTypeTimeLastChecked", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BadgeTypeTimeLastChecked_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Block",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Blocker_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Blocked_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Block", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Block_MembershipUser_Blocked_Id",
                        column: x => x.Blocked_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Block_MembershipUser_Blocker_Id",
                        column: x => x.Blocker_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MembershipUser_Badge",
                columns: table => new
                {
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Badge_Id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipUser_Badge", x => new { x.Badge_Id, x.MembershipUser_Id });
                    table.ForeignKey(
                        name: "FK_MembershipUser_Badge_Badge_Badge_Id",
                        column: x => x.Badge_Id,
                        principalTable: "Badge",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MembershipUser_Badge_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MembershipUserPoints",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    DateAdded = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PointsFor = table.Column<int>(type: "integer", nullable: false),
                    PointsForId = table.Column<Guid>(type: "uuid", nullable: true),
                    Notes = table.Column<string>(type: "citext", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipUserPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MembershipUserPoints_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MembershipUsersInRoles",
                columns: table => new
                {
                    UserIdentifier = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleIdentifier = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipUsersInRoles", x => new { x.RoleIdentifier, x.UserIdentifier });
                    table.ForeignKey(
                        name: "FK_MembershipUsersInRoles_MembershipRole_RoleIdentifier",
                        column: x => x.RoleIdentifier,
                        principalTable: "MembershipRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MembershipUsersInRoles_MembershipUser_UserIdentifier",
                        column: x => x.UserIdentifier,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Poll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IsClosed = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ClosePollAfterDays = table.Column<int>(type: "integer", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Poll", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Poll_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrivateMessage",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DateSent = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Message = table.Column<string>(type: "citext", nullable: true),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    IsSentMessage = table.Column<bool>(type: "boolean", nullable: true),
                    UserTo_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    UserFrom_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrivateMessage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrivateMessage_MembershipUser_UserFrom_Id",
                        column: x => x.UserFrom_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrivateMessage_MembershipUser_UserTo_Id",
                        column: x => x.UserTo_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GlobalPermissionForRole",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Permission_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipRole_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    IsTicked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalPermissionForRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GlobalPermissionForRole_MembershipRole_MembershipRole_Id",
                        column: x => x.MembershipRole_Id,
                        principalTable: "MembershipRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlobalPermissionForRole_Permission_Permission_Id",
                        column: x => x.Permission_Id,
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "citext", nullable: true),
                    Description = table.Column<string>(type: "citext", nullable: true),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    ModerateTopics = table.Column<bool>(type: "boolean", nullable: true),
                    ModeratePosts = table.Column<bool>(type: "boolean", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Slug = table.Column<string>(type: "citext", nullable: true),
                    PageTitle = table.Column<string>(type: "citext", nullable: true),
                    Path = table.Column<string>(type: "citext", nullable: true),
                    MetaDescription = table.Column<string>(type: "citext", nullable: true),
                    Colour = table.Column<string>(type: "citext", nullable: true),
                    Image = table.Column<string>(type: "citext", nullable: true),
                    Category_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Section_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Category_Category_Category_Id",
                        column: x => x.Category_Id,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Category_Section_Section_Id",
                        column: x => x.Section_Id,
                        principalTable: "Section",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TagNotification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TopicTag_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TagNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TagNotification_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TagNotification_TopicTag_TopicTag_Id",
                        column: x => x.TopicTag_Id,
                        principalTable: "TopicTag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PollAnswer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Answer = table.Column<string>(type: "citext", nullable: true),
                    Poll_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PollAnswer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PollAnswer_Poll_Poll_Id",
                        column: x => x.Poll_Id,
                        principalTable: "Poll",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CategoryNotification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Category_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryNotification_Category_Category_Id",
                        column: x => x.Category_Id,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CategoryNotification_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CategoryPermissionForRole",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Permission_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipRole_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Category_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    IsTicked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryPermissionForRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryPermissionForRole_Category_Category_Id",
                        column: x => x.Category_Id,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CategoryPermissionForRole_MembershipRole_MembershipRole_Id",
                        column: x => x.MembershipRole_Id,
                        principalTable: "MembershipRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CategoryPermissionForRole_Permission_Permission_Id",
                        column: x => x.Permission_Id,
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PollVote",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PollAnswer_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PollVote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PollVote_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PollVote_PollAnswer_PollAnswer_Id",
                        column: x => x.PollAnswer_Id,
                        principalTable: "PollAnswer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favourite",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    MemberId = table.Column<Guid>(type: "uuid", nullable: true),
                    PostId = table.Column<Guid>(type: "uuid", nullable: true),
                    TopicId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favourite", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favourite_MembershipUser_MemberId",
                        column: x => x.MemberId,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Post",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PostContent = table.Column<string>(type: "citext", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    VoteCount = table.Column<int>(type: "integer", nullable: false),
                    DateEdited = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsSolution = table.Column<bool>(type: "boolean", nullable: false),
                    IsTopicStarter = table.Column<bool>(type: "boolean", nullable: false),
                    FlaggedAsSpam = table.Column<bool>(type: "boolean", nullable: true),
                    IpAddress = table.Column<string>(type: "citext", nullable: true),
                    Pending = table.Column<bool>(type: "boolean", nullable: true),
                    InReplyTo = table.Column<Guid>(type: "uuid", nullable: true),
                    Topic_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Post", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Post_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PostEdit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DateEdited = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    OriginalPostContent = table.Column<string>(type: "citext", nullable: true),
                    EditedPostContent = table.Column<string>(type: "citext", nullable: true),
                    OriginalPostTitle = table.Column<string>(type: "citext", nullable: true),
                    EditedPostTitle = table.Column<string>(type: "citext", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Post_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostEdit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostEdit_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PostEdit_Post_Post_Id",
                        column: x => x.Post_Id,
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Topic",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "citext", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Solved = table.Column<bool>(type: "boolean", nullable: false),
                    SolvedReminderSent = table.Column<bool>(type: "boolean", nullable: true),
                    Slug = table.Column<string>(type: "citext", nullable: true),
                    Views = table.Column<int>(type: "integer", nullable: false),
                    IsSticky = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    Post_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Category_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Poll_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Pending = table.Column<bool>(type: "boolean", nullable: true),
                    ExtendedDataString = table.Column<string>(type: "citext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Topic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Topic_Category_Category_Id",
                        column: x => x.Category_Id,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Topic_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Topic_Poll_Poll_Id",
                        column: x => x.Poll_Id,
                        principalTable: "Poll",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Topic_Post_Post_Id",
                        column: x => x.Post_Id,
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UploadedFile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Filename = table.Column<string>(type: "citext", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Post_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UploadedFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UploadedFile_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UploadedFile_Post_Post_Id",
                        column: x => x.Post_Id,
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vote",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<int>(type: "integer", nullable: false),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    Post_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    VotedByMembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    DateVoted = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vote_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vote_MembershipUser_VotedByMembershipUser_Id",
                        column: x => x.VotedByMembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vote_Post_Post_Id",
                        column: x => x.Post_Id,
                        principalTable: "Post",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Topic_Tag",
                columns: table => new
                {
                    Topic_Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TopicTag_Id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Topic_Tag", x => new { x.TopicTag_Id, x.Topic_Id });
                    table.ForeignKey(
                        name: "FK_Topic_Tag_TopicTag_TopicTag_Id",
                        column: x => x.TopicTag_Id,
                        principalTable: "TopicTag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Topic_Tag_Topic_Topic_Id",
                        column: x => x.Topic_Id,
                        principalTable: "Topic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TopicNotification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Topic_Id = table.Column<Guid>(type: "uuid", nullable: true),
                    MembershipUser_Id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopicNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TopicNotification_MembershipUser_MembershipUser_Id",
                        column: x => x.MembershipUser_Id,
                        principalTable: "MembershipUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TopicNotification_Topic_Topic_Id",
                        column: x => x.Topic_Id,
                        principalTable: "Topic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BadgeTypeTimeLastChecked_MembershipUser_Id",
                table: "BadgeTypeTimeLastChecked",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Block_Blocked_Id",
                table: "Block",
                column: "Blocked_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Block_Blocker_Id",
                table: "Block",
                column: "Blocker_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Category_Category_Id",
                table: "Category",
                column: "Category_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Category_Section_Id",
                table: "Category",
                column: "Section_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Category_Slug",
                table: "Category",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryNotification_Category_Id",
                table: "CategoryNotification",
                column: "Category_Id");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryNotification_MembershipUser_Id",
                table: "CategoryNotification",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryPermissionForRole_Category_Id",
                table: "CategoryPermissionForRole",
                column: "Category_Id");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryPermissionForRole_MembershipRole_Id",
                table: "CategoryPermissionForRole",
                column: "MembershipRole_Id");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryPermissionForRole_Permission_Id",
                table: "CategoryPermissionForRole",
                column: "Permission_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Favourite_MemberId",
                table: "Favourite",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourite_PostId",
                table: "Favourite",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourite_TopicId",
                table: "Favourite",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalPermissionForRole_MembershipRole_Id",
                table: "GlobalPermissionForRole",
                column: "MembershipRole_Id");

            migrationBuilder.CreateIndex(
                name: "IX_GlobalPermissionForRole_Permission_Id",
                table: "GlobalPermissionForRole",
                column: "Permission_Id");

            migrationBuilder.CreateIndex(
                name: "IX_LocaleStringResource_Language_Id",
                table: "LocaleStringResource",
                column: "Language_Id");

            migrationBuilder.CreateIndex(
                name: "IX_LocaleStringResource_LocaleResourceKey_Id",
                table: "LocaleStringResource",
                column: "LocaleResourceKey_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipUser_Slug",
                table: "MembershipUser",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MembershipUser_UserName",
                table: "MembershipUser",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MembershipUser_Badge_MembershipUser_Id",
                table: "MembershipUser_Badge",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipUserPoints_MembershipUser_Id",
                table: "MembershipUserPoints",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipUsersInRoles_UserIdentifier",
                table: "MembershipUsersInRoles",
                column: "UserIdentifier");

            migrationBuilder.CreateIndex(
                name: "IX_Poll_MembershipUser_Id",
                table: "Poll",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PollAnswer_Poll_Id",
                table: "PollAnswer",
                column: "Poll_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PollVote_MembershipUser_Id",
                table: "PollVote",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PollVote_PollAnswer_Id",
                table: "PollVote",
                column: "PollAnswer_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Post_MembershipUser_Id",
                table: "Post",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Post_Topic_Id",
                table: "Post",
                column: "Topic_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PostEdit_MembershipUser_Id",
                table: "PostEdit",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PostEdit_Post_Id",
                table: "PostEdit",
                column: "Post_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PrivateMessage_UserFrom_Id",
                table: "PrivateMessage",
                column: "UserFrom_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PrivateMessage_UserTo_Id",
                table: "PrivateMessage",
                column: "UserTo_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_DefaultLanguage_Id",
                table: "Settings",
                column: "DefaultLanguage_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Settings_NewMemberStartingRole",
                table: "Settings",
                column: "NewMemberStartingRole",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TagNotification_MembershipUser_Id",
                table: "TagNotification",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TagNotification_TopicTag_Id",
                table: "TagNotification",
                column: "TopicTag_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Topic_Category_Id",
                table: "Topic",
                column: "Category_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Topic_MembershipUser_Id",
                table: "Topic",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Topic_Poll_Id",
                table: "Topic",
                column: "Poll_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Topic_Post_Id",
                table: "Topic",
                column: "Post_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Topic_Slug",
                table: "Topic",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Topic_Tag_Topic_Id",
                table: "Topic_Tag",
                column: "Topic_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TopicNotification_MembershipUser_Id",
                table: "TopicNotification",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TopicNotification_Topic_Id",
                table: "TopicNotification",
                column: "Topic_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Tag_Slug",
                table: "TopicTag",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UploadedFile_MembershipUser_Id",
                table: "UploadedFile",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_UploadedFile_Post_Id",
                table: "UploadedFile",
                column: "Post_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Vote_MembershipUser_Id",
                table: "Vote",
                column: "MembershipUser_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Vote_Post_Id",
                table: "Vote",
                column: "Post_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Vote_VotedByMembershipUser_Id",
                table: "Vote",
                column: "VotedByMembershipUser_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Favourite_Post_PostId",
                table: "Favourite",
                column: "PostId",
                principalTable: "Post",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Favourite_Topic_TopicId",
                table: "Favourite",
                column: "TopicId",
                principalTable: "Topic",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Post_Topic_Topic_Id",
                table: "Post",
                column: "Topic_Id",
                principalTable: "Topic",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Poll_MembershipUser_MembershipUser_Id",
                table: "Poll");

            migrationBuilder.DropForeignKey(
                name: "FK_Post_MembershipUser_MembershipUser_Id",
                table: "Post");

            migrationBuilder.DropForeignKey(
                name: "FK_Topic_MembershipUser_MembershipUser_Id",
                table: "Topic");

            migrationBuilder.DropForeignKey(
                name: "FK_Category_Section_Section_Id",
                table: "Category");

            migrationBuilder.DropForeignKey(
                name: "FK_Topic_Category_Category_Id",
                table: "Topic");

            migrationBuilder.DropForeignKey(
                name: "FK_Topic_Post_Post_Id",
                table: "Topic");

            migrationBuilder.DropTable(
                name: "Activity");

            migrationBuilder.DropTable(
                name: "BadgeTypeTimeLastChecked");

            migrationBuilder.DropTable(
                name: "BannedEmail");

            migrationBuilder.DropTable(
                name: "BannedWord");

            migrationBuilder.DropTable(
                name: "Block");

            migrationBuilder.DropTable(
                name: "CategoryNotification");

            migrationBuilder.DropTable(
                name: "CategoryPermissionForRole");

            migrationBuilder.DropTable(
                name: "Favourite");

            migrationBuilder.DropTable(
                name: "GlobalPermissionForRole");

            migrationBuilder.DropTable(
                name: "LocaleStringResource");

            migrationBuilder.DropTable(
                name: "MembershipUser_Badge");

            migrationBuilder.DropTable(
                name: "MembershipUserPoints");

            migrationBuilder.DropTable(
                name: "MembershipUsersInRoles");

            migrationBuilder.DropTable(
                name: "PollVote");

            migrationBuilder.DropTable(
                name: "PostEdit");

            migrationBuilder.DropTable(
                name: "PrivateMessage");

            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropTable(
                name: "TagNotification");

            migrationBuilder.DropTable(
                name: "Topic_Tag");

            migrationBuilder.DropTable(
                name: "TopicNotification");

            migrationBuilder.DropTable(
                name: "UploadedFile");

            migrationBuilder.DropTable(
                name: "Vote");

            migrationBuilder.DropTable(
                name: "Permission");

            migrationBuilder.DropTable(
                name: "LocaleResourceKey");

            migrationBuilder.DropTable(
                name: "Badge");

            migrationBuilder.DropTable(
                name: "PollAnswer");

            migrationBuilder.DropTable(
                name: "Language");

            migrationBuilder.DropTable(
                name: "MembershipRole");

            migrationBuilder.DropTable(
                name: "TopicTag");

            migrationBuilder.DropTable(
                name: "MembershipUser");

            migrationBuilder.DropTable(
                name: "Section");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Post");

            migrationBuilder.DropTable(
                name: "Topic");

            migrationBuilder.DropTable(
                name: "Poll");
        }
    }
}
