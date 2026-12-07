using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Excel_Data_Centralizer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DimCalendar",
                columns: table => new
                {
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Quarter = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    MonthNo = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    YearMonth = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimCalendar", x => x.Date);
                });

            migrationBuilder.CreateTable(
                name: "DimCity",
                columns: table => new
                {
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimCity", x => x.CityName);
                });

            migrationBuilder.CreateTable(
                name: "DimPromo",
                columns: table => new
                {
                    PromoCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Offer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FundedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimPromo", x => x.PromoCode);
                });

            migrationBuilder.CreateTable(
                name: "RefCostAssumptions",
                columns: table => new
                {
                    Item = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefCostAssumptions", x => x.Item);
                });

            migrationBuilder.CreateTable(
                name: "RefManagers",
                columns: table => new
                {
                    ManagerEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ManagerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ScopeValue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefManagers", x => x.ManagerEmail);
                });

            migrationBuilder.CreateTable(
                name: "DimRider",
                columns: table => new
                {
                    RiderId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JoinDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimRider", x => x.RiderId);
                    table.ForeignKey(
                        name: "FK_DimRider_DimCalendar_JoinDate",
                        column: x => x.JoinDate,
                        principalTable: "DimCalendar",
                        principalColumn: "Date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DimRider_DimCity_CityName",
                        column: x => x.CityName,
                        principalTable: "DimCity",
                        principalColumn: "CityName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DimZone",
                columns: table => new
                {
                    ZoneId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ZoneName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimZone", x => x.ZoneId);
                    table.ForeignKey(
                        name: "FK_DimZone_DimCity_CityName",
                        column: x => x.CityName,
                        principalTable: "DimCity",
                        principalColumn: "CityName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefTargets",
                columns: table => new
                {
                    Year = table.Column<int>(type: "int", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Jan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Feb = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Mar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Apr = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    May = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Jun = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Jul = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Aug = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Sep = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Oct = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Nov = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Dec = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefTargets", x => new { x.Year, x.CityName });
                    table.ForeignKey(
                        name: "FK_RefTargets_DimCity_CityName",
                        column: x => x.CityName,
                        principalTable: "DimCity",
                        principalColumn: "CityName",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DimCustomer",
                columns: table => new
                {
                    CustomerId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SignupDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ZoneId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AcquisitionPromoCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Reordered60D = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimCustomer", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_DimCustomer_DimCalendar_SignupDate",
                        column: x => x.SignupDate,
                        principalTable: "DimCalendar",
                        principalColumn: "Date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DimCustomer_DimCity_CityName",
                        column: x => x.CityName,
                        principalTable: "DimCity",
                        principalColumn: "CityName",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DimCustomer_DimPromo_AcquisitionPromoCode",
                        column: x => x.AcquisitionPromoCode,
                        principalTable: "DimPromo",
                        principalColumn: "PromoCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DimCustomer_DimZone_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "DimZone",
                        principalColumn: "ZoneId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DimRestaurant",
                columns: table => new
                {
                    RestaurantId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RestaurantName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ZoneId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Cuisine = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CommissionPct = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                    JoinDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DimRestaurant", x => x.RestaurantId);
                    table.ForeignKey(
                        name: "FK_DimRestaurant_DimCalendar_JoinDate",
                        column: x => x.JoinDate,
                        principalTable: "DimCalendar",
                        principalColumn: "Date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DimRestaurant_DimZone_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "DimZone",
                        principalColumn: "ZoneId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FactOrders",
                columns: table => new
                {
                    OrderId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OrderDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CustomerId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RestaurantId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ZoneId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RiderId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PromoCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PromoDiscount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DeliveryMinutes = table.Column<double>(type: "float", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Peak = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CancelReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactOrders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_FactOrders_DimCalendar_OrderDate",
                        column: x => x.OrderDate,
                        principalTable: "DimCalendar",
                        principalColumn: "Date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FactOrders_DimCustomer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "DimCustomer",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FactOrders_DimPromo_PromoCode",
                        column: x => x.PromoCode,
                        principalTable: "DimPromo",
                        principalColumn: "PromoCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FactOrders_DimRestaurant_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "DimRestaurant",
                        principalColumn: "RestaurantId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FactOrders_DimRider_RiderId",
                        column: x => x.RiderId,
                        principalTable: "DimRider",
                        principalColumn: "RiderId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FactOrders_DimZone_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "DimZone",
                        principalColumn: "ZoneId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FactComplaints",
                columns: table => new
                {
                    TicketId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OrderId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ResolvedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RefundEgp = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactComplaints", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_FactComplaints_DimCalendar_CreatedDate",
                        column: x => x.CreatedDate,
                        principalTable: "DimCalendar",
                        principalColumn: "Date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FactComplaints_DimCalendar_ResolvedDate",
                        column: x => x.ResolvedDate,
                        principalTable: "DimCalendar",
                        principalColumn: "Date",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FactComplaints_FactOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "FactOrders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DimCalendar_Year_MonthNo",
                table: "DimCalendar",
                columns: new[] { "Year", "MonthNo" });

            migrationBuilder.CreateIndex(
                name: "IX_DimCalendar_YearMonth",
                table: "DimCalendar",
                column: "YearMonth");

            migrationBuilder.CreateIndex(
                name: "IX_DimCustomer_AcquisitionPromoCode",
                table: "DimCustomer",
                column: "AcquisitionPromoCode");

            migrationBuilder.CreateIndex(
                name: "IX_DimCustomer_CityName",
                table: "DimCustomer",
                column: "CityName");

            migrationBuilder.CreateIndex(
                name: "IX_DimCustomer_SignupDate",
                table: "DimCustomer",
                column: "SignupDate");

            migrationBuilder.CreateIndex(
                name: "IX_DimCustomer_ZoneId",
                table: "DimCustomer",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_DimRestaurant_JoinDate",
                table: "DimRestaurant",
                column: "JoinDate");

            migrationBuilder.CreateIndex(
                name: "IX_DimRestaurant_ZoneId",
                table: "DimRestaurant",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_DimRider_CityName",
                table: "DimRider",
                column: "CityName");

            migrationBuilder.CreateIndex(
                name: "IX_DimRider_JoinDate",
                table: "DimRider",
                column: "JoinDate");

            migrationBuilder.CreateIndex(
                name: "IX_DimZone_CityName",
                table: "DimZone",
                column: "CityName");

            migrationBuilder.CreateIndex(
                name: "IX_FactComplaints_Category",
                table: "FactComplaints",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_FactComplaints_CreatedDate",
                table: "FactComplaints",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_FactComplaints_OrderId",
                table: "FactComplaints",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_FactComplaints_ResolvedDate",
                table: "FactComplaints",
                column: "ResolvedDate");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_CustomerId",
                table: "FactOrders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_OrderDate",
                table: "FactOrders",
                column: "OrderDate");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_OrderDateTime",
                table: "FactOrders",
                column: "OrderDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_PromoCode",
                table: "FactOrders",
                column: "PromoCode");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_RestaurantId",
                table: "FactOrders",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_RiderId",
                table: "FactOrders",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_Status",
                table: "FactOrders",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_FactOrders_ZoneId",
                table: "FactOrders",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_RefTargets_CityName",
                table: "RefTargets",
                column: "CityName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FactComplaints");

            migrationBuilder.DropTable(
                name: "RefCostAssumptions");

            migrationBuilder.DropTable(
                name: "RefManagers");

            migrationBuilder.DropTable(
                name: "RefTargets");

            migrationBuilder.DropTable(
                name: "FactOrders");

            migrationBuilder.DropTable(
                name: "DimCustomer");

            migrationBuilder.DropTable(
                name: "DimRestaurant");

            migrationBuilder.DropTable(
                name: "DimRider");

            migrationBuilder.DropTable(
                name: "DimPromo");

            migrationBuilder.DropTable(
                name: "DimZone");

            migrationBuilder.DropTable(
                name: "DimCalendar");

            migrationBuilder.DropTable(
                name: "DimCity");
        }
    }
}
