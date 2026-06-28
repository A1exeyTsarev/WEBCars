using System;
using System.ComponentModel.DataAnnotations;

namespace WEBCars.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле не может быть пустым")]
        [Url(ErrorMessage = "Некорректный формат ссылки")]
        [Display(Name = "Фотография автомобиля")]
        public string ImageUrl { get; set; } = "";

        [Required(ErrorMessage = "Поле не может быть пустым")]
        [MinLength(3, ErrorMessage = "Название должно содержать минимум 3 символа")]
        [Display(Name = "Полное название модели")]
        public string ModelName { get; set; } = "";

        [Required(ErrorMessage = "Поле не может быть пустым")]
        [Range(1900, 2026, ErrorMessage = "Год выпуска должен быть от 1900 до 2026")]
        [Display(Name = "Год выпуска")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Поле не может быть пустым")]
        [MinLength(10, ErrorMessage = "Описание должно содержать минимум 10 символов")]
        [Display(Name = "Краткое техническое описание")]
        public string Description { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Выберите тип кузова")]
        [Display(Name = "Тип кузова")]
        public int BodyTypeId { get; set; }

        public BodyType? BodyType { get; set; }

        [Display(Name = "Статус предложения")]
        public bool InStock { get; set; }
    }
}