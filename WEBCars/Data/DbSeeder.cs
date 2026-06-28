using System;
using System.Linq;
using WEBCars.Models;
using WEBCars.Data;

namespace WEBCars
{
    // Заполняет базу начальными данными при первом запуске.
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            // 1. Типы кузова
            if (!db.BodyTypes.Any())
            {
                db.BodyTypes.AddRange(
                    new BodyType { Name = "Седан" },
                    new BodyType { Name = "Универсал" },
                    new BodyType { Name = "Внедорожник" },
                    new BodyType { Name = "Купе" },
                    new BodyType { Name = "Хэтчбек" }
                );
                db.SaveChanges();
            }

            // 2. Автомобили с реальными фото
            if (!db.Cars.Any())
            {
                // Получаем ID типов кузова
                int sedan = db.BodyTypes.First(b => b.Name == "Седан").Id;
                int suv = db.BodyTypes.First(b => b.Name == "Внедорожник").Id;
                int coupe = db.BodyTypes.First(b => b.Name == "Купе").Id;
                int hatchback = db.BodyTypes.First(b => b.Name == "Хэтчбек").Id;
                int wagon = db.BodyTypes.First(b => b.Name == "Универсал").Id;

                db.Cars.AddRange(
                    // BMW X5 - Внедорожник
                    new Car
                    {
                        ModelName = "BMW X5",
                        Year = 2024,
                        Description = "3.0 л, 340 л.с., полный привод, 8-ступенчатый автомат, роскошный внедорожник",
                        ImageUrl = "https://static.abw.by/catalog/1650/08796f15-1a34-4b77-a420-0e7b4811a1c0.jpg",
                        BodyTypeId = suv,
                        InStock = false // Под заказ
                    },
                    // Toyota Camry - Седан
                    new Car
                    {
                        ModelName = "Toyota Camry",
                        Year = 2023,
                        Description = "2.5 л, 203 л.с., автоматическая КПП, передний привод, комфортный седан",
                        ImageUrl = "https://avatars.mds.yandex.net/i?id=394d81bf666b856efcb404032e40727f229df73c-5886736-images-thumbs&n=13",
                        BodyTypeId = sedan,
                        InStock = true // В наличии
                    },
                    // Porsche 911 - Купе
                    new Car
                    {
                        ModelName = "Porsche 911",
                        Year = 2022,
                        Description = "3.0 л, 385 л.с., задний привод, PDK, спортивное купе",
                        ImageUrl = "https://avatars.mds.yandex.net/i?id=573ba0183532046ef8be8b879870dd37_l-10247222-images-thumbs&n=13",
                        BodyTypeId = coupe,
                        InStock = true // В наличии
                    }
                    
                );
                db.SaveChanges();
            }
        }
    }
}