using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WEBCars.Data;
using WEBCars.Models;

namespace WEBCars.Controllers
{
    // Каталог автомобилей
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        // Конструктор - получает контекст базы данных
        public HomeController(ApplicationDbContext context)
        {
            _db = context; // ← ИНИЦИАЛИЗИРУЕМ поле
        }

        // ГЛАВНАЯ СТРАНИЦА - КАТАЛОГ
        public IActionResult Index(string sortOrder)
        {
            var cars = _db.Cars.Include(c => c.BodyType).AsQueryable();

            // Сортировка
            ViewBag.CurrentSort = sortOrder;

            switch (sortOrder)
            {
                case "year_desc":
                    cars = cars.OrderByDescending(c => c.Year);
                    break;
                case "year_asc":
                    cars = cars.OrderBy(c => c.Year);
                    break;
                case "name_desc":
                    cars = cars.OrderByDescending(c => c.ModelName);
                    break;
                case "name_asc":
                default:
                    cars = cars.OrderBy(c => c.ModelName);
                    break;
            }

            return View(cars.ToList());
        }

        // СТРАНИЦА ДОБАВЛЕНИЯ (GET)
        public IActionResult Create()
        {
            FillBodyTypes();
            return View(new Car());
        }

        // СТРАНИЦА ДОБАВЛЕНИЯ (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Car car)
        {
            if (ModelState.IsValid)
            {
                _db.Cars.Add(car);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            FillBodyTypes();
            return View(car);
        }

        // Заполняет выпадающий список типов кузова
        private void FillBodyTypes()
        {
            ViewBag.BodyTypes = new SelectList(
                _db.BodyTypes.OrderBy(b => b.Name).ToList(),
                "Id",
                "Name"
            );
        }

        // СТРАНИЦА ОШИБКИ (только один метод!)
        public IActionResult Error()
        {
            return View();
        }
    }
}