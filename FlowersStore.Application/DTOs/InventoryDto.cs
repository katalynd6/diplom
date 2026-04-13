using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.DTOs
{
    public class CreateInventoryDto
    {
        [Required(ErrorMessage = "Номер инвентаризации обязателен")]
        [StringLength(50, ErrorMessage = "Номер не должен превышать 50 символов")]
        public string InventoryNumber { get; set; }

        public DateTime InventoryDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Причина проведения обязательна")]
        public string Reason { get; set; }

        public string Notes { get; set; }
    }

    public class InventoryItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductArticle { get; set; }
        public string ProductCategory { get; set; }

        public int ExpectedQuantity { get; set; }
        public int ActualQuantity { get; set; }

        public int Discrepancy => ActualQuantity - ExpectedQuantity;

        public decimal DiscrepancySum { get; set; }

        public string Reason { get; set; }
        public string Notes { get; set; }

        public bool IsCounted { get; set; }
        public DateTime? CountedAt { get; set; }
        public string CountedByUser { get; set; }
        public string DiscrepancyFormatted => Discrepancy > 0 ? $"+{Discrepancy}" : Discrepancy.ToString();
        public string DiscrepancyColor => Discrepancy == 0 ? "Black" : (Discrepancy > 0 ? "Green" : "Red");
        public string Status => IsCounted ? "✅ Посчитано" : "⏳ Ожидает";
    }

    public class InventoryDto
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; }
        public DateTime InventoryDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public InventoryStatus Status { get; set; }
        public string StatusName => GetStatusName(Status);
        public string StatusColor => GetStatusColor(Status);

        public string CreatedByUser { get; set; }
        public string ApprovedByUser { get; set; }

        public string Reason { get; set; }
        public string Notes { get; set; }
        public int TotalItems { get; set; }
        public int CountedItems { get; set; }
        public int MatchedItems { get; set; }
        public int DiscrepancyItems { get; set; }
        public decimal TotalDiscrepancySum { get; set; }

        public List<InventoryItemDto> Items { get; set; }

        public DateTime CreatedAt { get; set; }
        public string DateFormatted => InventoryDate.ToString("dd.MM.yyyy");
        public string Progress => TotalItems > 0 ? $"{(CountedItems * 100 / TotalItems)}%" : "0%";
        public string DiscrepancyFormatted => $"{TotalDiscrepancySum:N2} ₽";

        private string GetStatusName(InventoryStatus status)
        {
            switch (status)
            {
                case InventoryStatus.Черновик: return "📝 Черновик";
                case InventoryStatus.ВПроцессе: return "🔄 В процессе";
                case InventoryStatus.Завершена: return "✅ Завершена";
                case InventoryStatus.Утверждена: return "👍 Утверждена";
                case InventoryStatus.Отменена: return "❌ Отменена";
                default: return "Неизвестно";
            }
        }

        private string GetStatusColor(InventoryStatus status)
        {
            switch (status)
            {
                case InventoryStatus.Черновик: return "Gray";
                case InventoryStatus.ВПроцессе: return "Orange";
                case InventoryStatus.Завершена: return "Blue";
                case InventoryStatus.Утверждена: return "Green";
                case InventoryStatus.Отменена: return "Red";
                default: return "Black";
            }
        }
    }

    public class CountInventoryItemDto
    {
        [Required]
        public int InventoryItemId { get; set; }

        [Required]
        [Range(0, 100000, ErrorMessage = "Количество должно быть от 0 до 100 000")]
        public int ActualQuantity { get; set; }

        public string Reason { get; set; }
        public string Notes { get; set; }
    }
}
