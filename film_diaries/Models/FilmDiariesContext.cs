using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using film_diaries.Helpers;
using System.Collections.Generic;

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
                "Drama", "Romance", "Family", "Crime", "Mystery", "Medical Drama", "Biopic", "Historical",
                "Horror", "Documentary", "Musical", "Western", "War"
            };
            foreach (string g in genreNames)
                ctx.Genres.Add(new Genre { GenreName = g, GenreDescription = g });
            ctx.SaveChanges();

            // 2. İçerikler (Contents)
            var genreDict = ctx.Genres.ToDictionary(g => g.GenreName, g => g.GenreID);

            void AddContentItem(string title, int duration, string desc, string type, string access, int year, int month, int day, string poster, string studio, decimal price, string[] itemGenres, int[] episodesPerSeason = null)
            {
                var c = new Content
                {
                    ContentTitle = title,
                    ContentDuration = duration,
                    ContentDescription = desc,
                    ContentType = type,
                    ContentAccessType = access,
                    ContentReleaseDate = new DateTime(year, month, day),
                    PosterURL = poster,
                    MediaURL = "https://example.com" + Uri.EscapeDataString(title.ToLower().Replace(" ", "-")),
                    StudioName = studio,
                    ContentPrice = price
                };
                ctx.Contents.Add(c);
                ctx.SaveChanges();

                foreach (var gName in itemGenres)
                {
                    if (genreDict.ContainsKey(gName))
                        ctx.ContentGenres.Add(new ContentGenre { ContentID = c.ContentID, GenreID = genreDict[gName] });
                }

                if (type == "Series" && episodesPerSeason != null)
                {
                    for (int s = 0; s < episodesPerSeason.Length; s++)
                        for (int e = 1; e <= episodesPerSeason[s]; e++)
                            ctx.Episodes.Add(new Episode { ContentID = c.ContentID, SeasonNumber = s + 1, EpisodeNumber = e });
                }
            }
            // Sponsor film
            AddContentItem("10 Things I Hate About You", 97,
                "As soon as Cameron, a newbie at Padua High School, finds Bianca, he falls in love with her. However, to date Bianca, he must first get her older sister Kate, a mean feminist, to date someone.",
                "Movie", "Rent", 1999, 3, 31, "~/Content/images/background/sponsor.jpg", "Touchstone Pictures", 39.90m,
                new[] { "Comedy", "Romance" });

            // Marvel-Avengers
            AddContentItem("Spider-Man", 121, "Bitten by a genetically altered spider, Peter Parker gains spider-like abilities and vows to fight crime.", "Movie", "Subscription", 2002, 5, 3, "~/Content/images/yatay/spiderman.jpg", "Columbia Pictures, Marvel", 29.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man: No Way Home", 148, "With Spider-Man's identity now revealed, Peter asks Doctor Strange for help, unleashing the multiverse.", "Movie", "Rent", 2021, 12, 17, "~/Content/images/yatay/Spiderman_No_Way_Home.webp", "Marvel Studios, Columbia Pictures", 44.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man: Into the Spider-Verse", 117, "Teen Miles Morales becomes the Spider-Man of his universe and must join with five spider-powered individuals.", "Movie", "Subscription", 2018, 12, 14, "~/Content/images/yatay/Spiderman_Into_The_Spider_Verse.webp", "Sony Pictures Animation, Marvel", 34.90m, new[] { "Animation", "Action", "Science Fiction" });
            AddContentItem("Iron Man", 126, "After being held captive in an Afghan cave, billionaire engineer Tony Stark creates a unique weaponized suit of armor.", "Movie", "Subscription", 2008, 5, 2, "~/Content/images/yatay/IronMan.webp", "Marvel Studios, Paramount Pictures", 29.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Avengers: Age of Ultron", 141, "When Tony Stark and Bruce Banner try to jump-start a dormant peacekeeping program called Ultron, things go horribly wrong.", "Movie", "Subscription", 2015, 5, 1, "~/Content/images/yatay/Avengers_Age_of_Ultron.webp", "Marvel Studios, Walt Disney Pictures", 34.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Doctor Strange", 115, "While on a journey of physical and spiritual healing, a brilliant neurosurgeon is drawn into the world of the mystic arts.", "Movie", "Subscription", 2016, 11, 4, "~/Content/images/yatay/Doctor_Strange.webp", "Marvel Studios, Walt Disney", 34.90m, new[] { "Action", "Fantasy", "Adventure" });
            AddContentItem("Guardians of the Galaxy Vol. 2", 136, "The Guardians struggle to keep together as a team while dealing with their personal family issues.", "Movie", "Subscription", 2017, 5, 5, "~/Content/images/yatay/Guardians_of_the_Galaxy_2.webp", "Marvel Studios, Walt Disney Pictures", 34.90m, new[] { "Action", "Comedy", "Science Fiction" });

            // Harry Potter Serisi
            AddContentItem("Harry Potter and the Sorcerer's Stone", 152, "An orphaned boy enrolls in a school of wizardry, where he learns the truth about himself, his family and the terrible evil.", "Movie", "Subscription", 2001, 11, 16, "~/Content/images/yatay/HarryPotter _nd_the_Sorcerers_Stone.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Family" });
            AddContentItem("Harry Potter and the Chamber of Secrets", 161, "An ancient prophecy seems to be coming true when a mysterious presence begins stalking the corridors of a school of magic.", "Movie", "Subscription", 2002, 11, 15, "~/Content/images/yatay/HarryPotter_and_the_Chamber_of_Secrets.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Family" });
            AddContentItem("Harry Potter and the Prisoner of Azkaban", 142, "Harry Potter, Ron and Hermione return to Hogwarts School of Witchcraft and Wizardry for their third year of study.", "Movie", "Subscription", 2004, 6, 4, "~/Content/images/yatay/HarryPotter_and_the_Prisoner_of_Azkaban.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Family" });
            AddContentItem("Harry Potter and the Goblet of Fire", 157, "Harry Potter finds himself competing in a hazardous tournament between rival schools of magic.", "Movie", "Subscription", 2005, 11, 18, "~/Content/images/yatay/HarryPotter_and_the_Goblet_of_Fire.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Mystery" });
            AddContentItem("Harry Potter and the Deathly Hallows – Part 2", 130, "Harry, Ron, and Hermione search for Voldemort's remaining Horcruxes in their effort to destroy the Dark Lord.", "Movie", "Rent", 2011, 7, 15, "~/Content/images/yatay/HarryPotter_and_the_Deathly_Hallows_Part2.webp", "Warner Bros.", 39.90m, new[] { "Fantasy", "Adventure", "Action" });

            // Klasikler & Animasyon
            AddContentItem("Pirates of the Caribbean: The Curse of the Black Pearl", 143, "Blacksmith Will Turner teams up with eccentric pirate Captain Jack Sparrow to save his love from Jack's former pirate allies.", "Movie", "Subscription", 2003, 7, 9, "~/Content/images/yatay/Pirates_of_the_Caribbean_The_Curse_of_the_Black_Pearl.webp", "Walt Disney Pictures", 29.90m, new[] { "Adventure", "Fantasy", "Action" });
            AddContentItem("Star Wars: Episode IV - A New Hope", 121, "Luke Skywalker joins forces with a Jedi Knight, a cocky pilot, a Wookiee and two droids to save the galaxy.", "Movie", "Subscription", 1977, 5, 25, "~/Content/images/yatay/Star_Wars_Episode_IV_A_New_Hope.webp", "Lucasfilm", 29.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Spirited Away", 125, "During her family's move to the suburbs, a sullen 10-year-old girl wanders into a world ruled by gods, witches, and spirits.", "Movie", "Subscription", 2001, 7, 20, "~/Content/images/yatay/Ghibli_Spirited_Away.jpg", "Studio Ghibli", 29.90m, new[] { "Animation", "Fantasy", "Adventure" });
            AddContentItem("The Wind Rises", 126, "A look at the life of Jiro Horikoshi, the man who designed Japanese fighter planes during World War II.", "Movie", "Subscription", 2013, 7, 20, "~/Content/images/yatay/Ghibli_The_Wind_Rises.jpg", "Studio Ghibli", 29.90m, new[] { "Animation", "Biopic", "Drama" });


            // Diziler
            AddContentItem("The Queen's Gambit", 55, "Orphaned at the tender age of nine, prodigious introvert Beth Harmon discovers and masters the game of chess in 1960s USA.", "Series", "Subscription", 2020, 10, 23, "~/Content/images/yatay/Series_The_Queens_Gambit.webp", "Flitcraft, Netflix", 0m, new[] { "Historical", "Biopic", "Drama" }, new[] { 7 });
            AddContentItem("The Lord of the Rings: The Rings of Power", 65, "Epic drama set thousands of years before the events of J.R.R. Tolkien's The Hobbit and The Lord of the Rings.", "Series", "Subscription", 2022, 9, 1, "~/Content/images/yatay/The_Hobbit_An_Unexpected_Journey.webp", "Amazon Studios", 0m, new[] { "Fantasy", "Adventure", "Drama" }, new[] { 8, 8 });
            AddContentItem("Arcane", 42, "Set in Utopian Piltover and the oppressed underground of Zaun, the story follows the origins of two iconic League of Legends champions.", "Series", "Subscription", 2021, 11, 6, "~/Content/images/yatay/Series_Arcane.webp", "Fortiche, Riot Games", 0m, new[] { "Animation", "Action", "Fantasy" }, new[] { 9, 9 });
            AddContentItem("Avatar: The Last Airbender", 24, "In a war-torn world of elemental magic, a young boy reawakens to undertake a dangerous mystic quest to fulfill his destiny as the Avatar.", "Series", "Subscription", 2005, 2, 21, "~/Content/images/yatay/Series_Avatar_The_Last_Airbender.webp", "Nickelodeon", 0m, new[] { "Animation", "Adventure", "Fantasy" }, new[] { 20, 20, 21 });
            AddContentItem("Stranger Things", 50, "When a young boy vanishes, a small town uncovers a mystery involving secret experiments, terrifying supernatural forces and one strange little girl.", "Series", "Subscription", 2016, 7, 15, "~/Content/images/yatay/Series_Stranger_Things.webp", "21 Laps Entertainment, Netflix", 0m, new[] { "Science Fiction", "Horror", "Drama" }, new[] { 8, 9, 8, 9 });
            AddContentItem("Black Mirror", 60, "An anthology series exploring a twisted, high-tech multiverse where humanity's greatest innovations and darkest instincts collide.", "Series", "Subscription", 2011, 12, 4, "~/Content/images/yatay/Series_Black_Mirror.webp", "Zeppotron, Netflix", 0m, new[] { "Science Fiction", "Thriller", "Drama" }, new[] { 3, 4, 6, 6, 3, 5 });
            AddContentItem("The Office", 22, "A mockumentary on a group of typical office workers, where the workday consists of ego clashes, inappropriate behavior, and tedium.", "Series", "Subscription", 2005, 3, 24, "~/Content/images/yatay/Series_The_Office.webp", "Deedle-Dee Productions, Universal Television", 0m, new[] { "Comedy", "Sitcom" }, new[] { 6, 22, 25, 19, 28, 26, 26, 24, 25 });
            AddContentItem("Friends", 22, "Follows the personal and professional lives of six twenty to thirty year-old friends living in the Manhattan borough of New York City.", "Series", "Subscription", 1994, 9, 22, "~/Content/images/yatay/Series_Friends.webp", "Bright/Kauffman/Crane, Warner Bros.", 0m, new[] { "Comedy", "Sitcom", "Romance" }, new[] { 24, 24, 25, 24, 24, 25, 24, 24, 24, 18 });
            AddContentItem("Breaking Bad", 48, "A chemistry teacher diagnosed with inoperable lung cancer turns to manufacturing and selling methamphetamine with a former student.", "Series", "Subscription", 2008, 1, 20, "~/Content/images/yatay/Series_Breaking_Bad.webp", "High Bridge, Sony Pictures Television", 0m, new[] { "Crime", "Drama", "Thriller" }, new[] { 7, 13, 13, 13, 16 });
            AddContentItem("Game of Thrones", 57, "Nine noble families fight for control over the lands of Westeros, while an ancient enemy returns after being dormant for millennia.", "Series", "Subscription", 2011, 4, 17, "~/Content/images/yatay/Series_Game_of_Thrones.webp", "HBO, Bighead Littlehead", 0m, new[] { "Fantasy", "Drama", "Adventure" }, new[] { 10, 10, 10, 10, 10, 10, 7, 6 });
            AddContentItem("Rick and Morty", 23, "An animated series that follows the exploits of a super scientist and his not-so-bright grandson.", "Series", "Subscription", 2013, 12, 2, "~/Content/images/yatay/Series_Rick_and_Morty.webp", "Adult Swim, Williams Street", 0m, new[] { "Animation", "Science Fiction", "Comedy" }, new[] { 11, 10, 10, 10, 10, 10, 10 });
            AddContentItem("Dexter", 53, "He's smart. He's lovable. He's Dexter Morgan, America's favorite serial killer, who spends his days solving crimes and nights committing them.", "Series", "Subscription", 2006, 10, 1, "~/Content/images/yatay/Series_Dexter.webp", "Showtime, John Goldwyn Productions", 0m, new[] { "Crime", "Drama", "Mystery" }, new[] { 12, 12, 12, 12, 12, 12, 12, 12 });
            AddContentItem("High Potential", 44, "A single mom with an exceptional mind helps solve an unsolvable crime when she rearranges some evidence during her shift as a cleaner.", "Series", "Subscription", 2024, 9, 17, "~/Content/images/yatay/Series_High_Potential.webp", "ABC Signature, Goddard Textiles", 0m, new[] { "Crime", "Comedy", "Drama" }, new[] { 13 });
            AddContentItem("Lucifer", 45, "Lucifer Morningstar has decided he's had enough of being the dutiful servant in Hell and decides to spend some time on Earth.", "Series", "Subscription", 2016, 1, 25, "~/Content/images/yatay/Series_Lucifer.webp", "Jerry Bruckheimer Television, Warner Bros.", 0m, new[] { "Fantasy", "Crime", "Drama" }, new[] { 13, 18, 26, 10, 16, 10 });
            AddContentItem("Good Omens", 55, "A tale of the bungling of Armageddon features an angel, a demon, an eleven-year-old Antichrist, and a witch-finding sergeant.", "Series", "Subscription", 2019, 5, 31, "~/Content/images/yatay/Series_Good_Omens.webp", "Amazon Studios, BBC Studios", 0m, new[] { "Fantasy", "Comedy" }, new[] { 6, 6 });
            AddContentItem("House", 44, "An antisocial maverick doctor who specializes in diagnostic medicine does whatever it takes to solve puzzling cases that come his way.", "Series", "Subscription", 2004, 11, 16, "~/Content/images/yatay/Series_House.webp", "Heel and Toe Films, Universal Television", 0m, new[] { "Medical Drama", "Mystery", "Drama" }, new[] { 22, 24, 24, 16, 24, 22, 23, 22 });
            AddContentItem("Severance", 50, "Mark leads a team of office workers whose memories have been surgically divided between their work and personal lives.", "Series", "Subscription", 2022, 2, 18, "https://placehold.co", "Red Hour Productions, Apple TV+", 0m, new[] { "Science Fiction", "Thriller", "Drama" }, new[] { 9, 10 });
            AddContentItem("Succession", 60, "The Roy family is known for controlling the biggest media and entertainment company in the world, and their world changes when their father steps down.", "Series", "Subscription", 2018, 6, 3, "https://placehold.co", "Gary Sanchez Productions, HBO", 0m, new[] { "Drama" }, new[] { 10, 10, 9, 10 });
            AddContentItem("The Crown", 58, "Follows the political rivalries and romance of Queen Elizabeth II's reign and the events that shaped the second half of the twentieth century.", "Series", "Subscription", 2016, 11, 4, "https://placehold.co", "Left Bank Pictures, Sony Pictures Television", 0m, new[] { "Historical", "Drama" }, new[] { 10, 10, 10, 10, 10, 10 });
            AddContentItem("The Witcher", 60, "Geralt of Rivia, a solitary monster hunter, struggles to find his place in a world where people often prove more wicked than beasts.", "Series", "Subscription", 2019, 12, 20, "https://placehold.co", "Hivemind, Netflix", 0m, new[] { "Fantasy", "Adventure", "Action" }, new[] { 8, 8, 8 });
            AddContentItem("The Mandalorian", 40, "The travels of a lone bounty hunter in the outer reaches of the galaxy, far from the authority of the New Republic.", "Series", "Subscription", 2019, 11, 12, "~/Content/images/yatay/Star_Wars_Episode_IV_A_New_Hope.webp", "Lucasfilm, Disney+", 0m, new[] { "Science Fiction", "Adventure", "Action" }, new[] { 8, 8, 8 });
            AddContentItem("Sherlock", 88, "A modern update finds the famous sleuth and his doctor partner solving crime in 21st century London.", "Series", "Subscription", 2010, 7, 25, "https://placehold.co", "Hartswood Films, BBC Wales", 0m, new[] { "Crime", "Mystery", "Drama" }, new[] { 3, 3, 3, 3 });
            AddContentItem("Chernobyl", 65, "In April 1986, an explosion at the Chernobyl nuclear power plant in the Union of Soviet Socialist Republics becomes one of the world's worst man-made catastrophes.", "Series", "Subscription", 2019, 5, 6, "https://placehold.co", "Sister Pictures, HBO", 0m, new[] { "Historical", "Biopic", "Drama" }, new[] { 5 });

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

            // 4. Kullanıcılar ve Admin (Users & Admins)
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

            // 5. Abonelikler ve Satın Almalar (Subscriptions & Purchases)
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

            // 6. İzleme Listesi ve İzleme Geçmişi (WatchList & WatchHistory)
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

            // 7. Bildirimler (Notifications & UserNotifications)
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