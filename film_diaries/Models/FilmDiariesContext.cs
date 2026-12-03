using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using film_diaries.Helpers;

namespace film_diaries.Models
{
    public class FilmDiariesContext : DbContext
    {
        static FilmDiariesContext()
        {
            Database.SetInitializer(new PreviewInitializer());
        }

        public FilmDiariesContext() : base("FilmDiariesContext") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<ContentGenre> ContentGenres { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<WatchList> WatchLists { get; set; }
        public DbSet<WatchListItem> WatchListItems { get; set; }
        public DbSet<WatchHistory> WatchHistories { get; set; }
        public DbSet<WatchHistoryItem> WatchHistoryItems { get; set; }
    }

    public class PreviewInitializer : DropCreateDatabaseIfModelChanges<FilmDiariesContext>
    {
        protected override void Seed(FilmDiariesContext ctx)
        {
            // 1. Türler (Genres)
            string[] genreNames =
            {
                "Action", "Science Fiction", "Adventure", "Animation", "Fantasy", "Sitcom", "Comedy", "Thriller",
                "Drama", "Romance", "Family", "Crime", "Mystery", "Medical Drama", "Biopic", "Historical"
            };
            foreach (string g in genreNames)
                ctx.Genres.Add(new Genre { GenreName = g, GenreDescription = g });
            ctx.SaveChanges();

            // 2. İçerikler (Contents)
            var sponsorFilm = new Content
            {
                ContentTitle = "10 Things I Hate About You",
                ContentDuration = 97, // 1h 37m
                ContentDescription = "As soon as Cameron, a newbie at Padua High School, finds Bianca, he falls in love with her. However, to date Bianca, he must first get her older sister Kate, a mean feminist, to date someone.",
                ContentType = "Movie",
                ContentAccessType = "Rent",
                ContentReleaseDate = new DateTime(1999, 3, 31),
                PosterURL = "~/Content/images/background/sponsor.jpg",
                MediaURL = "https://example.com",
                StudioName = "Touchstone Pictures",
                ContentPrice = 39.90m
            };
            ctx.Contents.Add(sponsorFilm);
            ctx.SaveChanges();

            // (Excel verileri gelene kadar geçici örnek içerikler)
            string[] titles = { "Night Harbor", "Paper Moons", "The Last Signal", "Glass Orchard", "Red Lantern", "Quiet Engines", "Salt and Ember", "Orbit Seven" };
            for (int i = 0; i < titles.Length; i++)
            {
                ctx.Contents.Add(new Content
                {
                    ContentTitle = titles[i],
                    ContentDuration = 90 + i * 7,
                    ContentDescription = "Sample description for " + titles[i],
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

            // 3. Diziler için Sezon ve Bölümler (Episodes)
            var contents = ctx.Contents.OrderBy(c => c.ContentID).ToList();
            foreach (var sc in contents.Where(c => c.ContentType == "Series"))
            {
                int[] perSeason = { 4, 3 };
                for (int s = 0; s < perSeason.Length; s++)
                    for (int e = 1; e <= perSeason[s]; e++)
                        ctx.Episodes.Add(new Episode { ContentID = sc.ContentID, SeasonNumber = s + 1, EpisodeNumber = e });
            }

            // 4. İçerik - Tür Eşleşmeleri (ContentGenre)
            var genres = ctx.Genres.OrderBy(g => g.GenreID).ToList();

            // Sponsor filmin gerçek türleri (Comedy / Romance)
            var comedyGenre = genres.FirstOrDefault(g => g.GenreName == "Comedy");
            var romanceGenre = genres.FirstOrDefault(g => g.GenreName == "Romance");
            if (comedyGenre != null) ctx.ContentGenres.Add(new ContentGenre { ContentID = sponsorFilm.ContentID, GenreID = comedyGenre.GenreID });
            if (romanceGenre != null) ctx.ContentGenres.Add(new ContentGenre { ContentID = sponsorFilm.ContentID, GenreID = romanceGenre.GenreID });

            // Diğer içerikler için otomatik tür ataması
            for (int i = 0; i < contents.Count; i++)
            {
                if (contents[i].ContentID == sponsorFilm.ContentID) continue;

                int a = i % genres.Count, b = (i * 3 + 5) % genres.Count;
                ctx.ContentGenres.Add(new ContentGenre { ContentID = contents[i].ContentID, GenreID = genres[a].GenreID });
                if (b != a)
                    ctx.ContentGenres.Add(new ContentGenre { ContentID = contents[i].ContentID, GenreID = genres[b].GenreID });
            }

            // 5. Kullanıcılar ve Admin (Users & Admins)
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

            // 6. Abonelikler ve Satın Almalar (Subscriptions & Purchases)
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

            // 7. İzleme Listesi ve İzleme Geçmişi (WatchList & WatchHistory)
            for (int i = 0; i < users.Count; i++)
            {
                var wl = new WatchList { UserID = users[i].UserID };
                ctx.WatchLists.Add(wl);

                var wh = new WatchHistory { UserID = users[i].UserID };
                ctx.WatchHistories.Add(wh);
                ctx.SaveChanges();

                ctx.WatchListItems.Add(new WatchListItem
                {
                    WatchListID = wl.WatchListID,
                    ContentID = contents[i % contents.Count].ContentID,
                    AddedAt = DateTime.Now.AddDays(-2)
                });

                ctx.WatchHistoryItems.Add(new WatchHistoryItem
                {
                    WatchHistoryID = wh.WatchHistoryID,
                    ContentID = contents[(i + 1) % contents.Count].ContentID,
                    Completed = false,
                    LastWatchedAt = DateTime.Now.AddHours(-5),
                    StoppedAt = 45,
                    SeasonNumber = contents[(i + 1) % contents.Count].ContentType == "Series" ? (int?)1 : null,
                    EpisodeNumber = contents[(i + 1) % contents.Count].ContentType == "Series" ? (int?)1 : null
                });
            }
            ctx.SaveChanges();

            // 8. Bildirimler (Notifications & UserNotifications)
            int adminId = ctx.Admins.First().AdminID;
            var n1 = new Notification { AdminID = adminId, Title = "Welcome to FilmDiaries", Message = "Thanks for joining us. Enjoy the catalog!", SendAt = DateTime.Now.AddDays(-5), Audience = "General" };
            var n2 = new Notification { AdminID = adminId, Title = "New releases this week", Message = "Check out the newest movies and series.", SendAt = DateTime.Now.AddDays(-2), Audience = "LoggedIn" };
            var n3 = new Notification { AdminID = adminId, Title = "Subscriber bonus", Message = "Subscribers get early access to new series.", SendAt = DateTime.Now.AddDays(-1), Audience = "Subscribed" };
            ctx.Notifications.Add(n1);
            ctx.Notifications.Add(n2);
            ctx.Notifications.Add(n3);
            ctx.SaveChanges();

            ctx.UserNotifications.Add(new UserNotification { NotificationID = n2.NotificationID, UserID = users[0].UserID, IsRead = false, ReadAt = null });
            ctx.SaveChanges();
        }
    }
}