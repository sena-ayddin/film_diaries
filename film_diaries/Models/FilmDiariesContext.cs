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
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<ContentGenre> ContentGenres { get; set; }
        public DbSet<UserCard> UserCards { get; set; }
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

            // Spiderman
            AddContentItem("Spider-Man", 121, "Bitten by a genetically altered spider, Peter Parker gains spider-like abilities and vows to fight crime.", "Movie", "Subscription", 2002, 5, 3, "~/Content/images/yatay/spiderman.jpg", "Columbia Pictures, Marvel", 29.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man 2", 127, "Peter Parker struggles to balance his personal life with his duties as Spider-Man while facing Doctor Octopus.", "Movie", "Subscription", 2004, 6, 30, "~/Content/images/yatay/Spiderman_2004_3.webp", "Columbia Pictures, Marvel", 29.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man 3", 139, "A strange black entity from another world bonds with Peter Parker and causes inner turmoil.", "Movie", "Rent", 2007, 5, 4, "~/Content/images/yatay/Spiderman_2007_5.webp", "Columbia Pictures, Marvel", 34.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man: Homecoming", 133, "Peter Parker balances his life as an ordinary high school student in Queens with his superhero alter-ego.", "Movie", "Subscription", 2017, 7, 7, "~/Content/images/yatay/Spiderman_Homecoming.webp", "Marvel Studios, Columbia Pictures", 34.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man: Far From Home", 129, "Following the events of Endgame, Spider-Man must step up to take on new threats in a world that has changed forever.", "Movie", "Subscription", 2019, 7, 2, "~/Content/images/yatay/Spiderman_Far_From_Home.webp", "Marvel Studios, Columbia Pictures", 34.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man: No Way Home", 148, "With Spider-Man's identity now revealed, Peter asks Doctor Strange for help, unleashing the multiverse.", "Movie", "Rent", 2021, 12, 17, "~/Content/images/yatay/Spiderman_No_Way_Home.webp", "Marvel Studios, Columbia Pictures", 44.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Spider-Man: Into the Spider-Verse", 117, "Teen Miles Morales becomes the Spider-Man of his universe and must join with five spider-powered individuals.", "Movie", "Subscription", 2018, 12, 14, "~/Content/images/yatay/Spiderman_Into_The_Spider_Verse.webp", "Sony Pictures Animation, Marvel", 34.90m, new[] { "Animation", "Action", "Science Fiction" });
            AddContentItem("Spider-Man: Across the Spider-Verse", 140, "Miles Morales catapults across the Multiverse, where he encounters a team of Spider-People.", "Movie", "Rent", 2023, 6, 2, "~/Content/images/yatay/Spiderman_Across_The_Spider_Verse.webp", "Sony Pictures Animation, Marvel", 39.90m, new[] { "Animation", "Action", "Science Fiction" });

            // Marvel-Avengers
            AddContentItem("Iron Man", 126, "After being held captive in an Afghan cave, billionaire engineer Tony Stark creates a unique weaponized suit of armor.", "Movie", "Subscription", 2008, 5, 2, "~/Content/images/yatay/IronMan.webp", "Marvel Studios, Paramount Pictures", 29.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Iron Man 2", 124, "With the world now aware of his identity as Iron Man, Tony Stark must contend with both his declining health and a vengeful mad man.", "Movie", "Subscription", 2010, 5, 7, "~/Content/images/yatay/IronMan_2.webp", "Marvel Studios, Paramount Pictures", 29.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Iron Man 3", 130, "When Tony Stark's world is torn apart by a formidable terrorist called the Mandarin, he starts an odyssey of rebuilding.", "Movie", "Subscription", 2013, 5, 3, "~/Content/images/yatay/IronMan_3.webp", "Marvel Studios, Walt Disney Pictures", 29.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Captain America: The First Avenger", 124, "Steve Rogers, a rejected military soldier, transforms into Captain America after taking a dose of a Super-Soldier serum.", "Movie", "Subscription", 2011, 7, 22, "~/Content/images/yatay/Captain_America_The_First_Avenger.webp", "Marvel Studios, Paramount Pictures", 29.90m, new[] { "Action", "Adventure", "Science Fiction" });
            AddContentItem("Captain America: The Winter Soldier", 136, "As Steve Rogers struggles to embrace his role in the modern world, he teams up with Black Widow to battle a shadowy assassin.", "Movie", "Subscription", 2014, 4, 4, "~/Content/images/yatay/Captain_America_The_Winter_Soldier.webp", "Marvel Studios, Walt Disney", 34.90m, new[] { "Action", "Thriller", "Science Fiction" });
            AddContentItem("The Avengers", 143, "Earth's mightiest heroes must come together and learn to fight as a team to stop Loki and his alien army.", "Movie", "Subscription", 2012, 5, 4, "~/Content/images/yatay/The_Avengers.webp", "Marvel Studios, Walt Disney Pictures", 34.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Avengers: Age of Ultron", 141, "When Tony Stark and Bruce Banner try to jump-start a dormant peacekeeping program called Ultron, things go horribly wrong.", "Movie", "Subscription", 2015, 5, 1, "~/Content/images/yatay/Avengers_Age_of_Ultron.webp", "Marvel Studios, Walt Disney Pictures", 34.90m, new[] { "Action", "Science Fiction", "Adventure" });
            AddContentItem("Doctor Strange", 115, "While on a journey of physical and spiritual healing, a brilliant neurosurgeon is drawn into the world of the mystic arts.", "Movie", "Subscription", 2016, 11, 4, "~/Content/images/yatay/Doctor_Strange.webp", "Marvel Studios, Walt Disney", 34.90m, new[] { "Action", "Fantasy", "Adventure" });
            AddContentItem("Guardians of the Galaxy", 121, "A group of intergalactic criminals must pull together to stop a fanatical warrior with plans to purge the universe.", "Movie", "Subscription", 2014, 8, 1, "~/Content/images/yatay/Guardians_of_the_Galaxy.webp", "Marvel Studios, Walt Disney Pictures", 34.90m, new[] { "Action", "Comedy", "Science Fiction" });
            AddContentItem("Guardians of the Galaxy Vol. 2", 136, "The Guardians struggle to keep together as a team while dealing with their personal family issues.", "Movie", "Subscription", 2017, 5, 5, "~/Content/images/yatay/Guardians_of_the_Galaxy_2.webp", "Marvel Studios, Walt Disney Pictures", 34.90m, new[] { "Action", "Comedy", "Science Fiction" });
            AddContentItem("Captain Marvel", 124, "Carol Danvers becomes one of the universe's most powerful heroes when Earth is caught in the middle of a galactic war.", "Movie", "Subscription", 2019, 3, 8, "~/Content/images/yatay/Captain_Marvel.webp", "Marvel Studios, Walt Disney", 34.90m, new[] { "Action", "Science Fiction", "Adventure" });

            // Harry Potter
            AddContentItem("Harry Potter and the Sorcerer's Stone", 152, "An orphaned boy enrolls in a school of wizardry, where he learns the truth about himself, his family and the terrible evil.", "Movie", "Subscription", 2001, 11, 16, "~/Content/images/yatay/HarryPotter _nd_the_Sorcerers_Stone.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Family" });
            AddContentItem("Harry Potter and the Chamber of Secrets", 161, "An ancient prophecy seems to be coming true when a mysterious presence begins stalking the corridors of a school of magic.", "Movie", "Subscription", 2002, 11, 15, "~/Content/images/yatay/HarryPotter_and_the_Chamber_of_Secrets.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Family" });
            AddContentItem("Harry Potter and the Prisoner of Azkaban", 142, "Harry Potter, Ron and Hermione return to Hogwarts School of Witchcraft and Wizardry for their third year of study.", "Movie", "Subscription", 2004, 6, 4, "~/Content/images/yatay/HarryPotter_and_the_Prisoner_of_Azkaban.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Family" });
            AddContentItem("Harry Potter and the Goblet of Fire", 157, "Harry Potter finds himself competing in a hazardous tournament between rival schools of magic.", "Movie", "Subscription", 2005, 11, 18, "~/Content/images/yatay/HarryPotter_and_the_Goblet_of_Fire.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Mystery" });
            AddContentItem("Harry Potter and the Order of the Phoenix", 138, "With their warning about Lord Voldemort's return scoffed at, Harry and Dumbledore are targeted by the Wizard authorities.", "Movie", "Subscription", 2007, 7, 11, "~/Content/images/yatay/HarryPotter_and_the_Order_of_the_Phoenix.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Mystery" });
            AddContentItem("Harry Potter and the Half-Blood Prince", 153, "As Harry Potter begins his sixth year at Hogwarts, he discovers an old book marked as 'the property of the Half-Blood Prince'.", "Movie", "Subscription", 2009, 7, 15, "~/Content/images/yatay/HarryPotter_and_the_HalfBlood_Prince.webp", "Warner Bros.", 34.90m, new[] { "Fantasy", "Adventure", "Family" });
            AddContentItem("Harry Potter and the Deathly Hallows – Part 1", 146, "As Harry, Ron and Hermione race against time and evil to destroy the Horcruxes, they uncover the existence of the Deathly Hallows.", "Movie", "Rent", 2010, 11, 19, "~/Content/images/yatay/HarryPotter_and_the_Deathly_Hallows_Part1.webp", "Warner Bros.", 39.90m, new[] { "Fantasy", "Adventure", "Drama" });
            AddContentItem("Harry Potter and the Deathly Hallows – Part 2", 130, "Harry, Ron, and Hermione search for Voldemort's remaining Horcruxes in their effort to destroy the Dark Lord.", "Movie", "Rent", 2011, 7, 15, "~/Content/images/yatay/HarryPotter_and_the_Deathly_Hallows_Part2.webp", "Warner Bros.", 39.90m, new[] { "Fantasy", "Adventure", "Action" });

            // Studio Ghibli
            AddContentItem("Spirited Away", 125, "During her family's move to the suburbs, a sullen 10-year-old girl wanders into a world ruled by gods, witches, and spirits.", "Movie", "Subscription", 2001, 7, 20, "~/Content/images/yatay/Ghibli_Spirited_Away.jpg", "Studio Ghibli", 29.90m, new[] { "Animation", "Fantasy", "Adventure" });
            AddContentItem("Howl's Moving Castle", 119, "When an unconfident young woman is cursed with an old body by a spiteful witch, her only chance of breaking the spell lies with a young wizard.", "Movie", "Subscription", 2004, 11, 20, "~/Content/images/yatay/Ghibli_Howls_Moving_Castle.jpg", "Studio Ghibli, Toho", 29.90m, new[] { "Animation", "Fantasy", "Adventure" });
            AddContentItem("My Neighbor Totoro", 86, "When two girls move to the country to be near their ailing mother, they have adventures with the wondrous forest spirits who live nearby.", "Movie", "Subscription", 1988, 4, 16, "~/Content/images/yatay/Ghibli_My_Neighbor_Totoro.jpg", "Studio Ghibli, Toho", 24.90m, new[] { "Animation", "Fantasy", "Family" });
            AddContentItem("The Cat Returns", 75, "After helping a cat, a seventeen-year-old girl finds herself involuntarily engaged to a cat Prince in a magical world.", "Movie", "Subscription", 2002, 7, 19, "~/Content/images/yatay/Ghibli_The_Cat_Returns.jpg", "Studio Ghibli, Toho", 24.90m, new[] { "Animation", "Fantasy", "Comedy" });
            AddContentItem("The Tale of the Princess Kaguya", 137, "Found inside a shining stalk of bamboo by an old bamboo cutter and his wife, a tiny girl grows rapidly into an exquisite young lady.", "Movie", "Subscription", 2013, 11, 23, "~/Content/images/yatay/Ghibli_The_Tale_of_the_Princess_Kaguya.jpg", "Studio Ghibli", 29.90m, new[] { "Animation", "Drama", "Fantasy" });
            AddContentItem("The Wind Rises", 126, "A look at the life of Jiro Horikoshi, the man who designed Japanese fighter planes during World War II.", "Movie", "Subscription", 2013, 7, 20, "~/Content/images/yatay/Ghibli_The_Wind_Rises.jpg", "Studio Ghibli", 29.90m, new[] { "Animation", "Biopic", "Drama" });
            AddContentItem("Princess Mononoke", 133, "On a journey to find the cure for a Tatarigami's curse, Ashitaka finds himself in the middle of a war between the forest gods and Tatara.", "Movie", "Subscription", 1997, 7, 12, "~/Content/images/yatay/Ghibli_Princess_Mononoke.jpg", "Studio Ghibli", 29.90m, new[] { "Animation", "Action", "Fantasy" });
            AddContentItem("Castle in the Sky", 125, "A young boy and a girl with a magic crystal must race against pirates and foreign agents in a search for a legendary floating castle.", "Movie", "Subscription", 1986, 8, 2, "~/Content/images/yatay/Ghibli_Castle_in_the_Sky.jpg", "Studio Ghibli", 24.90m, new[] { "Animation", "Fantasy", "Adventure" });
            AddContentItem("Ponyo", 101, "A five-year-old boy develops a relationship with Ponyo, a young goldfish princess who longs to become a human after falling in love with him.", "Movie", "Subscription", 2008, 7, 19, "~/Content/images/yatay/Ghibli_Ponyo.jpg", "Studio Ghibli", 24.90m, new[] { "Animation", "Adventure", "Family" });

            // The Hobbit & Star Wars
            AddContentItem("The Hobbit: An Unexpected Journey", 169, "A reluctant Hobbit, Bilbo Baggins, sets out to the Lonely Mountain with a spirited group of dwarves to reclaim their mountain home.", "Movie", "Subscription", 2012, 12, 14, "~/Content/images/yatay/The_Hobbit_An_Unexpected_Journey.webp", "Warner Bros., New Line Cinema", 34.90m, new[] { "Fantasy", "Adventure" });
            AddContentItem("The Hobbit: The Battle of the Five Armies", 144, "Bilbo and company are forced to engage in a war against an array of combatants and keep the Lonely Mountain from falling into darkness.", "Movie", "Subscription", 2014, 12, 17, "~/Content/images/yatay/The_Hobbit_The_Battle_of_the_Five_Armies.webp", "Warner Bros., New Line Cinema", 34.90m, new[] { "Fantasy", "Adventure", "Action" });
            AddContentItem("Star Wars: Episode IV - A New Hope", 121, "Luke Skywalker joins forces with a Jedi Knight, a cocky pilot, a Wookiee and two droids to save the galaxy.", "Movie", "Subscription", 1977, 5, 25, "~/Content/images/yatay/Star_Wars_Episode_IV_A_New_Hope.webp", "Lucasfilm", 29.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode V - The Empire Strikes Back", 124, "After the Rebels are brutally overpowered by the Empire on the ice planet Hoth, Luke Skywalker begins Jedi training with Yoda.", "Movie", "Subscription", 1980, 5, 21, "~/Content/images/yatay/Star_Wars_Episode_V_The_Empire_Strikes_Back.webp", "Lucasfilm", 29.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode VI - Return of the Jedi", 131, "After rescuing Han Solo from Jabba the Hutt, the Rebels attempt to destroy the second Death Star.", "Movie", "Subscription", 1983, 5, 25, "~/Content/images/yatay/Star_Wars_Episode_VI_Return_of_the_Jedi.webp", "Lucasfilm", 29.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode I - The Phantom Menace", 136, "Two Jedi escape a hostile blockade to find allies and come across a young boy who may bring balance to the Force.", "Movie", "Subscription", 1999, 5, 19, "~/Content/images/yatay/Star_Wars_Episode_I_The_Phantom_Menace.webp", "Lucasfilm", 29.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode II - Attack of the Clones", 142, "Ten years after initially meeting, Anakin Skywalker shares a forbidden romance with Padmé Amidala.", "Movie", "Subscription", 2002, 5, 16, "~/Content/images/yatay/Star_Wars_Episode_II_Attack_of_the_Clones.webp", "Lucasfilm", 29.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode III - Revenge of the Sith", 140, "Three years into the Clone Wars, Anakin falls to the dark side of the Force and becomes Darth Vader.", "Movie", "Subscription", 2005, 5, 19, "~/Content/images/yatay/Star_Wars_Episode_III_Revenge_of_the_Sith.webp", "Lucasfilm", 34.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode VII - The Force Awakens", 138, "As a new threat to the galaxy rises, Rey, a desert scavenger, and Finn, an ex-stormtrooper, must join Han Solo and Chewbacca.", "Movie", "Subscription", 2015, 12, 18, "~/Content/images/yatay/Star_Wars_Episode_VII_The_Force_Awakens.webp", "Lucasfilm, Walt Disney Pictures", 34.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode VIII - The Last Jedi", 152, "The Star Wars saga continues as new heroes and galactic legends go on an epic adventure.", "Movie", "Subscription", 2017, 12, 15, "~/Content/images/yatay/Star_Wars_Episode_VIII_The_Last_Jedi.webp", "Lucasfilm, Walt Disney Pictures", 34.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Star Wars: Episode IX - The Rise of Skywalker", 141, "In the riveting conclusion of the landmark Skywalker saga, new legends will be born and the final battle for freedom is yet to come.", "Movie", "Rent", 2019, 12, 20, "~/Content/images/yatay/Star_Wars_Episode_IX_The_Rise_of_Skywalker.webp", "Lucasfilm, Walt Disney Pictures", 39.90m, new[] { "Science Fiction", "Action", "Adventure" });

            // Klasikler
            AddContentItem("Pirates of the Caribbean: The Curse of the Black Pearl", 143, "Blacksmith Will Turner teams up with eccentric pirate Captain Jack Sparrow to save his love from Jack's former pirate allies.", "Movie", "Subscription", 2003, 7, 9, "~/Content/images/yatay/Pirates_of_the_Caribbean_The_Curse_of_the_Black_Pearl.webp", "Walt Disney Pictures", 29.90m, new[] { "Adventure", "Fantasy", "Action" });
            AddContentItem("Inception", 148, "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea.", "Movie", "Rent", 2010, 7, 16, "~/Content/images/yatay/CN_Inception.webp", "Warner Bros., Legendary Pictures", 39.90m, new[] { "Science Fiction", "Action", "Adventure" });
            AddContentItem("Interstellar", 169, "When Earth becomes uninhabitable in the future, a farmer and ex-NASA pilot is tasked to pilot a spacecraft to find a new planet for humans.", "Movie", "Rent", 2014, 11, 7, "~/Content/images/yatay/CN_Interstellar.webp", "Paramount Pictures, Warner Bros.", 39.90m, new[] { "Science Fiction", "Drama", "Adventure" });
            AddContentItem("Oppenheimer", 180, "The story of American scientist J. Robert Oppenheimer and his role in the development of the atomic bomb.", "Movie", "Rent", 2023, 7, 21, "~/Content/images/yatay/CN_Oppenheimer.webp", "Universal Pictures, Syncopy", 49.90m, new[] { "Historical", "Biopic", "Drama" });

            // Animasyon
            AddContentItem("Ratatouille", 111, "A rat who can cook makes an unusual alliance with a young kitchen worker at a famous Paris restaurant.", "Movie", "Subscription", 2007, 6, 29, "~/Content/images/yatay/Pixar_Ratatouille.webp", "Pixar", 29.90m, new[] { "Animation", "Comedy", "Family" });
            AddContentItem("Up", 96, "78-year-old Carl Fredricksen travels to Paradise Falls in his house equipped with balloons, inadvertently taking a young stowaway.", "Movie", "Subscription", 2009, 5, 29, "~/Content/images/yatay/Pixar_Up.webp", "Pixar", 29.90m, new[] { "Animation", "Adventure", "Comedy" });
            AddContentItem("WALL-E", 98, "In the distant future, a small waste-collecting robot inadvertently embarks on a space journey that will ultimately decide the fate of mankind.", "Movie", "Subscription", 2008, 6, 27, "~/Content/images/yatay/Pixar_WALL_E.webp", "Pixar Animation Studios, Walt Disney", 29.90m, new[] { "Animation", "Science Fiction", "Family" });
            AddContentItem("Tangled", 100, "The magically long-haired Rapunzel has spent her entire life in a tower, but now that a runaway thief has stumbled upon her, she is about to discover the world.", "Movie", "Subscription", 2010, 11, 24, "~/Content/images/yatay/Disney_Tangled.webp", "Disney", 29.90m, new[] { "Animation", "Adventure", "Comedy" });
            AddContentItem("Big Hero 6", 102, "A special bond develops between plus-sized inflatable robot Baymax and prodigy Hiro Hamada, who team up with a group of friends.", "Movie", "Subscription", 2014, 11, 7, "~/Content/images/yatay/Disney_Big_Hero_6.webp", "Disney", 29.90m, new[] { "Animation", "Action", "Adventure" });
            
            // Diziler
            AddContentItem("The Queen's Gambit", 55, "Orphaned at the tender age of nine, prodigious introvert Beth Harmon discovers and masters the game of chess in 1960s USA.", "Series", "Subscription", 2020, 10, 23, "~/Content/images/yatay/Series_The_Queens_Gambit.webp", "Flitcraft, Netflix", 0m, new[] { "Historical", "Biopic", "Drama" }, new[] { 7 });
            AddContentItem("The Lord of the Rings: The Rings of Power", 65, "Epic drama set thousands of years before the events of J.R.R. Tolkien's The Hobbit and The Lord of the Rings.", "Series", "Subscription", 2022, 9, 1, "~/Content/images/yatay/The_Lord_of_the_Rings_The_Rings_of_Power.webp", "Amazon Studios", 0m, new[] { "Fantasy", "Adventure", "Drama" }, new[] { 8, 8 });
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
           
            ctx.SaveChanges();

            // 3. Diziler için Sezon ve Bölümler (Episodes)
            var contents = ctx.Contents.OrderBy(c => c.ContentID).ToList();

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
                    Role = "User",
                    CreatedAt = DateTime.Now.AddDays(-30 * (i + 1))
                });
            ctx.Users.Add(new User
                { 
                    UserName = "Admin",
                    UserEmail = "admin@example.com",
                    UserPasswordHash = hash,
                    Role = "Admin",
                    CreatedAt = DateTime.Now.AddYears(-1)
                });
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

            // Örnek Kullanıcı Kartları (SavedCard Tablosu)
            string[] banks = { "Garanti BBVA", "Yapı Kredi", "İş Bankası", "Akbank", "Ziraat Bankası", "QNB Finansbank" };
            string[] last4s = { "4582", "1903", "7741", "3320", "8814", "6095" };
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Role == "User")
                {
                    ctx.UserCards.Add(new UserCard
                    {
                        UserID = users[i].UserID,
                        Bank = banks[i % banks.Length],
                        Last4 = last4s[i % last4s.Length],
                        Expiry = "0" + ((i % 9) + 1) + "/28",
                        AddedAt = DateTime.Now.AddDays(-15)
                    });
                }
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
            int adminId = (int)ctx.Users.First(u => u.Role == "Admin").UserID;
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