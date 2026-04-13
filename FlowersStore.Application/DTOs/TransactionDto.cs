using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.DTOs
{
    public class CreateTransactionDto
    {
        [Required]
        public TransactionType Type { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 100000, ErrorMessage = "Количество должно быть от 1 до 100 000")]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Цена должна быть от 0.01 до 1 000 000")]
        public decimal UnitPrice { get; set; }

        [StringLength(50, ErrorMessage = "Номер документа не должен превышать 50 символов")]
        public string DocumentNumber { get; set; }

        [StringLength(200, ErrorMessage = "Название контрагента не должно превышать 200 символов")]
        public string Counterparty { get; set; }

        public string Comment { get; set; }

        public int SupplyId { get; set; }
        public int InventoryId { get; set; }
    }

    public class TransactionDto
    {
        public int Id { get; set; }
        public TransactionType Type { get; set; }
        public string TypeName => GetTypeName(Type);
        public DateTime Date { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductArticle { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount => Quantity * UnitPrice;

        public string DocumentNumber { get; set; }
        public string Counterparty { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; }

        public string Comment { get; set; }
        public int SupplyId { get; set; }
        public int InventoryId { get; set; }

        public DateTime CreatedAt { get; set; }
        public string DateFormatted => Date.ToString("dd.MM.yyyy HH:mm");
        public string TypeIcon => GetTypeIcon(Type);
        public string QuantityFormatted => $"{Quantity} {GetUnit()}";
        public string PriceFormatted => $"{UnitPrice:N2} ₽";
        public string TotalFormatted => $"{TotalAmount:N2} ₽";

        private string GetTypeName(TransactionType type)
        {
            switch (type)
            {
                case TransactionType.Поступление: return "📦 Поступление";
                case TransactionType.Продажа: return "💰 Продажа";
                case TransactionType.Списание: return "🗑️ Списание";
                case TransactionType.ВозвратПоставщику: return "↩️ Возврат поставщику";
                case TransactionType.ВозвратОтПокупателя: return "🔄 Возврат от покупателя";
                default: return "📋 Другое";
            }
        }

        private string GetTypeIcon(TransactionType type)
        {
            switch (type)
            {
                case TransactionType.Поступление: return "📦";
                case TransactionType.Продажа: return "💰";
                case TransactionType.Списание: return "🗑️";
                case TransactionType.ВозвратПоставщику: return "↩️";
                case TransactionType.ВозвратОтПокупателя: return "🔄";
                default: return "📋";
            }
        }

        private string GetUnit()
        {
            return "шт";
        }
    }

    public class TransactionReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TotalTransactions { get; set; }
        public decimal TotalIncome { get; set; } // Поступления
        public decimal TotalExpense { get; set; } // Продажи + списания
        public decimal Balance => TotalIncome - TotalExpense;

        public int ReceiptsCount { get; set; }
        public decimal ReceiptsSum { get; set; }

        public int SalesCount { get; set; }
        public decimal SalesSum { get; set; }

        public int WriteOffsCount { get; set; }
        public decimal WriteOffsSum { get; set; }

        public Dictionary<string, decimal> SalesByCategory { get; set; }
        public List<TransactionDto> RecentTransactions { get; set; }

        // Форматированные поля
        public string Period => $"{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}";
        public string BalanceFormatted => $"{Balance:N2} ₽";
        public string IncomeFormatted => $"{TotalIncome:N2} ₽";
        public string ExpenseFormatted => $"{TotalExpense:N2} ₽";
    }
}
