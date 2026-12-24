using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccess.Migrations.Ms
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DefectDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDefect = table.Column<bool>(type: "bit", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    Section = table.Column<int>(type: "int", nullable: false),
                    ColorCode = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefectDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GroupClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    ClaimId = table.Column<int>(type: "int", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeStamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Exception = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Machines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MachineType = table.Column<int>(type: "int", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Machines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobileLogins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ExternalUserId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Code = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSend = table.Column<bool>(type: "bit", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileLogins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperationClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FabricType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Translates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LangId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimId = table.Column<int>(type: "int", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitizenId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobilePhones = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    RecordDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UpdateContactDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QualityControls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Section = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    WashingMachineId = table.Column<int>(type: "int", nullable: false),
                    DryingMachineId = table.Column<int>(type: "int", nullable: false),
                    SqueezingMachineId = table.Column<int>(type: "int", nullable: false),
                    MachinistUserId = table.Column<int>(type: "int", nullable: false),
                    SectionManagerUserId = table.Column<int>(type: "int", nullable: false),
                    TotalProductCount = table.Column<int>(type: "int", nullable: false),
                    TarpaulinNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Shift = table.Column<int>(type: "int", nullable: false),
                    DurationSeconds = table.Column<int>(type: "int", nullable: true),
                    Evaluation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FinishType = table.Column<int>(type: "int", nullable: true),
                    Result = table.Column<int>(type: "int", nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityControls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityControls_Machines_DryingMachineId",
                        column: x => x.DryingMachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityControls_Machines_SqueezingMachineId",
                        column: x => x.SqueezingMachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityControls_Machines_WashingMachineId",
                        column: x => x.WashingMachineId,
                        principalTable: "Machines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityControls_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityControls_Users_MachinistUserId",
                        column: x => x.MachinistUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityControls_Users_SectionManagerUserId",
                        column: x => x.SectionManagerUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityControlDefects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QualityControlId = table.Column<int>(type: "int", nullable: false),
                    DefectDefinitionId = table.Column<int>(type: "int", nullable: false),
                    IsDefect = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityControlDefects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityControlDefects_DefectDefinitions_DefectDefinitionId",
                        column: x => x.DefectDefinitionId,
                        principalTable: "DefectDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityControlDefects_QualityControls_QualityControlId",
                        column: x => x.QualityControlId,
                        principalTable: "QualityControls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "GroupName", "IsDeleted", "LastUpdatedDate", "LastUpdatedUserId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Machinist", false, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true },
                    { 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Section Manager", false, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true }
                });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LastUpdatedDate", "LastUpdatedUserId", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "tr-TR", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Türkçe", true },
                    { 2, "en-US", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "English", true }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 200, "OrderDefinition", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Definition" },
                    { 199, "OrderDefinition", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Tanımlama" },
                    { 198, "No", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "No" },
                    { 197, "No", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Hayır" },
                    { 196, "Yes", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yes" },
                    { 195, "Yes", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Evet" },
                    { 194, "RecordNotFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Record not found!" },
                    { 192, "UnexpectedError", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "An unexpected error occurred!" },
                    { 201, "OrderNumber", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Numarası" },
                    { 191, "UnexpectedError", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Beklenmeyen bir hata oluştu!" },
                    { 190, "PreviousPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Previous Page" },
                    { 189, "PreviousPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Önceki Sayfa" },
                    { 188, "NextPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Next Page" },
                    { 187, "NextPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sonraki Sayfa" },
                    { 193, "RecordNotFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kayıt bulunamadı!" },
                    { 202, "OrderNumber", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Number" },
                    { 204, "ModelName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Model Name" },
                    { 186, "ItemsPerPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Items per page:" },
                    { 219, "DefectDefinition", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Hata Tanımlama" },
                    { 218, "Squeezing", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Squeezing" },
                    { 217, "Squeezing", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sıkma" },
                    { 216, "Drying", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Drying" },
                    { 215, "Drying", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kurutma" },
                    { 214, "Washing", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Washing" },
                    { 213, "Washing", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yıkama" },
                    { 212, "MachineType", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Machine Type" },
                    { 211, "MachineType", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Makine Cinsi" },
                    { 210, "MachineName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Machine Name" },
                    { 209, "MachineName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Makine Adı" },
                    { 208, "MachineDefinition", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Machine Definition" },
                    { 207, "MachineDefinition", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Makine Tanımlama" },
                    { 206, "FabricType", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Fabric Type" },
                    { 205, "FabricType", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Kumaş Cinsi" },
                    { 203, "ModelName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Model Adı" },
                    { 185, "ItemsPerPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sayfa başına kayıt:" },
                    { 183, "UserForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kullanıcı Formu" },
                    { 220, "DefectDefinition", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Defect Definition" },
                    { 163, "Type", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tip" }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 162, "Status", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Status" },
                    { 161, "Status", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Durum" },
                    { 160, "User", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "User" },
                    { 159, "User", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kullanıcı" },
                    { 158, "Logs", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Logs" },
                    { 164, "Type", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Type" },
                    { 157, "Logs", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Loglar" },
                    { 155, "Logout", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Çıkış" },
                    { 154, "Help", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Help" },
                    { 153, "Help", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yardım" },
                    { 152, "Claims", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Claims" },
                    { 151, "Claims", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yetkiler" },
                    { 150, "UnselectAll", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Unselect All" },
                    { 156, "Logout", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Logout" },
                    { 165, "Level", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Seviye" },
                    { 166, "Level", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Level" },
                    { 167, "TimeStamp", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tarih" },
                    { 182, "TranslateForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Translate Form" },
                    { 181, "TranslateForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Çeviri Formu" },
                    { 180, "OperationClaimForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Operation Claim Form" },
                    { 179, "OperationClaimForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yetki Formu" },
                    { 178, "LanguageForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Language Form" },
                    { 177, "LanguageForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Dil Formu" },
                    { 176, "GroupClaims", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Group Claims" },
                    { 175, "GroupClaims", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Grubun Yetkileri" },
                    { 174, "GroupUsers", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Group Users" },
                    { 173, "GroupUsers", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Gruptaki Kullanıcılar" },
                    { 172, "GroupForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Group Form" },
                    { 171, "GroupForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Grup Formu" },
                    { 170, "ExceptionMessage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Exception Message" },
                    { 169, "ExceptionMessage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Hata Mesajı" },
                    { 168, "TimeStamp", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Time Stamp" },
                    { 184, "UserForm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "User Form" },
                    { 221, "DefectName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Hata Adı" },
                    { 223, "IsDefect", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Hata mı?" },
                    { 149, "UnselectAll", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Seçimi Kaldır" },
                    { 275, "Percent", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yüzde" },
                    { 274, "Count", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Count" },
                    { 273, "Count", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Adet" },
                    { 272, "DefectiveProductCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Defective Product Count" },
                    { 271, "DefectiveProductCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Hatalı Ürün Adet" },
                    { 270, "ControlledProductCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Controlled Product Count" }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 276, "Percent", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Percent" },
                    { 269, "ControlledProductCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kontrol Edilen Ürün Adet" },
                    { 267, "StartControl", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kontrole Başla" },
                    { 266, "InvalidNumber", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Please enter a valid number!" },
                    { 265, "InvalidNumber", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Lütfen geçerli bir sayı girin!" },
                    { 264, "SelectFromList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Please select from the list!" },
                    { 263, "SelectFromList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Lütfen listeden seçim yapın!" },
                    { 262, "Night", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Night" },
                    { 268, "StartControl", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Start Control" },
                    { 277, "TotalDefect", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Toplam Hata" },
                    { 278, "TotalDefect", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Total Defect" },
                    { 279, "SectionManagerEvaluation", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bölüm Sorumlusu Değerlendirme" },
                    { 294, "TotalProductCountExceeded", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Controlled count can not exceed the total product count!" },
                    { 293, "TotalProductCountExceeded", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kontrol edilen adet toplam ürün adetini geçemez!" },
                    { 292, "StayOnThisPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Stay On This Page" },
                    { 291, "StayOnThisPage", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bu Sayfada Kal" },
                    { 290, "BackToHome", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Back To Home" },
                    { 289, "BackToHome", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Anasayfaya Dön" },
                    { 288, "SaveSuccessful", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Saved Successfully" },
                    { 287, "SaveSuccessful", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kayıt Başarılı" },
                    { 286, "Ship", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Ship" },
                    { 285, "Ship", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sevk Et" },
                    { 284, "SendToRepair", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Send To Repair" },
                    { 283, "SendToRepair", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tamire Gönder" },
                    { 282, "SendToCompletionControl", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Send To Completion Control" },
                    { 281, "SendToCompletionControl", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tamamlama Kontrole Gönder" },
                    { 280, "SectionManagerEvaluation", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Section Manager Evaluation" },
                    { 261, "Night", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Gece" },
                    { 260, "Day", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Day" },
                    { 259, "Day", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Gündüz" },
                    { 258, "Shift", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Shift" },
                    { 238, "Neutral", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Neutral" },
                    { 237, "Neutral", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Nötr" },
                    { 236, "EFlow", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "E-Flow" },
                    { 235, "EFlow", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "E-Flow" },
                    { 234, "Random", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Random" },
                    { 233, "Random", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Random" },
                    { 232, "Ground", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Ground" },
                    { 231, "Ground", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Zemin" },
                    { 230, "ColorCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Color Code" },
                    { 229, "ColorCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Renk Kodu" },
                    { 228, "Section", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Section" }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 227, "Section", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bölüm" },
                    { 226, "OrderIndex", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order Index" },
                    { 225, "OrderIndex", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sıra Numarası" },
                    { 224, "IsDefect", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Is Defect?" },
                    { 239, "QualityControl", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kalite Kontrol" },
                    { 222, "DefectName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Defect Name" },
                    { 240, "QualityControl", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Quality Control" },
                    { 242, "Order", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order" },
                    { 257, "Shift", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Vardiya" },
                    { 256, "TarpaulinNumber", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tarpaulin Number" },
                    { 255, "TarpaulinNumber", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Branda Numarası" },
                    { 254, "TotalProductCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Total Product Count" },
                    { 253, "TotalProductCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Toplam Ürün Adet" },
                    { 252, "SectionManager", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Section Manager Name" },
                    { 251, "SectionManager", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bölüm Sorumlusu Adı" },
                    { 250, "Machinist", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Machinist Name" },
                    { 249, "Machinist", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Makineci Adı" },
                    { 248, "SqueezingMachine", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Squeezing Machine" },
                    { 247, "SqueezingMachine", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sıkma Makinesi" },
                    { 246, "DryingMachine", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Drying Machine" },
                    { 245, "DryingMachine", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kurutma Makinesi" },
                    { 244, "WashingMachine", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Washing Machine" },
                    { 243, "WashingMachine", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yıkama Makinesi" },
                    { 241, "Order", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Order" },
                    { 148, "SelectAll", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Select All" },
                    { 146, "Cancel", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Cancel" },
                    { 295, "MinimumControlCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kontrol edilen adet toplam ürün adetinin %10'undan az olamaz!" },
                    { 51, "SuccessfulLogin", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sisteme giriş başarılı." },
                    { 50, "PasswordError", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Credentials Failed to Authenticate, Username and / or password incorrect." },
                    { 49, "PasswordError", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kimlik Bilgileri Doğrulanamadı, Kullanıcı adı ve/veya parola hatalı." },
                    { 48, "UserNotFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Credentials Could Not Verify. Please use the New Registration Screen." },
                    { 47, "UserNotFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kimlik Bilgileri Doğrulanamadı. Lütfen Yeni Kayıt Ekranını kullanın." },
                    { 46, "AuthorizationsDenied", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "It has been detected that you are trying to enter an area that you do not have authorization." },
                    { 52, "SuccessfulLogin", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Login to the system is successful." },
                    { 45, "AuthorizationsDenied", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yetkiniz olmayan bir alana girmeye çalıştığınız tespit edildi." },
                    { 43, "VerifyCid", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kimlik No Doğrulandı." },
                    { 42, "CouldNotBeVerifyCid", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Could not be verify Citizen Id" },
                    { 41, "CouldNotBeVerifyCid", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kimlik No Doğrulanamadı." },
                    { 40, "StringLengthMustBeGreaterThanThree", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Please Enter A Phrase Of At Least 3 Characters." },
                    { 39, "StringLengthMustBeGreaterThanThree", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Lütfen En Az 3 Karakterden Oluşan Bir İfade Girin." },
                    { 38, "OperationClaimExists", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "This operation permit already exists." },
                    { 44, "VerifyCid", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Verify Citizen Id" }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 53, "SendMobileCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Lütfen Size SMS Olarak Gönderilen Kodu Girin!" },
                    { 54, "SendMobileCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Please Enter The Code Sent To You By SMS!" },
                    { 55, "NameAlreadyExist", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Oluşturmaya Çalıştığınız Nesne Zaten Var." },
                    { 70, "PasswordDigit", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "It Must Contain At Least 1 Digit!" },
                    { 69, "PasswordDigit", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "En Az 1 Rakam İçermelidir!" },
                    { 68, "PasswordLowercaseLetter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Must Contain At Least 1 Lowercase Letter!" },
                    { 67, "PasswordLowercaseLetter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "En Az 1 Küçük Harf İçermelidir!" },
                    { 66, "PasswordUppercaseLetter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Must Contain At Least 1 Capital Letter!" },
                    { 65, "PasswordUppercaseLetter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "En Az 1 Büyük Harf İçermelidir!" },
                    { 64, "PasswordLength", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Must be at least 8 characters long! " },
                    { 63, "PasswordLength", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Minimum 8 Karakter Uzunluğunda Olmalıdır!" },
                    { 62, "PasswordEmpty", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Password can not be empty!" },
                    { 61, "PasswordEmpty", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Parola boş olamaz!" },
                    { 60, "CID", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Citizenship Number" },
                    { 59, "CID", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Vatandaşlık No" },
                    { 58, "WrongCID", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Citizenship Number Not Found In Our System. Please Create New Registration!" },
                    { 57, "WrongCID", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Vatandaşlık No Sistemimizde Bulunamadı. Lütfen Yeni Kayıt Oluşturun!" },
                    { 56, "NameAlreadyExist", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "The Object You Are Trying To Create Already Exists." },
                    { 37, "OperationClaimExists", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bu operasyon izni zaten mevcut." },
                    { 71, "PasswordSpecialCharacter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "En Az 1 Simge İçermelidir!" },
                    { 36, "Deleted", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Successfully Deleted." },
                    { 34, "Updated", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Successfully Updated." },
                    { 14, "Update", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Update" },
                    { 13, "Password", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Password" },
                    { 12, "Email", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Email" },
                    { 11, "Login", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Login" },
                    { 10, "Groups", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Gruplar" },
                    { 9, "Users", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kullanıcılar" },
                    { 15, "Delete", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Delete" },
                    { 8, "Create", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yeni" },
                    { 6, "UsersGroups", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kullanıcının Grupları" },
                    { 5, "Delete", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Sil" },
                    { 4, "Update", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Güncelle" },
                    { 3, "Password", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Parola" },
                    { 2, "Email", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "E posta" },
                    { 1, "Login", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Giriş" },
                    { 7, "UsersClaims", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kullanıcının Yetkileri" },
                    { 16, "UsersGroups", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "User's Groups" },
                    { 17, "UsersClaims", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "User's Claims" },
                    { 18, "Create", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Create" },
                    { 33, "Updated", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Başarıyla Güncellendi." },
                    { 32, "Added", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Successfully Added." }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 31, "Added", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Başarıyla Eklendi." },
                    { 30, "AppMenu", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Application" },
                    { 29, "AppMenu", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Uygulama" },
                    { 28, "Management", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Management" },
                    { 27, "Management", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yönetim" },
                    { 26, "TranslateWords", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Translate Words" },
                    { 25, "TranslateWords", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Dil Çevirileri" },
                    { 24, "Languages", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Languages" },
                    { 23, "Languages", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Diller" },
                    { 22, "OperationClaim", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Operation Claim" },
                    { 21, "OperationClaim", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Operasyon Yetkileri" },
                    { 20, "Groups", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Groups" },
                    { 19, "Users", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Users" },
                    { 35, "Deleted", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Başarıyla Silindi." },
                    { 72, "PasswordSpecialCharacter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Must Contain At Least 1 Symbol!" },
                    { 73, "SendPassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yeni Parolanız E-Posta Adresinize Gönderildi." },
                    { 74, "SendPassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Your new password has been sent to your e-mail address." },
                    { 126, "Add", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Add" },
                    { 125, "Add", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Ekle" },
                    { 124, "GrupPermissions", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Group Permissions" },
                    { 123, "GrupPermissions", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Grup Yetkileri" },
                    { 122, "GroupList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Group List" },
                    { 121, "GroupList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Grup Listesi" },
                    { 127, "UserList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kullanıcı Listesi" },
                    { 120, "Permissions", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Permissions" },
                    { 118, "Required", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "This field is required!" },
                    { 117, "Required", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bu alan zorunludur!" },
                    { 116, "NoRecordsFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "No Records Found" },
                    { 115, "NoRecordsFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kayıt Bulunamadı" },
                    { 114, "MobilePhones", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Mobile Phone" },
                    { 113, "MobilePhones", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Cep Telefonu" },
                    { 119, "Permissions", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "İzinler" },
                    { 128, "UserList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "User List" },
                    { 129, "OperationClaimList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yetki Listesi" },
                    { 130, "OperationClaimList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Operation Claim List" },
                    { 145, "Cancel", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "İptal" },
                    { 144, "Ok", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "OK" },
                    { 143, "Ok", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tamam" },
                    { 142, "Id", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Id" },
                    { 141, "Id", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Id" },
                    { 140, "Filter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Filter" },
                    { 139, "Filter", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Filtrele" }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 138, "DeleteConfirm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Are you sure?" },
                    { 137, "DeleteConfirm", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Emin misiniz?" },
                    { 136, "LogList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Log List" },
                    { 135, "LogList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "İşlem Kütüğü" },
                    { 134, "TranslateList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Translate List" },
                    { 133, "TranslateList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Dil Çeviri Listesi" },
                    { 132, "LanguageList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Language List" },
                    { 131, "LanguageList", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Dil Listesi" },
                    { 112, "Name", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Name" },
                    { 111, "Name", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Adı" },
                    { 110, "LangCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Lang Code" },
                    { 109, "LangCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Dil Kodu" },
                    { 89, "Save", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kaydet" },
                    { 88, "ChangePassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Change Password" },
                    { 87, "ChangePassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Parola Değiştir" },
                    { 86, "NewPassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "New Password:" },
                    { 85, "NewPassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Yeni Parola:" },
                    { 84, "Unknown", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Unknown!" },
                    { 83, "Unknown", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bilinmiyor!" },
                    { 82, "TokenProviderException", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Token Provider cannot be empty!" },
                    { 81, "TokenProviderException", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Token Provider boş olamaz!" },
                    { 80, "TrueButCellPhone", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "The information is correct. Cell phone is required." },
                    { 79, "TrueButCellPhone", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Bilgiler doğru. Cep telefonu gerekiyor." },
                    { 78, "SmsServiceNotFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Unable to Reach SMS Service." },
                    { 77, "SmsServiceNotFound", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "SMS Servisine Ulaşılamıyor." },
                    { 76, "InvalidCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "You Entered An Invalid Code!" },
                    { 75, "InvalidCode", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Geçersiz Bir Kod Girdiniz!" },
                    { 90, "Save", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Save" },
                    { 147, "SelectAll", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tümünü Seç" },
                    { 91, "GroupName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Grup Adı" },
                    { 93, "FullName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Tam Adı" },
                    { 108, "Value", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Value" },
                    { 107, "Value", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Değer" },
                    { 106, "Description", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Description" },
                    { 105, "Description", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Açıklama" },
                    { 104, "Alias", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Alias" },
                    { 103, "Alias", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Görünen Ad" },
                    { 102, "Code", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Code" },
                    { 101, "Code", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Kod" },
                    { 100, "ConfirmPassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Confirm Password" },
                    { 99, "ConfirmPassword", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Parolayı Doğrula" },
                    { 98, "Notes", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Notes" }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 97, "Notes", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Notlar" },
                    { 96, "Address", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Address" },
                    { 95, "Address", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 1, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Adres" },
                    { 94, "FullName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Full Name" },
                    { 92, "GroupName", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Group Name" },
                    { 296, "MinimumControlCount", new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 2, new DateTime(2022, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, true, "Controlled count can not be less than 10% of the total product count!" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupClaims_GroupId_ClaimId",
                table: "GroupClaims",
                columns: new[] { "GroupId", "ClaimId" });

            migrationBuilder.CreateIndex(
                name: "IX_MobileLogins_ExternalUserId_Provider",
                table: "MobileLogins",
                columns: new[] { "ExternalUserId", "Provider" });

            migrationBuilder.CreateIndex(
                name: "IX_QualityControlDefects_DefectDefinitionId",
                table: "QualityControlDefects",
                column: "DefectDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControlDefects_QualityControlId",
                table: "QualityControlDefects",
                column: "QualityControlId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControls_DryingMachineId",
                table: "QualityControls",
                column: "DryingMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControls_MachinistUserId",
                table: "QualityControls",
                column: "MachinistUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControls_OrderId",
                table: "QualityControls",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControls_SectionManagerUserId",
                table: "QualityControls",
                column: "SectionManagerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControls_SqueezingMachineId",
                table: "QualityControls",
                column: "SqueezingMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControls_WashingMachineId",
                table: "QualityControls",
                column: "WashingMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId_ClaimId",
                table: "UserClaims",
                columns: new[] { "UserId", "ClaimId" });

            migrationBuilder.CreateIndex(
                name: "IX_UserGroups_UserId_GroupId",
                table: "UserGroups",
                columns: new[] { "UserId", "GroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_CitizenId",
                table: "Users",
                column: "CitizenId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_MobilePhones",
                table: "Users",
                column: "MobilePhones");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupClaims");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "Logs");

            migrationBuilder.DropTable(
                name: "MobileLogins");

            migrationBuilder.DropTable(
                name: "OperationClaims");

            migrationBuilder.DropTable(
                name: "QualityControlDefects");

            migrationBuilder.DropTable(
                name: "Translates");

            migrationBuilder.DropTable(
                name: "UserClaims");

            migrationBuilder.DropTable(
                name: "UserGroups");

            migrationBuilder.DropTable(
                name: "DefectDefinitions");

            migrationBuilder.DropTable(
                name: "QualityControls");

            migrationBuilder.DropTable(
                name: "Machines");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
