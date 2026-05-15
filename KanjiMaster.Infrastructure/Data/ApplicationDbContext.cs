using KanjiMaster.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using KanjiMaster.Infrastructure.Data.Seeders;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace KanjiMaster.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // Constructor accepting DbContextOptions
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets represent tables in the SQL Server database
        public DbSet<Kanji> Kanjis { get; set; }
        public DbSet<Radical> Radicals { get; set; }
        public DbSet<Vocabulary> Vocabularies { get; set; }
        public DbSet<KanjiVocabulary> KanjiVocabularies { get; set; }
        public DbSet<KanjiRadical> KanjiRadicals { get; set; }

        // Configuring the database schema using Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Kanji entity
            modelBuilder.Entity<Kanji>(entity =>
            {
                entity.HasKey(e => e.Id);
                // Ensure Kanji characters are unique and indexed for fast lookup
                entity.HasIndex(e => e.Character).IsUnique();
                entity.Property(e => e.Character).HasMaxLength(10).IsRequired();
                entity.Property(e => e.Meaning).HasMaxLength(255).IsRequired();
            });

            // Configure Radical entity
            modelBuilder.Entity<Radical>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Character).HasMaxLength(10).IsRequired();
            });
            modelBuilder.Entity<KanjiRadical>(entity =>
            {
                entity.HasKey(kr => new { kr.KanjiId, kr.RadicalId });

                entity.HasOne(kr => kr.Kanji)
                      .WithMany(k => k.KanjiRadicals)
                      .HasForeignKey(kr => kr.KanjiId);

                entity.HasOne(kr => kr.Radical)
                      .WithMany(r => r.KanjiRadicals)
                      .HasForeignKey(kr => kr.RadicalId);
            });
            modelBuilder.Entity<Vocabulary>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Word).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Romaji).HasMaxLength(100).IsRequired();

                // Index Romaji for fast lookup later
                entity.HasIndex(e => e.Romaji);
            });

            // Configure Many-to-Many relationship
            modelBuilder.Entity<KanjiVocabulary>(entity =>
            {
                // Composite primary key
                entity.HasKey(kv => new { kv.KanjiId, kv.VocabularyId });

                entity.HasOne(kv => kv.Kanji)
                      .WithMany(k => k.KanjiVocabularies)
                      .HasForeignKey(kv => kv.KanjiId);

                entity.HasOne(kv => kv.Vocabulary)
                      .WithMany(v => v.KanjiVocabularies)
                      .HasForeignKey(kv => kv.VocabularyId);
            });

            // 1. SEED RADICALS FROM EXTERNAL SEEDER CHỈ 1 LẦN DUY NHẤT
            modelBuilder.Entity<Radical>().HasData(RadicalSeeder.GetKangxiRadicals());

            // 2. SEED KANJIS (Bảng gốc 2)
            modelBuilder.Entity<Kanji>().HasData(
                new Kanji { Id = 1, Character = "日", Meaning = "Mặt trời, Ngày", SinoVietnamese = "Nhật", Onyomi = "nichi, jitsu", Kunyomi = "hi, -bi, -ka", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 2, Character = "月", Meaning = "Mặt trăng, Tháng", SinoVietnamese = "Nguyệt", Onyomi = "getsu, gatsu", Kunyomi = "tsuki", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 3, Character = "水", Meaning = "Nước", SinoVietnamese = "Thủy", Onyomi = "sui", Kunyomi = "mizu", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 4, Character = "火", Meaning = "Lửa", SinoVietnamese = "Hỏa", Onyomi = "ka", Kunyomi = "hi, -bi, ho-", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 5, Character = "木", Meaning = "Cây, Gỗ", SinoVietnamese = "Mộc", Onyomi = "moku, boku", Kunyomi = "ki, ko-", JlptLevel = 5, StrokeCount = 4 },
                new Kanji { Id = 6, Character = "学", Meaning = "Học tập", SinoVietnamese = "Học", Onyomi = "gaku", Kunyomi = "mana-bu", JlptLevel = 5, StrokeCount = 8 },
                new Kanji { Id = 7, Character = "生", Meaning = "Sinh ra, Sống", SinoVietnamese = "Sinh", Onyomi = "sei, shou", Kunyomi = "i-kiru, u-mu, nama", JlptLevel = 5, StrokeCount = 5 }
            );

            // 3. SEED VOCABULARY (Bảng gốc 3)
            modelBuilder.Entity<Vocabulary>().HasData(
                new Vocabulary { Id = 1, Word = "学生", Reading = "がくせい", Romaji = "gakusei", Meaning = "Học sinh, Sinh viên" }
            );

            // 4. SEED KANJI-RADICAL JOINS (Bảng trung gian)
            modelBuilder.Entity<KanjiRadical>().HasData(
                new KanjiRadical { KanjiId = 1, RadicalId = 72 }, // 日 contains 日 (Radical 72)
                new KanjiRadical { KanjiId = 2, RadicalId = 74 }, // 月 contains 月 (Radical 74)
                new KanjiRadical { KanjiId = 3, RadicalId = 85 }, // 水 contains 水 (Radical 85)
                new KanjiRadical { KanjiId = 4, RadicalId = 86 }, // 火 contains 火 (Radical 86)
                new KanjiRadical { KanjiId = 5, RadicalId = 75 }, // 木 contains 木 (Radical 75)
                new KanjiRadical { KanjiId = 6, RadicalId = 39 }, // 学 contains 子 (Radical 39)
                new KanjiRadical { KanjiId = 7, RadicalId = 100 } // 生 contains 生 (Radical 100)
            );

            // 5. SEED KANJI-VOCABULARY JOINS (Bảng trung gian)
            modelBuilder.Entity<KanjiVocabulary>().HasData(
                new KanjiVocabulary { KanjiId = 6, VocabularyId = 1 },
                new KanjiVocabulary { KanjiId = 7, VocabularyId = 1 }
            );
        }
    }
}