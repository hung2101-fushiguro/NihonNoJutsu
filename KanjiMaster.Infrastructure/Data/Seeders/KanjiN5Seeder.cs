using KanjiMaster.Domain.Entities;
using System.Collections.Generic;

namespace KanjiMaster.Infrastructure.Data.Seeders
{
    public static class KanjiN5Seeder
    {
        public static List<Kanji> GetN5Kanjis()
        {
            return new List<Kanji>
            {
                // Row 1 - 4 (Columns 1-4)
                new Kanji { Id = 1, Character = "一", Meaning = "Một", SinoVietnamese = "Nhất", Onyomi = "ichi, itsu", Kunyomi = "hito, hito.tsu", JlptLevel = 5, StrokeCount = 1 },
                new Kanji { Id = 2, Character = "二", Meaning = "Hai", SinoVietnamese = "Nhị", Onyomi = "ni, ji", Kunyomi = "futa, futa.tsu", JlptLevel = 5, StrokeCount = 2 },
                new Kanji { Id = 3, Character = "三", Meaning = "Ba", SinoVietnamese = "Tam", Onyomi = "san", Kunyomi = "mi, mit.tsu", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 4, Character = "四", Meaning = "Bốn", SinoVietnamese = "Tứ", Onyomi = "shi", Kunyomi = "yon, yot.tsu, yo", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 5, Character = "五", Meaning = "Năm", SinoVietnamese = "Ngũ", Onyomi = "go", Kunyomi = "itsu, itsu.tsu", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 6, Character = "六", Meaning = "Sáu", SinoVietnamese = "Lục", Onyomi = "roku", Kunyomi = "mu, mut.tsu, mui", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 7, Character = "七", Meaning = "Bảy", SinoVietnamese = "Thất", Onyomi = "shichi", Kunyomi = "nana, nana.tsu, nano", JlptLevel = 5, StrokeCount = 2 },
                new Kanji { Id = 8, Character = "八", Meaning = "Tám", SinoVietnamese = "Bát", Onyomi = "hachi", Kunyomi = "ya, yat.tsu, you", JlptLevel = 5, StrokeCount = 2 },
                new Kanji { Id = 9, Character = "九", Meaning = "Chín", SinoVietnamese = "Cửu", Onyomi = "kyuu, ku", Kunyomi = "kokono, kokono.tsu", JlptLevel = 5, StrokeCount = 2 },
                new Kanji { Id = 10, Character = "十", Meaning = "Mười", SinoVietnamese = "Thập", Onyomi = "juu, ji", Kunyomi = "tou, to", JlptLevel = 5, StrokeCount = 2 },
                new Kanji { Id = 11, Character = "百", Meaning = "Trăm", SinoVietnamese = "Bách", Onyomi = "hyaku", Kunyomi = "momo", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 12, Character = "千", Meaning = "Ngàn", SinoVietnamese = "Thiên", Onyomi = "sen", Kunyomi = "chi", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 13, Character = "万", Meaning = "Mười ngàn", SinoVietnamese = "Vạn", Onyomi = "man, ban", Kunyomi = "yorozu", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 14, Character = "日", Meaning = "Mặt trời / Ngày", SinoVietnamese = "Nhật", Onyomi = "nichi, jitsu", Kunyomi = "hi, -bi, -ka", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 15, Character = "月", Meaning = "Mặt trăng / Tháng", SinoVietnamese = "Nguyệt", Onyomi = "getsu, gatsu", Kunyomi = "tsuki", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 16, Character = "火", Meaning = "Lửa", SinoVietnamese = "Hỏa", Onyomi = "ka", Kunyomi = "hi, -bi, ho-", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 17, Character = "水", Meaning = "Nước", SinoVietnamese = "Thủy", Onyomi = "sui", Kunyomi = "mizu", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 18, Character = "木", Meaning = "Cây", SinoVietnamese = "Mộc", Onyomi = "moku, boku", Kunyomi = "ki, ko-", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 19, Character = "金", Meaning = "Vàng (kim loại)", SinoVietnamese = "Kim", Onyomi = "kin, kon", Kunyomi = "kane, kana-, -gane", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 20, Character = "土", Meaning = "Đất", SinoVietnamese = "Thổ", Onyomi = "do, to", Kunyomi = "tsuchi", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 21, Character = "本", Meaning = "Sách / Gốc", SinoVietnamese = "Bản", Onyomi = "hon", Kunyomi = "moto", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 22, Character = "語", Meaning = "Ngôn ngữ / Nói", SinoVietnamese = "Ngữ", Onyomi = "go", Kunyomi = "kata.ru, kata.rau", JlptLevel = 5, StrokeCount = 14 },
                new Kanji { Id = 23, Character = "人", Meaning = "Người", SinoVietnamese = "Nhân", Onyomi = "jin, nin", Kunyomi = "hito", JlptLevel = 5, StrokeCount = 2 },
                new Kanji { Id = 24, Character = "女", Meaning = "Phụ nữ", SinoVietnamese = "Nữ", Onyomi = "jo, nyo, nyou", Kunyomi = "onna, me", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 25, Character = "男", Meaning = "Đàn ông", SinoVietnamese = "Nam", Onyomi = "dan, nan", Kunyomi = "otoko, o", JlptLevel = 5, StrokeCount = 7 },

                // Row 2 (Columns 1-4) - Continued
                new Kanji { Id = 26, Character = "子", Meaning = "Trẻ con", SinoVietnamese = "Tử", Onyomi = "shi, su, tsu", Kunyomi = "ko, -ko, ne", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 27, Character = "友", Meaning = "Bạn bè", SinoVietnamese = "Hữu", Onyomi = "yuu", Kunyomi = "tomo", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 28, Character = "国", Meaning = "Quốc gia", SinoVietnamese = "Quốc", Onyomi = "koku", Kunyomi = "kuni", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 29, Character = "学", Meaning = "Học", SinoVietnamese = "Học", Onyomi = "gaku", Kunyomi = "mana.bu", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 30, Character = "校", Meaning = "Trường học", SinoVietnamese = "Hiệu", Onyomi = "kou", Kunyomi = "kyou", JlptLevel = 5, StrokeCount = 10 },
                new Kanji { Id = 31, Character = "小", Meaning = "Nhỏ", SinoVietnamese = "Tiểu", Onyomi = "shou", Kunyomi = "chii.sai, ko-, o-, sa-", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 32, Character = "大", Meaning = "Lớn", SinoVietnamese = "Đại", Onyomi = "dai, tai", Kunyomi = "oo-, oo.kii, -oo.ini", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 33, Character = "少", Meaning = "Ít", SinoVietnamese = "Thiểu", Onyomi = "shou", Kunyomi = "suku.nai, suko.shi", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 34, Character = "多", Meaning = "Nhiều", SinoVietnamese = "Đa", Onyomi = "ta", Kunyomi = "oo.i, masa.ni, masa.ru", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 35, Character = "時", Meaning = "Thời gian / Giờ", SinoVietnamese = "Thời", Onyomi = "ji", Kunyomi = "toki, -doki", JlptLevel = 5, StrokeCount = 10 },
                new Kanji { Id = 36, Character = "分", Meaning = "Phút / Chia", SinoVietnamese = "Phân", Onyomi = "bun, fun, bu", Kunyomi = "wa.keru, wa.ke, wa.karu", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 37, Character = "年", Meaning = "Năm", SinoVietnamese = "Niên", Onyomi = "nen", Kunyomi = "toshi", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 38, Character = "名", Meaning = "Tên", SinoVietnamese = "Danh", Onyomi = "mei, myou", Kunyomi = "na, -na", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 39, Character = "前", Meaning = "Trước / Phía trước", SinoVietnamese = "Tiền", Onyomi = "zen", Kunyomi = "mae, -mae", JlptLevel = 5, StrokeCount = 9 },
                new Kanji { Id = 40, Character = "後", Meaning = "Sau / Phía sau", SinoVietnamese = "Hậu", Onyomi = "go, kou", Kunyomi = "nochi, ushi.ro, ato", JlptLevel = 5, StrokeCount = 9 },
                new Kanji { Id = 41, Character = "山", Meaning = "Núi", SinoVietnamese = "Sơn", Onyomi = "san, sen", Kunyomi = "yama", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 42, Character = "川", Meaning = "Sông", SinoVietnamese = "Xuyên", Onyomi = "sen", Kunyomi = "kawa", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 43, Character = "花", Meaning = "Hoa", SinoVietnamese = "Hoa", Onyomi = "ka, ke", Kunyomi = "hana", JlptLevel = 5, StrokeCount = 7 },
                new Kanji { Id = 44, Character = "魚", Meaning = "Cá", SinoVietnamese = "Ngư", Onyomi = "gyo", Kunyomi = "uo, sakana, -zakana", JlptLevel = 5, StrokeCount = 11 },
                new Kanji { Id = 45, Character = "上", Meaning = "Trên", SinoVietnamese = "Thượng", Onyomi = "jou, shou", Kunyomi = "ue, a.geru, nobo.ru", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 46, Character = "中", Meaning = "Trong / Giữa", SinoVietnamese = "Trung", Onyomi = "chuu", Kunyomi = "naka, uchi, ata.ru", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 47, Character = "下", Meaning = "Dưới", SinoVietnamese = "Hạ", Onyomi = "ka, ge", Kunyomi = "shita, shimo, sa.geru, kuda.ru", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 48, Character = "左", Meaning = "Trái", SinoVietnamese = "Tả", Onyomi = "sa, sha", Kunyomi = "hidari", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 49, Character = "右", Meaning = "Phải", SinoVietnamese = "Hữu", Onyomi = "u, yuu", Kunyomi = "migi", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 50, Character = "外", Meaning = "Bên ngoài", SinoVietnamese = "Ngoại", Onyomi = "gai, ge", Kunyomi = "soto, hoka, hazu.su", JlptLevel = 5, StrokeCount = 5 },

                // Row 3 (Columns 3-4)
                new Kanji { Id = 51, Character = "天", Meaning = "Trời / Bầu trời", SinoVietnamese = "Thiên", Onyomi = "ten", Kunyomi = "amatsu, ame, ama-", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 52, Character = "店", Meaning = "Cửa hàng", SinoVietnamese = "Điếm", Onyomi = "ten", Kunyomi = "mise, tana", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 53, Character = "手", Meaning = "Tay", SinoVietnamese = "Thủ", Onyomi = "shu, zu", Kunyomi = "te, te-, -te, ta-", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 54, Character = "古", Meaning = "Cũ", SinoVietnamese = "Cổ", Onyomi = "ko", Kunyomi = "furu.i, furu-, -furu.su", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 55, Character = "新", Meaning = "Mới", SinoVietnamese = "Tân", Onyomi = "shin", Kunyomi = "atara.shii, ara.ta, ara-, nii-", JlptLevel = 5, StrokeCount = 13 },
                new Kanji { Id = 56, Character = "買", Meaning = "Mua", SinoVietnamese = "Mãi", Onyomi = "bai", Kunyomi = "ka.u", JlptLevel = 5, StrokeCount = 12 },
                new Kanji { Id = 57, Character = "生", Meaning = "Sống / Sinh", SinoVietnamese = "Sinh", Onyomi = "sei, shou", Kunyomi = "i.kiru, u.mareru, nama", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 58, Character = "午", Meaning = "Trưa", SinoVietnamese = "Ngọ", Onyomi = "go", Kunyomi = "uma", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 59, Character = "口", Meaning = "Miệng", SinoVietnamese = "Khẩu", Onyomi = "kou, ku", Kunyomi = "kuchi", JlptLevel = 5, StrokeCount = 3 },
                new Kanji { Id = 60, Character = "入", Meaning = "Vào", SinoVietnamese = "Nhập", Onyomi = "nyuu, ju", Kunyomi = "hai.ru, i.reru", JlptLevel = 5, StrokeCount = 2 },
                new Kanji { Id = 61, Character = "出", Meaning = "Ra / Đi ra", SinoVietnamese = "Xuất", Onyomi = "shutsu, sui", Kunyomi = "de.ru, da.su", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 62, Character = "長", Meaning = "Dài", SinoVietnamese = "Trường", Onyomi = "chou", Kunyomi = "naga.i, osa", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 63, Character = "高", Meaning = "Cao", SinoVietnamese = "Cao", Onyomi = "kou", Kunyomi = "taka.i, taka", JlptLevel = 5, StrokeCount = 10 },
                new Kanji { Id = 64, Character = "円", Meaning = "Yên (tiền Nhật)", SinoVietnamese = "Viên", Onyomi = "en", Kunyomi = "maru.i", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 65, Character = "北", Meaning = "Bắc", SinoVietnamese = "Bắc", Onyomi = "hoku", Kunyomi = "kita", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 66, Character = "南", Meaning = "Nam", SinoVietnamese = "Nam", Onyomi = "nan, na", Kunyomi = "minami", JlptLevel = 5, StrokeCount = 9 },
                new Kanji { Id = 67, Character = "東", Meaning = "Đông", SinoVietnamese = "Đông", Onyomi = "tou", Kunyomi = "higashi", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 68, Character = "西", Meaning = "Tây", SinoVietnamese = "Tây", Onyomi = "sei, sai, su", Kunyomi = "nishi", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 69, Character = "食", Meaning = "Ăn", SinoVietnamese = "Thực", Onyomi = "shoku, jiki", Kunyomi = "ta.beru, ku.u", JlptLevel = 5, StrokeCount = 9 },
                new Kanji { Id = 70, Character = "飲", Meaning = "Uống", SinoVietnamese = "Ẩm", Onyomi = "in, on", Kunyomi = "no.mu", JlptLevel = 5, StrokeCount = 12 },
                new Kanji { Id = 71, Character = "駅", Meaning = "Ga tàu", SinoVietnamese = "Dịch", Onyomi = "eki", Kunyomi = "", JlptLevel = 5, StrokeCount = 14 },
                new Kanji { Id = 72, Character = "目", Meaning = "Mắt", SinoVietnamese = "Mục", Onyomi = "moku, boku", Kunyomi = "me, -me, ma-", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 73, Character = "見", Meaning = "Nhìn", SinoVietnamese = "Kiến", Onyomi = "ken", Kunyomi = "mi.ru, mi.eru, mi.seru", JlptLevel = 5, StrokeCount = 7 },

                // Row 4 (Column 4)
                new Kanji { Id = 74, Character = "耳", Meaning = "Tai", SinoVietnamese = "Nhĩ", Onyomi = "ji", Kunyomi = "mimi", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 75, Character = "聞", Meaning = "Nghe", SinoVietnamese = "Văn", Onyomi = "bun, mon", Kunyomi = "ki.ku, ki.koeru", JlptLevel = 5, StrokeCount = 14 },
                new Kanji { Id = 76, Character = "足", Meaning = "Chân", SinoVietnamese = "Túc", Onyomi = "soku", Kunyomi = "ashi, ta.riru, ta.su", JlptLevel = 5, StrokeCount = 7 },
                new Kanji { Id = 77, Character = "行", Meaning = "Đi", SinoVietnamese = "Hành", Onyomi = "kou, gyou", Kunyomi = "i.ku, okona.u", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 78, Character = "来", Meaning = "Đến", SinoVietnamese = "Lai", Onyomi = "rai, tai", Kunyomi = "ku.ru, kita.ru", JlptLevel = 5, StrokeCount = 7 },
                new Kanji { Id = 79, Character = "社", Meaning = "Công ty", SinoVietnamese = "Xã", Onyomi = "sha", Kunyomi = "yashiro", JlptLevel = 5, StrokeCount = 7 },
                new Kanji { Id = 80, Character = "休", Meaning = "Nghỉ ngơi", SinoVietnamese = "Hưu", Onyomi = "kyuu", Kunyomi = "yasu.mu, yasu.meru", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 81, Character = "車", Meaning = "Xe hơi", SinoVietnamese = "Xa", Onyomi = "sha", Kunyomi = "kuruma", JlptLevel = 5, StrokeCount = 7 },
                new Kanji { Id = 82, Character = "道", Meaning = "Đường / Cách", SinoVietnamese = "Đạo", Onyomi = "dou, tou", Kunyomi = "michi", JlptLevel = 5, StrokeCount = 12 },
                new Kanji { Id = 83, Character = "空", Meaning = "Trống / Bầu trời", SinoVietnamese = "Không", Onyomi = "kuu", Kunyomi = "sora, a.ku, kara", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 84, Character = "言", Meaning = "Từ / Nói", SinoVietnamese = "Ngôn", Onyomi = "gen, gon", Kunyomi = "i.u, koto", JlptLevel = 5, StrokeCount = 7 },
                new Kanji { Id = 85, Character = "話", Meaning = "Nói chuyện", SinoVietnamese = "Thoại", Onyomi = "wa", Kunyomi = "hana.su, hanashi", JlptLevel = 5, StrokeCount = 13 },
                new Kanji { Id = 86, Character = "説", Meaning = "Đọc (thuyết minh)", SinoVietnamese = "Thuyết", Onyomi = "setsu, zei", Kunyomi = "to.ku", JlptLevel = 5, StrokeCount = 14 },
                new Kanji { Id = 87, Character = "書", Meaning = "Viết", SinoVietnamese = "Thư", Onyomi = "sho", Kunyomi = "ka.ku, -ga.ki", JlptLevel = 5, StrokeCount = 10 },
                new Kanji { Id = 88, Character = "立", Meaning = "Đứng", SinoVietnamese = "Lập", Onyomi = "ritsu, ryuu", Kunyomi = "ta.tsu, ta.teru", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 89, Character = "母", Meaning = "Mẹ", SinoVietnamese = "Mẫu", Onyomi = "bo", Kunyomi = "haha, mo", JlptLevel = 5, StrokeCount = 5 },
                new Kanji { Id = 90, Character = "父", Meaning = "Cha", SinoVietnamese = "Phụ", Onyomi = "fu", Kunyomi = "chichi", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 91, Character = "地", Meaning = "Đất / Mặt đất", SinoVietnamese = "Địa", Onyomi = "chi, ji", Kunyomi = "", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 92, Character = "方", Meaning = "Cách / Hướng", SinoVietnamese = "Phương", Onyomi = "hou", Kunyomi = "kata, -kata", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 93, Character = "会", Meaning = "Gặp gỡ", SinoVietnamese = "Hội", Onyomi = "kai, e", Kunyomi = "a.u, atsuma.ru", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 94, Character = "同", Meaning = "Giống nhau", SinoVietnamese = "Đồng", Onyomi = "dou", Kunyomi = "ona.ji", JlptLevel = 5, StrokeCount = 6 },
                new Kanji { Id = 95, Character = "家", Meaning = "Nhà", SinoVietnamese = "Gia", Onyomi = "ka, ke", Kunyomi = "ie, uchi", JlptLevel = 5, StrokeCount = 10 }
            };
        }
    }
}