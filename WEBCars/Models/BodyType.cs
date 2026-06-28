using System.Collections.Generic;
using WEBCars.Models;

namespace WEBCars.Models
{
    // Таблица "Типы кузова": седан, универсал, внедорожник, купе, хэтчбек
    public class BodyType
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        // Автомобили с этим типом кузова
        public List<Car> Cars { get; set; } = new List<Car>();
    }
}