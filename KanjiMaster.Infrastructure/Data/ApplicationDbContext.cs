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

            // Configure Many-to-Many relationship for Kanji and Radicals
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

            // Configure Vocabulary entity
            modelBuilder.Entity<Vocabulary>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Word).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Romaji).HasMaxLength(100).IsRequired();

                // Index Romaji for fast lookup later
                entity.HasIndex(e => e.Romaji);
            });

            // Configure Many-to-Many relationship for Kanji and Vocabularies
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

            // 1. SEED RADICALS FROM EXTERNAL SEEDER
            modelBuilder.Entity<Radical>().HasData(RadicalSeeder.GetKangxiRadicals());

            // 2. SEED KANJIS (Summoning the new N5 Kanji list)
            modelBuilder.Entity<Kanji>().HasData(KanjiN5Seeder.GetN5Kanjis());

            // 3. SEED VOCABULARY
            modelBuilder.Entity<Vocabulary>().HasData(
                new Vocabulary { Id = 1, Word = "学生", Reading = "がくせい", Romaji = "gakusei", Meaning = "Student" }
            );

            // IMPORTANT NOTE: 
            // The old seed data for KanjiRadical and KanjiVocabulary has been removed.
            // Because we deleted the old 7 Kanjis, the old IDs (like KanjiId = 6) no longer exist or point to different characters.
            // Keeping the old joins would cause a Foreign Key constraint violation during database update.
            // We will re-establish these connections later when the data stabilizes.
        }
    }
}