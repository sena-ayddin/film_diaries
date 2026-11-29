// ============================================================================
// ADMIN SAYFALARINI YAZARKEN KULLANDIM MODELS BOŞ OLDUĞUNDAN AÇILMIYORDU
// İŞLEVSELLİĞİ YOK EMİN DEĞİLİM ZATEN CLAUDE YAPTI
// CİDDİYE ALMANIZA GEREK YOK YERİNE YAZDIĞINIZDA SİLEBİLİRSİNİZ DİREKT
// - SENA AYDIN 
// ============================================================================
/*
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using film_diaries.Helpers;

namespace film_diaries.Models
{
    [Table("User")]
    public class User
    {
        [Key] public long UserID { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string UserPasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    [Table("Admin")]
    public class Admin
    {
        [Key] public int AdminID { get; set; }
        public string AdminName { get; set; }
        public string AdminEmail { get; set; }
        public string AdminPasswordHash { get; set; }
    }

    [Table("Genre")]
    public class Genre
    {
        [Key] public int GenreID { get; set; }
        public string GenreName { get; set; }
        public string GenreDescription { get; set; }
    }

    [Table("Content")]
    public class Content
    {
        [Key] public long ContentID { get; set; }
        public string ContentTitle { get; set; }
        public int ContentDuration { get; set; }
        public string ContentDescription { get; set; }
        public string ContentType { get; set; }
        public string ContentAccessType { get; set; }
        public DateTime ContentReleaseDate { get; set; }
        public string PosterURL { get; set; }
        public string MediaURL { get; set; }
        // --- Task 2 tasarimindan gelen YENI alanlar (Sena Y.'den istenecek) ---
        public string StudioName { get; set; }
        public decimal ContentPrice { get; set; }
    }

    [Table("ContentGenre")]
    public class ContentGenre
    {
        [Key, Column(Order = 0)] public long ContentID { get; set; }
        [Key, Column(Order = 1)] public int GenreID { get; set; }
    }

    [Table("Subscription")]
    public class Subscription
    {
        [Key] public int SubscriptionID { get; set; }
        public long UserID { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public decimal MonthlyFee { get; set; }
        public string Status { get; set; }
    }

    [Table("Purchase")]
    public class Purchase
    {
        [Key] public int PurchaseID { get; set; }
        public long UserID { get; set; }
        public long ContentID { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchasePrice { get; set; }
    }

    // YENI tablo: dizilerin sezon/bolum yapisi
    [Table("Episode")]
    public class Episode
    {
        [Key, Column(Order = 0)] public long ContentID { get; set; }
        [Key, Column(Order = 1)] public int SeasonNumber { get; set; }
        [Key, Column(Order = 2)] public int EpisodeNumber { get; set; }
    }

    [Table("Notifications")]
    public class Notification
    {
        [Key] public int NotificationID { get; set; }
        public int AdminID { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime SendAt { get; set; }
        // YENI alan: "General", "LoggedIn" veya "Subscribed"
        public string Audience { get; set; }
    }

    [Table("UserNotification")]
    public class UserNotification
    {
        [Key, Column(Order = 0)] public int NotificationID { get; set; }
        [Key, Column(Order = 1)] public long UserID { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class FilmDiariesContext : DbContext
    {
        static FilmDiariesContext()
        {
            Database.SetInitializer(new PreviewInitializer());
        }

        // Web.config'te baglanti dizesi yoksa LocalDB'de "FilmDiariesContext" adli veritabani olusturulur.
        public FilmDiariesContext() : base("FilmDiariesContext") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<ContentGenre> ContentGenres { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }

    // Ornek veri: 16 tur, 8 icerik, 12 kullanici, 1 admin, abonelik ve kiralama kayitlari
    public class PreviewInitializer : DropCreateDatabaseIfModelChanges<FilmDiariesContext>
    {
        protected override void Seed(FilmDiariesContext ctx)
        {
            string[] genreNames =
            {
                "Action", "Science Fiction", "Adventure", "Animation", "Fantasy", "Sitcom", "Comedy", "Thriller",
                "Drama", "Romance", "Family", "Crime", "Mystery", "Medical Drama", "Biopic", "Historical"
            };
            foreach (string g in genreNames)
                ctx.Genres.Add(new Genre { GenreName = g, GenreDescription = g });
            ctx.SaveChanges();

            string[] titles = { "Night Harbor", "Paper Moons", "The Last Signal", "Glass Orchard", "Red Lantern", "Quiet Engines", "Salt and Ember", "Orbit Seven" };
            for (int i = 0; i < titles.Length; i++)
            {
                ctx.Contents.Add(new Content
                {
                    ContentTitle = titles[i],
                    ContentDuration = 90 + i * 7,
                    ContentDescription = "Onizleme icerigi",
                    ContentType = i % 3 == 0 ? "Series" : "Movie",
                    ContentAccessType = i % 2 == 0 ? "Rent" : "Subscription",
                    ContentReleaseDate = new DateTime(2020 + i % 6, 1 + i, 10),
                    PosterURL = "https://placehold.co/200x300/812154/F5F0E8?text=" + Uri.EscapeDataString(titles[i]),
                    MediaURL = "https://example.com/video/" + (i + 1),
                    StudioName = "Studio " + (i + 1),
                    ContentPrice = 29.90m
                });
            }
            ctx.SaveChanges();

            var contents = ctx.Contents.OrderBy(c => c.ContentID).ToList();
            foreach (var sc in contents.Where(c => c.ContentType == "Series"))
            {
                int[] perSeason = { 4, 3 };
                for (int s = 0; s < perSeason.Length; s++)
                    for (int e = 1; e <= perSeason[s]; e++)
                        ctx.Episodes.Add(new Episode { ContentID = sc.ContentID, SeasonNumber = s + 1, EpisodeNumber = e });
            }
            var genres = ctx.Genres.OrderBy(g => g.GenreID).ToList();
            for (int i = 0; i < contents.Count; i++)
            {
                int a = i % genres.Count, b = (i * 3 + 5) % genres.Count;
                ctx.ContentGenres.Add(new ContentGenre { ContentID = contents[i].ContentID, GenreID = genres[a].GenreID });
                if (b != a)
                    ctx.ContentGenres.Add(new ContentGenre { ContentID = contents[i].ContentID, GenreID = genres[b].GenreID });
            }

            string hash = PasswordHasher.Hash("Password1");
            string[] names = { "Elif Kaya", "Mert Yilmaz", "Zeynep Arslan", "Can Demir", "Deniz Celik", "Burak Sahin",
                               "Selin Aydin", "Ece Koc", "Emre Polat", "Ayse Yildiz", "Kerem Aksoy", "Naz Gunes" };
            for (int i = 0; i < names.Length; i++)
                ctx.Users.Add(new User
                {
                    UserName = names[i],
                    UserEmail = "user" + (i + 1) + "@example.com",
                    UserPasswordHash = hash,
                    CreatedAt = DateTime.Now.AddDays(-30 * (i + 1))
                });
            ctx.Admins.Add(new Admin { AdminName = "Admin", AdminEmail = "admin@example.com", AdminPasswordHash = hash });
            ctx.SaveChanges();

            var users = ctx.Users.OrderBy(u => u.UserID).ToList();
            for (int i = 0; i < users.Count; i++)
            {
                if (i % 3 != 2)
                {
                    DateTime start = DateTime.Now.AddMonths(-(i % 6 + 1));
                    ctx.Subscriptions.Add(new Subscription
                    {
                        UserID = users[i].UserID,
                        StartAt = start,
                        EndAt = start.AddMonths(6),
                        CancelledAt = null,
                        MonthlyFee = 99.99m,
                        Status = i % 4 == 0 ? "Cancelled" : "Active"
                    });
                }
                for (int k = 0; k <= i % 5; k++)
                    ctx.Purchases.Add(new Purchase
                    {
                        UserID = users[i].UserID,
                        ContentID = contents[(i + k) % contents.Count].ContentID,
                        PurchaseDate = DateTime.Now.AddDays(-(i + k)),
                        PurchasePrice = 29.90m + k * 5
                    });
            }
            ctx.SaveChanges();

            int adminId = ctx.Admins.First().AdminID;
            ctx.Notifications.Add(new Notification { AdminID = adminId, Title = "Welcome to FilmDiaries", Message = "Thanks for joining us. Enjoy the catalog!", SendAt = DateTime.Now.AddDays(-5), Audience = "General" });
            ctx.Notifications.Add(new Notification { AdminID = adminId, Title = "New releases this week", Message = "Check out the newest movies and series.", SendAt = DateTime.Now.AddDays(-2), Audience = "LoggedIn" });
            ctx.Notifications.Add(new Notification { AdminID = adminId, Title = "Subscriber bonus", Message = "Subscribers get early access to new series.", SendAt = DateTime.Now.AddDays(-1), Audience = "Subscribed" });
            ctx.SaveChanges();
        }
    }
}
*/