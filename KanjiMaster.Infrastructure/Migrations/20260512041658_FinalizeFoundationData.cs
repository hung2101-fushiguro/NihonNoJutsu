using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KanjiMaster.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FinalizeFoundationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                    StrokeCount = table.Column<int>(type: "int", nullable: false)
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
                    Meaning = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vocabularies", x => x.Id);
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
                columns: new[] { "Id", "Character", "JlptLevel", "Kunyomi", "Meaning", "Onyomi", "SinoVietnamese", "StrokeCount" },
                values: new object[,]
                {
                    { 1, "日", 5, "hi, -bi, -ka", "Mặt trời, Ngày", "nichi, jitsu", "Nhật", 4 },
                    { 2, "月", 5, "tsuki", "Mặt trăng, Tháng", "getsu, gatsu", "Nguyệt", 4 },
                    { 3, "水", 5, "mizu", "Nước", "sui", "Thủy", 4 },
                    { 4, "火", 5, "hi, -bi, ho-", "Lửa", "ka", "Hỏa", 4 },
                    { 5, "木", 5, "ki, ko-", "Cây, Gỗ", "moku, boku", "Mộc", 4 },
                    { 6, "学", 5, "mana-bu", "Học tập", "gaku", "Học", 8 },
                    { 7, "生", 5, "i-kiru, u-mu, nama", "Sinh ra, Sống", "sei, shou", "Sinh", 5 }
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
                columns: new[] { "Id", "Meaning", "Reading", "Romaji", "Word" },
                values: new object[] { 1, "Học sinh, Sinh viên", "がくせい", "gakusei", "学生" });

            migrationBuilder.InsertData(
                table: "KanjiRadicals",
                columns: new[] { "KanjiId", "RadicalId" },
                values: new object[,]
                {
                    { 1, 72 },
                    { 2, 74 },
                    { 3, 85 },
                    { 4, 86 },
                    { 5, 75 },
                    { 6, 39 },
                    { 7, 100 }
                });

            migrationBuilder.InsertData(
                table: "KanjiVocabularies",
                columns: new[] { "KanjiId", "VocabularyId" },
                values: new object[,]
                {
                    { 6, 1 },
                    { 7, 1 }
                });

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
                name: "KanjiRadicals");

            migrationBuilder.DropTable(
                name: "KanjiVocabularies");

            migrationBuilder.DropTable(
                name: "Radicals");

            migrationBuilder.DropTable(
                name: "Kanjis");

            migrationBuilder.DropTable(
                name: "Vocabularies");
        }
    }
}
