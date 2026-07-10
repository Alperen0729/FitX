using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitX.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AboutPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BlogsPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BlogsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardEmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardWorksHouse = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    BlogsCardTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardButtonText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogsPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoursesPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoursesPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomePages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SlideUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlideTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlideDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlideButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlideButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlideButtonUrl2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlideButtonTitle2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OurFeaturesPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OurFeaturesPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OurTeamPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OurTeamPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TopBarEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TopBarWorkHouse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoginUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisterUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacebookUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TwitterUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstagramUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkedInUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TestimonialPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestimonialPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AboutSections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AboutSectionUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionMissionTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionMissionText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionVisionTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionVisionText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionGoalTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionGoalText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSectionPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AboutSections_AboutPages_AboutPageId",
                        column: x => x.AboutPageId,
                        principalTable: "AboutPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AboutSections_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Banners",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BannerTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Banners_AboutPages_AboutPageId",
                        column: x => x.AboutPageId,
                        principalTable: "AboutPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Banners_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Blogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BlogsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardEmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardWorksHouse = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    BlogsCardTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsCardButtonText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlogsPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blogs_BlogsPages_BlogsPageId",
                        column: x => x.BlogsPageId,
                        principalTable: "BlogsPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Blogs_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HightlightUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HightlightTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HightlightDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoursesPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_CoursesPages_CoursesPageId",
                        column: x => x.CoursesPageId,
                        principalTable: "CoursesPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Courses_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Goals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoalsUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsIcon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsTitle2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsDescription2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsIcon2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoalsImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CoursesPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Goals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Goals_AboutPages_AboutPageId",
                        column: x => x.AboutPageId,
                        principalTable: "AboutPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Goals_CoursesPages_CoursesPageId",
                        column: x => x.CoursesPageId,
                        principalTable: "CoursesPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Goals_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Highlights",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HightlightUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HightlightTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HightlightDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighlightCardButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OurFeaturesPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Highlights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Highlights_AboutPages_AboutPageId",
                        column: x => x.AboutPageId,
                        principalTable: "AboutPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Highlights_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Highlights_OurFeaturesPages_OurFeaturesPageId",
                        column: x => x.OurFeaturesPageId,
                        principalTable: "OurFeaturesPages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OurTrainers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OurTrainerTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerCardImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerCardFacebookUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerCardTwitterUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerCardInstragramUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerCardLinkedInUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerCardName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OurTrainerCardPosition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OurTeamPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OurTrainers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OurTrainers_AboutPages_AboutPageId",
                        column: x => x.AboutPageId,
                        principalTable: "AboutPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OurTrainers_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OurTrainers_OurTeamPages_OurTeamPageId",
                        column: x => x.OurTeamPageId,
                        principalTable: "OurTeamPages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Testimonials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TestimonialTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestimonialCustomerImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestimonialCustomerComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestimonialCustomerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestimonialCustomerPosition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestimonialCustomerRatings = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoursesPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HomePageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TestimonialPageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegisterDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testimonials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Testimonials_CoursesPages_CoursesPageId",
                        column: x => x.CoursesPageId,
                        principalTable: "CoursesPages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Testimonials_HomePages_HomePageId",
                        column: x => x.HomePageId,
                        principalTable: "HomePages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Testimonials_TestimonialPages_TestimonialPageId",
                        column: x => x.TestimonialPageId,
                        principalTable: "TestimonialPages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AboutSections_AboutPageId",
                table: "AboutSections",
                column: "AboutPageId");

            migrationBuilder.CreateIndex(
                name: "IX_AboutSections_HomePageId",
                table: "AboutSections",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_Banners_AboutPageId",
                table: "Banners",
                column: "AboutPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Banners_HomePageId",
                table: "Banners",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_Blogs_BlogsPageId",
                table: "Blogs",
                column: "BlogsPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Blogs_HomePageId",
                table: "Blogs",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CoursesPageId",
                table: "Courses",
                column: "CoursesPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_HomePageId",
                table: "Courses",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_Goals_AboutPageId",
                table: "Goals",
                column: "AboutPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Goals_CoursesPageId",
                table: "Goals",
                column: "CoursesPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Goals_HomePageId",
                table: "Goals",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_Highlights_AboutPageId",
                table: "Highlights",
                column: "AboutPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Highlights_HomePageId",
                table: "Highlights",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_Highlights_OurFeaturesPageId",
                table: "Highlights",
                column: "OurFeaturesPageId");

            migrationBuilder.CreateIndex(
                name: "IX_OurTrainers_AboutPageId",
                table: "OurTrainers",
                column: "AboutPageId");

            migrationBuilder.CreateIndex(
                name: "IX_OurTrainers_HomePageId",
                table: "OurTrainers",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_OurTrainers_OurTeamPageId",
                table: "OurTrainers",
                column: "OurTeamPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Testimonials_CoursesPageId",
                table: "Testimonials",
                column: "CoursesPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Testimonials_HomePageId",
                table: "Testimonials",
                column: "HomePageId");

            migrationBuilder.CreateIndex(
                name: "IX_Testimonials_TestimonialPageId",
                table: "Testimonials",
                column: "TestimonialPageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AboutSections");

            migrationBuilder.DropTable(
                name: "Banners");

            migrationBuilder.DropTable(
                name: "Blogs");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Goals");

            migrationBuilder.DropTable(
                name: "Highlights");

            migrationBuilder.DropTable(
                name: "OurTrainers");

            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropTable(
                name: "Testimonials");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "BlogsPages");

            migrationBuilder.DropTable(
                name: "OurFeaturesPages");

            migrationBuilder.DropTable(
                name: "AboutPages");

            migrationBuilder.DropTable(
                name: "OurTeamPages");

            migrationBuilder.DropTable(
                name: "CoursesPages");

            migrationBuilder.DropTable(
                name: "HomePages");

            migrationBuilder.DropTable(
                name: "TestimonialPages");
        }
    }
}
