using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.DTOs
{
    public class CreateSupplierDto
    {
        [Required(ErrorMessage = "Название компании обязательно")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов")]
        public string Name { get; set; }

        [StringLength(100, ErrorMessage = "Имя контактного лица не должно превышать 100 символов")]
        public string ContactPerson { get; set; }

        [Phone(ErrorMessage = "Некорректный номер телефона")]
        public string Phone { get; set; }

        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; }

        public string Address { get; set; }

        [StringLength(20, ErrorMessage = "ИНН не должен превышать 20 символов")]
        public string Inn { get; set; }

        [StringLength(20, ErrorMessage = "КПП не должен превышать 20 символов")]
        public string Kpp { get; set; }

        public string BankDetails { get; set; }

        [Range(0, 365, ErrorMessage = "Отсрочка платежа должна быть от 0 до 365 дней")]
        public int PaymentDelayDays { get; set; }

        public string DeliveryTerms { get; set; }

        [Range(0, 1000000, ErrorMessage = "Минимальная сумма заказа должна быть от 0 до 1 000 000")]
        public decimal MinOrderAmount { get; set; }

        [Range(0, 100, ErrorMessage = "Скидка должна быть от 0 до 100%")]
        public decimal Discount { get; set; }

        [Range(1, 5, ErrorMessage = "Рейтинг должен быть от 1 до 5")]
        public int Rating { get; set; } = 3;

        public string Notes { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateSupplierDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; }

        [StringLength(100)]
        public string ContactPerson { get; set; }

        [Phone]
        public string Phone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Address { get; set; }
        public string Inn { get; set; }
        public string Kpp { get; set; }
        public string BankDetails { get; set; }
        public int PaymentDelayDays { get; set; }
        public string DeliveryTerms { get; set; }
        public decimal MinOrderAmount { get; set; }
        public decimal Discount { get; set; }
        public int Rating { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
    }

    public class SupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Inn { get; set; }
        public string Kpp { get; set; }
        public string BankDetails { get; set; }
        public int PaymentDelayDays { get; set; }
        public string DeliveryTerms { get; set; }
        public decimal MinOrderAmount { get; set; }
        public decimal Discount { get; set; }
        public int Rating { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ProductsCount { get; set; }
        public int SuppliesCount { get; set; }
        public decimal TotalSupplied { get; set; }
        public string RatingStars => new string('★', Rating) + new string('☆', 5 - Rating);
        public string Status => IsActive ? "✅ Активен" : "❌ Неактивен";
        public string MinOrderFormatted => MinOrderAmount > 0 ? $"{MinOrderAmount:N2} ₽" : "Нет";
        public string TotalSuppliedFormatted => $"{TotalSupplied:N2} ₽";
    }

    public class SupplierBriefDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public int Rating { get; set; }
        public bool IsActive { get; set; }
    }
}
