using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IlkMigrasyon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "kategoriler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UrlSlug = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    UstKategoriId = table.Column<Guid>(type: "uuid", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SilindiMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kategoriler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_kategoriler_kategoriler_UstKategoriId",
                        column: x => x.UstKategoriId,
                        principalTable: "kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "musteriler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Eposta = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Telefon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    adres_ad_soyad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    adres_sokak = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    adres_sehir = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    adres_posta_kodu = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    adres_ulke = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SilindiMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "urunler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Ad = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    UrlSlug = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    fiyat = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    para_birimi = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    StokAdedi = table.Column<int>(type: "integer", nullable: false),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    KategoriId = table.Column<Guid>(type: "uuid", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SilindiMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_urunler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_urunler_kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "siparisler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SiparisNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    MusteriId = table.Column<Guid>(type: "uuid", nullable: false),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OdemeDurumu = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    teslimat_ad_soyad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    teslimat_sokak = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    teslimat_sehir = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    teslimat_posta_kodu = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    teslimat_ulke = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Notlar = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SilindiMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_siparisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_siparisler_musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "siparis_kalemleri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SiparisId = table.Column<Guid>(type: "uuid", nullable: false),
                    UrunId = table.Column<Guid>(type: "uuid", nullable: false),
                    UrunAdi = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    birim_fiyat = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    para_birimi = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Adet = table.Column<int>(type: "integer", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SilindiMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_siparis_kalemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_siparis_kalemleri_siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_siparis_kalemleri_urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_kategoriler_UrlSlug",
                table: "kategoriler",
                column: "UrlSlug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_kategoriler_UstKategoriId",
                table: "kategoriler",
                column: "UstKategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_musteriler_Eposta",
                table: "musteriler",
                column: "Eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_siparis_kalemleri_SiparisId",
                table: "siparis_kalemleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_siparis_kalemleri_UrunId",
                table: "siparis_kalemleri",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_MusteriId",
                table: "siparisler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_siparisler_SiparisNo",
                table: "siparisler",
                column: "SiparisNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_urunler_KategoriId",
                table: "urunler",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_urunler_UrlSlug",
                table: "urunler",
                column: "UrlSlug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "siparis_kalemleri");

            migrationBuilder.DropTable(
                name: "siparisler");

            migrationBuilder.DropTable(
                name: "urunler");

            migrationBuilder.DropTable(
                name: "musteriler");

            migrationBuilder.DropTable(
                name: "kategoriler");
        }
    }
}
