using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.DTOs
{
    public class CreateReportDto
    {
        public ReportType ReportType { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Parameters { get; set; }
    }

    public class ReportDto
    {
        public int Id { get; set; }
        public string ReportName { get; set; }
        public ReportType ReportType { get; set; }
        public string TypeName => GetTypeName(ReportType);

        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Period => $"{DateFrom:dd.MM.yyyy} - {DateTo:dd.MM.yyyy}";

        public string CreatedByUser { get; set; }
        public DateTime GeneratedAt { get; set; }
        public string GeneratedAtFormatted => GeneratedAt.ToString("dd.MM.yyyy HH:mm");

        public string FilePath { get; set; }
        public string FileFormat { get; set; }
        public string Summary { get; set; }

        private string GetTypeName(ReportType type)
        {
            switch (type)
            {
                case ReportType.ОстаткиТоваров: return "📊 Остатки товаров";
                case ReportType.ДвижениеТоваров: return "📈 Движение товаров";
                case ReportType.ПродажиЗаПериод: return "💰 Продажи за период";
                case ReportType.Инвентаризация: return "📋 Инвентаризация";
                default: return "📄 Отчет";
            }
        }
    }

    public class StockReportDto
    {
        public DateTime ReportDate { get; set; }
        public int TotalProducts { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalValue { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public int ExpiringCount { get; set; }
        public List<StockItemDto> Items { get; set; }
    }

    public class StockItemDto
    {
        public string Name { get; set; }
        public string Article { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalValue => Quantity * Price;
        public string Location { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Status { get; set; }
    }

    public class SalesReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalTransactions { get; set; }
        public int TotalItems { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageCheck => TotalTransactions > 0 ? TotalRevenue / TotalTransactions : 0;

        public List<DailySalesDto> DailySales { get; set; }
        public Dictionary<string, decimal> SalesByCategory { get; set; }
        public List<TopProductDto> TopProducts { get; set; }
    }

    public class DailySalesDto
    {
        public DateTime Date { get; set; }
        public int Transactions { get; set; }
        public int Items { get; set; }
        public decimal Revenue { get; set; }
    }

    public class TopProductDto
    {
        public string Name { get; set; }
        public string Article { get; set; }
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
    }
}
