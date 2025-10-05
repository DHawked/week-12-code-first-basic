using Microsoft.EntityFrameworkCore;
using PatikaCodeFirst.Models;

namespace PatikaCodeFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Patika Code First Yaklaşımı ile Veri Tabanı Oluşturma");
            Console.WriteLine("==================================================");

            try
            {
                using (var context = new PatikaFirstDbContext())
                {
                    // Veritabanını oluştur
                    context.Database.EnsureCreated();
                    Console.WriteLine("Veritabanı başarıyla oluşturuldu!");

                    // Örnek film verilerini ekle
                    if (!context.Movies.Any())
                    {
                        var movies = new List<Movie>
                        {
                            new Movie { Title = "The Dark Knight", Genre = "Action", ReleaseYear = 2008 },
                            new Movie { Title = "Inception", Genre = "Sci-Fi", ReleaseYear = 2010 },
                            new Movie { Title = "Pulp Fiction", Genre = "Crime", ReleaseYear = 1994 },
                            new Movie { Title = "The Shawshank Redemption", Genre = "Drama", ReleaseYear = 1994 },
                            new Movie { Title = "Forrest Gump", Genre = "Drama", ReleaseYear = 1994 }
                        };

                        context.Movies.AddRange(movies);
                        Console.WriteLine("Örnek film verileri eklendi!");
                    }

                    // Örnek oyun verilerini ekle
                    if (!context.Games.Any())
                    {
                        var games = new List<Game>
                        {
                            new Game { Name = "The Witcher 3", Platform = "PC", Rating = 9.5m },
                            new Game { Name = "Red Dead Redemption 2", Platform = "PlayStation", Rating = 9.0m },
                            new Game { Name = "Cyberpunk 2077", Platform = "PC", Rating = 7.5m },
                            new Game { Name = "God of War", Platform = "PlayStation", Rating = 9.2m },
                            new Game { Name = "Halo Infinite", Platform = "Xbox", Rating = 8.5m }
                        };

                        context.Games.AddRange(games);
                        Console.WriteLine("Örnek oyun verileri eklendi!");
                    }

                    context.SaveChanges();
                    Console.WriteLine("Tüm veriler başarıyla kaydedildi!");

                    // Verileri listele
                    Console.WriteLine("\n=== FİLMLER ===");
                    var movies = context.Movies.ToList();
                    foreach (var movie in movies)
                    {
                        Console.WriteLine($"ID: {movie.Id}, Başlık: {movie.Title}, Tür: {movie.Genre}, Yıl: {movie.ReleaseYear}");
                    }

                    Console.WriteLine("\n=== OYUNLAR ===");
                    var games = context.Games.ToList();
                    foreach (var game in games)
                    {
                        Console.WriteLine($"ID: {game.Id}, İsim: {game.Name}, Platform: {game.Platform}, Puan: {game.Rating}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata oluştu: {ex.Message}");
            }

            Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
