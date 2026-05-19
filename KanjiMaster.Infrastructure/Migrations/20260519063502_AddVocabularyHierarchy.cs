using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KanjiMaster.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVocabularyHierarchy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kanjis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Character = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SinoVietnamese = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Meaning = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Onyomi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kunyomi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JlptLevel = table.Column<int>(type: "int", nullable: false),
                    StrokeCount = table.Column<int>(type: "int", nullable: false),
                    Hint = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kanjis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Radicals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Character = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Meaning = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SinoVietnamese = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StrokeCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Radicals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vocabularies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Word = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reading = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Romaji = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Meaning = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExampleSentence = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExampleTranslation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JlptLevel = table.Column<int>(type: "int", nullable: false),
                    Textbook = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lesson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vocabularies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KanjiRadicals",
                columns: table => new
                {
                    KanjiId = table.Column<int>(type: "int", nullable: false),
                    RadicalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KanjiRadicals", x => new { x.KanjiId, x.RadicalId });
                    table.ForeignKey(
                        name: "FK_KanjiRadicals_Kanjis_KanjiId",
                        column: x => x.KanjiId,
                        principalTable: "Kanjis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KanjiRadicals_Radicals_RadicalId",
                        column: x => x.RadicalId,
                        principalTable: "Radicals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KanjiVocabularies",
                columns: table => new
                {
                    KanjiId = table.Column<int>(type: "int", nullable: false),
                    VocabularyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KanjiVocabularies", x => new { x.KanjiId, x.VocabularyId });
                    table.ForeignKey(
                        name: "FK_KanjiVocabularies_Kanjis_KanjiId",
                        column: x => x.KanjiId,
                        principalTable: "Kanjis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KanjiVocabularies_Vocabularies_VocabularyId",
                        column: x => x.VocabularyId,
                        principalTable: "Vocabularies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kanjis",
                columns: new[] { "Id", "Character", "Hint", "JlptLevel", "Kunyomi", "Meaning", "Onyomi", "SinoVietnamese", "StrokeCount" },
                values: new object[,]
                {
                    { 1, "一", null, 5, "hito, hito.tsu", "Một", "ichi, itsu", "Nhất", 1 },
                    { 2, "二", null, 5, "futa, futa.tsu", "Hai", "ni, ji", "Nhị", 2 },
                    { 3, "三", null, 5, "mi, mit.tsu", "Ba", "san", "Tam", 3 },
                    { 4, "四", null, 5, "yon, yot.tsu, yo", "Bốn", "shi", "Tứ", 5 },
                    { 5, "五", null, 5, "itsu, itsu.tsu", "Năm", "go", "Ngũ", 4 },
                    { 6, "六", null, 5, "mu, mut.tsu, mui", "Sáu", "roku", "Lục", 4 },
                    { 7, "七", null, 5, "nana, nana.tsu, nano", "Bảy", "shichi", "Thất", 2 },
                    { 8, "八", null, 5, "ya, yat.tsu, you", "Tám", "hachi", "Bát", 2 },
                    { 9, "九", null, 5, "kokono, kokono.tsu", "Chín", "kyuu, ku", "Cửu", 2 },
                    { 10, "十", null, 5, "tou, to", "Mười", "juu, ji", "Thập", 2 },
                    { 11, "百", null, 5, "momo", "Trăm", "hyaku", "Bách", 6 },
                    { 12, "千", null, 5, "chi", "Ngàn", "sen", "Thiên", 3 },
                    { 13, "万", null, 5, "yorozu", "Mười ngàn", "man, ban", "Vạn", 3 },
                    { 14, "日", null, 5, "hi, -bi, -ka", "Mặt trời / Ngày", "nichi, jitsu", "Nhật", 4 },
                    { 15, "月", null, 5, "tsuki", "Mặt trăng / Tháng", "getsu, gatsu", "Nguyệt", 4 },
                    { 16, "火", null, 5, "hi, -bi, ho-", "Lửa", "ka", "Hỏa", 4 },
                    { 17, "水", null, 5, "mizu", "Nước", "sui", "Thủy", 4 },
                    { 18, "木", null, 5, "ki, ko-", "Cây", "moku, boku", "Mộc", 4 },
                    { 19, "金", null, 5, "kane, kana-, -gane", "Vàng (kim loại)", "kin, kon", "Kim", 8 },
                    { 20, "土", null, 5, "tsuchi", "Đất", "do, to", "Thổ", 3 },
                    { 21, "本", null, 5, "moto", "Sách / Gốc", "hon", "Bản", 5 },
                    { 22, "語", null, 5, "kata.ru, kata.rau", "Ngôn ngữ / Nói", "go", "Ngữ", 14 },
                    { 23, "人", null, 5, "hito", "Người", "jin, nin", "Nhân", 2 },
                    { 24, "女", null, 5, "onna, me", "Phụ nữ", "jo, nyo, nyou", "Nữ", 3 },
                    { 25, "男", null, 5, "otoko, o", "Đàn ông", "dan, nan", "Nam", 7 },
                    { 26, "子", null, 5, "ko, -ko, ne", "Trẻ con", "shi, su, tsu", "Tử", 3 },
                    { 27, "友", null, 5, "tomo", "Bạn bè", "yuu", "Hữu", 4 },
                    { 28, "国", null, 5, "kuni", "Quốc gia", "koku", "Quốc", 8 },
                    { 29, "学", null, 5, "mana.bu", "Học", "gaku", "Học", 8 },
                    { 30, "校", null, 5, "kyou", "Trường học", "kou", "Hiệu", 10 },
                    { 31, "小", null, 5, "chii.sai, ko-, o-, sa-", "Nhỏ", "shou", "Tiểu", 3 },
                    { 32, "大", null, 5, "oo-, oo.kii, -oo.ini", "Lớn", "dai, tai", "Đại", 3 },
                    { 33, "少", null, 5, "suku.nai, suko.shi", "Ít", "shou", "Thiểu", 4 },
                    { 34, "多", null, 5, "oo.i, masa.ni, masa.ru", "Nhiều", "ta", "Đa", 6 },
                    { 35, "時", null, 5, "toki, -doki", "Thời gian / Giờ", "ji", "Thời", 10 },
                    { 36, "分", null, 5, "wa.keru, wa.ke, wa.karu", "Phút / Chia", "bun, fun, bu", "Phân", 4 },
                    { 37, "年", null, 5, "toshi", "Năm", "nen", "Niên", 6 },
                    { 38, "名", null, 5, "na, -na", "Tên", "mei, myou", "Danh", 6 },
                    { 39, "前", null, 5, "mae, -mae", "Trước / Phía trước", "zen", "Tiền", 9 },
                    { 40, "後", null, 5, "nochi, ushi.ro, ato", "Sau / Phía sau", "go, kou", "Hậu", 9 },
                    { 41, "山", null, 5, "yama", "Núi", "san, sen", "Sơn", 3 },
                    { 42, "川", null, 5, "kawa", "Sông", "sen", "Xuyên", 3 },
                    { 43, "花", null, 5, "hana", "Hoa", "ka, ke", "Hoa", 7 },
                    { 44, "魚", null, 5, "uo, sakana, -zakana", "Cá", "gyo", "Ngư", 11 },
                    { 45, "上", null, 5, "ue, a.geru, nobo.ru", "Trên", "jou, shou", "Thượng", 3 },
                    { 46, "中", null, 5, "naka, uchi, ata.ru", "Trong / Giữa", "chuu", "Trung", 4 },
                    { 47, "下", null, 5, "shita, shimo, sa.geru, kuda.ru", "Dưới", "ka, ge", "Hạ", 3 },
                    { 48, "左", null, 5, "hidari", "Trái", "sa, sha", "Tả", 5 },
                    { 49, "右", null, 5, "migi", "Phải", "u, yuu", "Hữu", 5 },
                    { 50, "外", null, 5, "soto, hoka, hazu.su", "Bên ngoài", "gai, ge", "Ngoại", 5 },
                    { 51, "天", null, 5, "amatsu, ame, ama-", "Trời / Bầu trời", "ten", "Thiên", 4 },
                    { 52, "店", null, 5, "mise, tana", "Cửa hàng", "ten", "Điếm", 8 },
                    { 53, "手", null, 5, "te, te-, -te, ta-", "Tay", "shu, zu", "Thủ", 4 },
                    { 54, "古", null, 5, "furu.i, furu-, -furu.su", "Cũ", "ko", "Cổ", 5 },
                    { 55, "新", null, 5, "atara.shii, ara.ta, ara-, nii-", "Mới", "shin", "Tân", 13 },
                    { 56, "買", null, 5, "ka.u", "Mua", "bai", "Mãi", 12 },
                    { 57, "生", null, 5, "i.kiru, u.mareru, nama", "Sống / Sinh", "sei, shou", "Sinh", 5 },
                    { 58, "午", null, 5, "uma", "Trưa", "go", "Ngọ", 4 },
                    { 59, "口", null, 5, "kuchi", "Miệng", "kou, ku", "Khẩu", 3 },
                    { 60, "入", null, 5, "hai.ru, i.reru", "Vào", "nyuu, ju", "Nhập", 2 },
                    { 61, "出", null, 5, "de.ru, da.su", "Ra / Đi ra", "shutsu, sui", "Xuất", 5 },
                    { 62, "長", null, 5, "naga.i, osa", "Dài", "chou", "Trường", 8 },
                    { 63, "高", null, 5, "taka.i, taka", "Cao", "kou", "Cao", 10 },
                    { 64, "円", null, 5, "maru.i", "Yên (tiền Nhật)", "en", "Viên", 4 },
                    { 65, "北", null, 5, "kita", "Bắc", "hoku", "Bắc", 5 },
                    { 66, "南", null, 5, "minami", "Nam", "nan, na", "Nam", 9 },
                    { 67, "東", null, 5, "higashi", "Đông", "tou", "Đông", 8 },
                    { 68, "西", null, 5, "nishi", "Tây", "sei, sai, su", "Tây", 6 },
                    { 69, "食", null, 5, "ta.beru, ku.u", "Ăn", "shoku, jiki", "Thực", 9 },
                    { 70, "飲", null, 5, "no.mu", "Uống", "in, on", "Ẩm", 12 },
                    { 71, "駅", null, 5, "", "Ga tàu", "eki", "Dịch", 14 },
                    { 72, "目", null, 5, "me, -me, ma-", "Mắt", "moku, boku", "Mục", 5 },
                    { 73, "見", null, 5, "mi.ru, mi.eru, mi.seru", "Nhìn", "ken", "Kiến", 7 },
                    { 74, "耳", null, 5, "mimi", "Tai", "ji", "Nhĩ", 6 },
                    { 75, "聞", null, 5, "ki.ku, ki.koeru", "Nghe", "bun, mon", "Văn", 14 },
                    { 76, "足", null, 5, "ashi, ta.riru, ta.su", "Chân", "soku", "Túc", 7 },
                    { 77, "行", null, 5, "i.ku, okona.u", "Đi", "kou, gyou", "Hành", 6 },
                    { 78, "来", null, 5, "ku.ru, kita.ru", "Đến", "rai, tai", "Lai", 7 },
                    { 79, "社", null, 5, "yashiro", "Công ty", "sha", "Xã", 7 },
                    { 80, "休", null, 5, "yasu.mu, yasu.meru", "Nghỉ ngơi", "kyuu", "Hưu", 6 },
                    { 81, "車", null, 5, "kuruma", "Xe hơi", "sha", "Xa", 7 },
                    { 82, "道", null, 5, "michi", "Đường / Cách", "dou, tou", "Đạo", 12 },
                    { 83, "空", null, 5, "sora, a.ku, kara", "Trống / Bầu trời", "kuu", "Không", 8 },
                    { 84, "言", null, 5, "i.u, koto", "Từ / Nói", "gen, gon", "Ngôn", 7 },
                    { 85, "話", null, 5, "hana.su, hanashi", "Nói chuyện", "wa", "Thoại", 13 },
                    { 86, "説", null, 5, "to.ku", "Đọc (thuyết minh)", "setsu, zei", "Thuyết", 14 },
                    { 87, "書", null, 5, "ka.ku, -ga.ki", "Viết", "sho", "Thư", 10 },
                    { 88, "立", null, 5, "ta.tsu, ta.teru", "Đứng", "ritsu, ryuu", "Lập", 5 },
                    { 89, "母", null, 5, "haha, mo", "Mẹ", "bo", "Mẫu", 5 },
                    { 90, "父", null, 5, "chichi", "Cha", "fu", "Phụ", 4 },
                    { 91, "地", null, 5, "", "Đất / Mặt đất", "chi, ji", "Địa", 6 },
                    { 92, "方", null, 5, "kata, -kata", "Cách / Hướng", "hou", "Phương", 4 },
                    { 93, "会", null, 5, "a.u, atsuma.ru", "Gặp gỡ", "kai, e", "Hội", 6 },
                    { 94, "同", null, 5, "ona.ji", "Giống nhau", "dou", "Đồng", 6 },
                    { 95, "家", null, 5, "ie, uchi", "Nhà", "ka, ke", "Gia", 10 }
                });

            migrationBuilder.InsertData(
                table: "Radicals",
                columns: new[] { "Id", "Character", "Meaning", "SinoVietnamese", "StrokeCount" },
                values: new object[,]
                {
                    { 1, "一", "Số một", "Nhất", 1 },
                    { 2, "丨", "Nét sổ", "Cổn", 1 },
                    { 3, "丶", "Điểm, chấm", "Chủ", 1 },
                    { 4, "丿", "Nét sổ xiên qua trái", "Phiệt", 1 },
                    { 5, "乙", "Vị trí thứ 2 trong thiên can", "Ất", 1 },
                    { 6, "亅", "Nét sổ có móc", "Quyết", 1 },
                    { 7, "二", "Số hai", "Nhị", 2 },
                    { 8, "亠", "(không có nghĩa)", "Đầu", 2 },
                    { 9, "人", "Người", "Nhân", 2 },
                    { 10, "儿", "Trẻ con", "Nhi", 2 },
                    { 11, "入", "Vào", "Nhập", 2 },
                    { 12, "八", "Số tám", "Bát", 2 },
                    { 13, "冂", "Vùng biên giới xa; hoang địa", "Quynh", 2 },
                    { 14, "冖", "Trùm khăn lên", "Mịch", 2 },
                    { 15, "冫", "Nước đá", "Băng", 2 },
                    { 16, "几", "Ghế dựa", "Kỷ", 2 },
                    { 17, "凵", "Há miệng", "Khảm", 2 },
                    { 18, "刀", "Con dao, cây đao (vũ khí)", "Đao", 2 },
                    { 19, "力", "Sức mạnh", "Lực", 2 },
                    { 20, "勹", "Bao bọc", "Bao", 2 },
                    { 21, "匕", "Cái thìa (cái muỗng)", "Chuỷ", 2 },
                    { 22, "匚", "Tủ đựng", "Phương", 2 },
                    { 23, "匸", "Che đậy, giấu giếm", "Hệ", 2 },
                    { 24, "十", "Số mười", "Thập", 2 },
                    { 25, "卜", "Xem bói", "Bốc", 2 },
                    { 26, "卩", "Đốt tre", "Tiết", 2 },
                    { 27, "厂", "Sườn núi, vách đá", "Hán", 2 },
                    { 28, "厶", "Riêng tư", "Khư", 2 },
                    { 29, "又", "Lại nữa, một lần nữa", "Hựu", 2 },
                    { 30, "口", "Cái miệng", "Khẩu", 3 },
                    { 31, "囗", "Vây quanh", "Vi", 3 },
                    { 32, "土", "Đất", "Thổ", 3 },
                    { 33, "士", "Kẻ sĩ", "Sĩ", 3 },
                    { 34, "夂", "Đến ở phía sau", "Trĩ", 3 },
                    { 35, "夊", "Đi chậm", "Truy", 3 },
                    { 36, "夕", "Đêm tối", "Tịch", 3 },
                    { 37, "大", "To lớn", "Đại", 3 },
                    { 38, "女", "Nữ giới, con gái, đàn bà", "Nữ", 3 },
                    { 39, "子", "Con", "Tử", 3 },
                    { 40, "宀", "Mái nhà, mái che", "Miên", 3 },
                    { 41, "寸", "Đơn vị «tấc» (đo chiều dài)", "Thốn", 3 },
                    { 42, "小", "Nhỏ bé", "Tiểu", 3 },
                    { 43, "尢", "Yếu đuối", "Uông", 3 },
                    { 44, "尸", "Xác chết, thây ma", "Thi", 3 },
                    { 45, "屮", "Mầm non, cỏ non mới mọc", "Triệt", 3 },
                    { 46, "山", "Núi non", "Sơn", 3 },
                    { 47, "巛", "Sông ngòi", "Xuyên", 3 },
                    { 48, "工", "Người thợ, công việc", "Công", 3 },
                    { 49, "己", "Bản thân mình", "Kỷ", 3 },
                    { 50, "巾", "Cái khăn", "Cân", 3 },
                    { 51, "干", "Thiên can, can dự", "Can", 3 },
                    { 52, "幺", "Nhỏ nhắn", "Yêu", 3 },
                    { 53, "广", "Mái nhà", "Nghiễm", 3 },
                    { 54, "廴", "Bước dài", "Dẫn", 3 },
                    { 55, "廾", "Chắp tay", "Củng", 3 },
                    { 56, "弋", "Bắn, chiếm lấy", "Dặc", 3 },
                    { 57, "弓", "Cái cung (để bắn tên)", "Cung", 3 },
                    { 58, "彐", "Đầu con nhím", "Kệ", 3 },
                    { 59, "彡", "Lông tóc dài", "Sam", 3 },
                    { 60, "彳", "Bước chân trái", "Xích", 3 },
                    { 61, "心", "Quả tim, tâm trí, tấm lòng", "Tâm", 4 },
                    { 62, "戈", "Cây qua (một thứ binh khí dài)", "Qua", 4 },
                    { 63, "戶", "Cửa một cánh", "Hộ", 4 },
                    { 64, "手", "Tay", "Thủ", 4 },
                    { 65, "支", "Cành nhánh", "Chi", 4 },
                    { 66, "攴", "Đánh khẽ", "Phộc", 4 },
                    { 67, "文", "Văn vẻ, văn chương, vẻ sáng", "Văn", 4 },
                    { 68, "斗", "Cái đấu để đong", "Đẩu", 4 },
                    { 69, "斤", "Cái búa, rìu", "Cân", 4 },
                    { 70, "方", "Vuông", "Phương", 4 },
                    { 71, "无", "Không", "Vô", 4 },
                    { 72, "日", "Ngày, mặt trời", "Nhật", 4 },
                    { 73, "曰", "Nói rằng", "Viết", 4 },
                    { 74, "月", "Tháng, mặt trăng", "Nguyệt", 4 },
                    { 75, "木", "Gỗ, cây cối", "Mộc", 4 },
                    { 76, "欠", "Khiếm khuyết, thiếu vắng", "Khiếm", 4 },
                    { 77, "止", "Dừng lại", "Chỉ", 4 },
                    { 78, "歹", "Xấu xa, tệ hại", "Đãi", 4 },
                    { 79, "殳", "Binh khí dài", "Thù", 4 },
                    { 80, "毋", "Chớ, đừng", "Vô", 4 },
                    { 81, "比", "So sánh", "Tỷ", 4 },
                    { 82, "毛", "Lông", "Mao", 4 },
                    { 83, "氏", "Họ", "Thị", 4 },
                    { 84, "气", "Hơi nước", "Khí", 4 },
                    { 85, "水", "Nước", "Thuỷ", 4 },
                    { 86, "火", "Lửa", "Hỏa", 4 },
                    { 87, "爪", "Móng vuốt cầm thú", "Trảo", 4 },
                    { 88, "父", "Cha", "Phụ", 4 },
                    { 89, "爻", "Hào âm, hào dương (Kinh Dịch)", "Hào", 4 },
                    { 90, "爿", "Mảnh gỗ, cái giường", "Tường", 4 },
                    { 91, "片", "Mảnh, tấm, miếng", "Phiến", 4 },
                    { 92, "牙", "Răng", "Nha", 4 },
                    { 93, "牛", "Trâu", "Ngưu", 4 },
                    { 94, "犬", "Con chó", "Khuyển", 4 },
                    { 95, "玄", "Màu đen huyền, huyền bí", "Huyền", 5 },
                    { 96, "玉", "Đá quý, ngọc", "Ngọc", 5 },
                    { 97, "瓜", "Quả dưa", "Qua", 5 },
                    { 98, "瓦", "Ngói", "Ngõa", 5 },
                    { 99, "甘", "Ngọt", "Cam", 5 },
                    { 100, "生", "Sinh đẻ, sinh sống", "Sinh", 5 },
                    { 101, "用", "Dùng", "Dụng", 5 },
                    { 102, "田", "Ruộng", "Điền", 5 },
                    { 103, "疋", "Đơn vị đo chiều dài, tấm (vải)", "Thất", 5 },
                    { 104, "疒", "Bệnh tật", "Nạch", 5 },
                    { 105, "癶", "Gạt ngược lại, trở lại", "Bát", 5 },
                    { 106, "白", "Màu trắng", "Bạch", 5 },
                    { 107, "皮", "Da", "Bì", 5 },
                    { 108, "皿", "Bát dĩa", "Mãnh", 5 },
                    { 109, "目", "Mắt", "Mục", 5 },
                    { 110, "矛", "Cây giáo để đâm", "Mâu", 5 },
                    { 111, "矢", "Cây tên, mũi tên", "Thỉ", 5 },
                    { 112, "石", "Đá", "Thạch", 5 },
                    { 113, "示", "Chỉ thị; thần đất", "Thị", 5 },
                    { 114, "禸", "Vết chân, lốt chân", "Nhựu", 5 },
                    { 115, "禾", "Lúa", "Hoà", 5 },
                    { 116, "穴", "Hang lỗ", "Huyệt", 5 },
                    { 117, "立", "Đứng, thành lập", "Lập", 5 },
                    { 118, "竹", "Tre trúc", "Trúc", 6 },
                    { 119, "米", "Gạo", "Mễ", 6 },
                    { 120, "糸", "Sợi tơ nhỏ", "Mịch", 6 },
                    { 121, "缶", "Đồ sành", "Phẫu", 6 },
                    { 122, "网", "Cái lưới", "Võng", 6 },
                    { 123, "羊", "Con dê", "Dương", 6 },
                    { 124, "羽", "Lông vũ", "Vũ", 6 },
                    { 125, "老", "Già", "Lão", 6 },
                    { 126, "而", "Mà, và", "Nhi", 6 },
                    { 127, "耒", "Cái cày", "Lỗi", 6 },
                    { 128, "耳", "Tai (lỗ tai)", "Nhĩ", 6 },
                    { 129, "聿", "Cây bút", "Duật", 6 },
                    { 130, "肉", "Thịt", "Nhục", 6 },
                    { 131, "臣", "Bầy tôi", "Thần", 6 },
                    { 132, "自", "Tự bản thân, kể từ", "Tự", 6 },
                    { 133, "至", "Đến", "Chí", 6 },
                    { 134, "臼", "Cái cối giã gạo", "Cữu", 6 },
                    { 135, "舌", "Cái lưỡi", "Thiệt", 6 },
                    { 136, "舛", "Sai suyễn, sai lầm", "Suyễn", 6 },
                    { 137, "舟", "Cái thuyền", "Chu", 6 },
                    { 138, "艮", "Quẻ Cấn (Kinh Dịch); dừng, bền cứng", "Cấn", 6 },
                    { 139, "色", "Màu, dáng vẻ, nữ sắc", "Sắc", 6 },
                    { 140, "艸", "Cỏ", "Thảo", 6 },
                    { 141, "虍", "Vằn vện của con hổ", "Hô", 6 },
                    { 142, "虫", "Sâu bọ", "Trùng", 6 },
                    { 143, "血", "Máu", "Huyết", 6 },
                    { 144, "行", "Đi, thi hành, làm được", "Hành", 6 },
                    { 145, "衣", "Áo", "Y", 6 },
                    { 146, "襾", "Che đậy, úp lên", "Á", 6 },
                    { 147, "見", "Trông thấy", "Kiến", 7 },
                    { 148, "角", "Góc, sừng thú", "Giác", 7 },
                    { 149, "言", "Nói", "Ngôn", 7 },
                    { 150, "谷", "Khe nước chảy giữa hai núi, thung lũng", "Cốc", 7 },
                    { 151, "豆", "Hạt đậu, cây đậu", "Đậu", 7 },
                    { 152, "豕", "Con heo, con lợn", "Thỉ", 7 },
                    { 153, "豸", "Loài sâu không chân", "Trãi", 7 },
                    { 154, "貝", "Vật báu", "Bối", 7 },
                    { 155, "赤", "Màu đỏ", "Xích", 7 },
                    { 156, "走", "Đi, chạy", "Tẩu", 7 },
                    { 157, "足", "Chân, đầy đủ", "Túc", 7 },
                    { 158, "身", "Thân thể, thân mình", "Thân", 7 },
                    { 159, "車", "Chiếc xe", "Xa", 7 },
                    { 160, "辛", "Cay", "Tân", 7 },
                    { 161, "辰", "Nhật, nguyệt, tinh; thìn (12 chi)", "Thần", 7 },
                    { 162, "辵", "Chợt bước đi chợt dừng lại", "Sước", 7 },
                    { 163, "邑", "Vùng đất, đất phong cho quan", "Ấp", 7 },
                    { 164, "酉", "Một trong 12 địa chi", "Dậu", 7 },
                    { 165, "釆", "Phân biệt", "Biện", 7 },
                    { 166, "里", "Dặm; làng xóm", "Lý", 7 },
                    { 167, "金", "Kim loại; vàng", "Kim", 8 },
                    { 168, "長", "Dài; lớn (trưởng)", "Trường", 8 },
                    { 169, "門", "Cửa hai cánh", "Môn", 8 },
                    { 170, "阜", "Đống đất, gò đất", "Phụ", 8 },
                    { 171, "隶", "Kịp, kịp đến", "Đãi", 8 },
                    { 172, "隹", "Chim đuôi ngắn", "Truy", 8 },
                    { 173, "雨", "Mưa", "Vũ", 8 },
                    { 174, "青", "Màu xanh", "Thanh", 8 },
                    { 175, "非", "Không", "Phi", 8 },
                    { 176, "面", "Mặt, bề mặt", "Diện", 9 },
                    { 177, "革", "Da thú; thay đổi, cải cách", "Cách", 9 },
                    { 178, "韋", "Da đã thuộc rồi", "Vi", 9 },
                    { 179, "韭", "Rau phỉ (hẹ)", "Phỉ", 9 },
                    { 180, "音", "Âm thanh, tiếng", "Âm", 9 },
                    { 181, "頁", "Đầu; trang giấy", "Hiệt", 9 },
                    { 182, "風", "Gió", "Phong", 9 },
                    { 183, "飛", "Bay", "Phi", 9 },
                    { 184, "食", "Ăn", "Thực", 9 },
                    { 185, "首", "Đầu", "Thủ", 9 },
                    { 186, "香", "Mùi hương, hương thơm", "Hương", 9 },
                    { 187, "馬", "Con ngựa", "Mã", 10 },
                    { 188, "骨", "Xương", "Cốt", 10 },
                    { 189, "高", "Cao", "Cao", 10 },
                    { 190, "髟", "Tóc dài; sam => cỏ phủ mái nhà", "Bưu", 10 },
                    { 191, "鬥", "Chống nhau, chiến đấu", "Đấu", 10 },
                    { 192, "鬯", "Rượu nếp; bao đựng cây cung", "Sưởng", 10 },
                    { 193, "鬲", "Tên một con sông xưa; cái đỉnh", "Cách", 10 },
                    { 194, "鬼", "Con quỷ", "Quỷ", 10 },
                    { 195, "魚", "Con cá", "Ngư", 11 },
                    { 196, "鳥", "Con chim", "Điểu", 11 },
                    { 197, "鹵", "Đất mặn", "Lỗ", 11 },
                    { 198, "鹿", "Con hươu", "Lộc", 11 },
                    { 199, "麥", "Lúa mạch", "Mạch", 11 },
                    { 200, "麻", "Cây gai", "Ma", 11 },
                    { 201, "黃", "Màu vàng", "Hoàng", 12 },
                    { 202, "黍", "Lúa nếp", "Thử", 12 },
                    { 203, "黑", "Màu đen", "Hắc", 12 },
                    { 204, "黹", "May áo, khâu vá", "Chỉ", 12 },
                    { 205, "黽", "Con ếch; cố gắng (mãnh miễn)", "Mãnh", 13 },
                    { 206, "鼎", "Cái đỉnh", "Đỉnh", 13 },
                    { 207, "鼓", "Cái trống", "Cổ", 13 },
                    { 208, "鼠", "Con chuột", "Thử", 13 },
                    { 209, "鼻", "Cái mũi", "Tỵ", 14 },
                    { 210, "齊", "Ngang bằng, cùng nhau", "Tề", 14 },
                    { 211, "齒", "Răng", "Xỉ", 15 },
                    { 212, "龍", "Con rồng", "Long", 16 },
                    { 213, "龜", "Con rùa", "Quy", 16 },
                    { 214, "龠", "Sáo 3 lỗ", "Dược", 17 }
                });

            migrationBuilder.InsertData(
                table: "Vocabularies",
                columns: new[] { "Id", "ExampleSentence", "ExampleTranslation", "JlptLevel", "Lesson", "Meaning", "Reading", "Romaji", "Textbook", "Word" },
                values: new object[] { 1, null, null, 5, null, "Student", "がくせい", "gakusei", null, "学生" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_KanjiRadicals_RadicalId",
                table: "KanjiRadicals",
                column: "RadicalId");

            migrationBuilder.CreateIndex(
                name: "IX_Kanjis_Character",
                table: "Kanjis",
                column: "Character",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KanjiVocabularies_VocabularyId",
                table: "KanjiVocabularies",
                column: "VocabularyId");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabularies_Romaji",
                table: "Vocabularies",
                column: "Romaji");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "KanjiRadicals");

            migrationBuilder.DropTable(
                name: "KanjiVocabularies");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Radicals");

            migrationBuilder.DropTable(
                name: "Kanjis");

            migrationBuilder.DropTable(
                name: "Vocabularies");
        }
    }
}
