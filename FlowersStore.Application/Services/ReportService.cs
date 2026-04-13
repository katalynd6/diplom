using FlowersStore.Application.DTOs;
using FlowersStore.Application.Interfaces;
using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using FlowersStore.Infrastructure.Data;
using FlowersStore.Infrastructure.Repositories;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Services.Services
{
    public class ReportService : IReportService
    {
        private readonly IProductRepository _productRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IReportRepository _reportRepository;
        private readonly IUserRepository _userRepository;

        public ReportService()
        {
            var context = new AppDbContext();
            _productRepository = new ProductRepository(context);
            _transactionRepository = new TransactionRepository(context);
            _reportRepository = new ReportRepository(context);
            _userRepository = new UserRepository(context);
        }

        public StockReportDto GenerateStockReport(DateTime onDate)
        {
            try
            {
                var products = _productRepository.GetAll().ToList();
                var now = DateTime.Now;

                var report = new StockReportDto
                {
                    ReportDate = onDate,
                    TotalProducts = products.Count,
                    TotalItems = products.Sum(p => p.Quantity),
                    TotalValue = products.Sum(p => p.Quantity * p.Price),
                    LowStockCount = products.Count(p => p.Quantity <= p.MinQuantity),
                    OutOfStockCount = products.Count(p => p.Quantity == 0),
                    ExpiringCount = products.Count(p =>
                        p.ExpiryDate.HasValue &&
                        p.ExpiryDate <= now.AddDays(7)),
                    Items = products.Select(p => new StockItemDto
                    {
                        Name = p.Name,
                        Article = p.Article,
                        Category = p.Category,
                        Quantity = p.Quantity,
                        Price = p.Price,
                        Location = p.Location,
                        ExpiryDate = p.ExpiryDate,
                        Status = GetStockStatus(p)
                    }).OrderBy(p => p.Category).ThenBy(p => p.Name).ToList()
                };

                return report;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка формирования отчета по остаткам: {ex.Message}");
            }
        }

        public SalesReportDto GenerateSalesReport(DateTime start, DateTime end)
        {
            try
            {
                var transactions = _transactionRepository.GetByDateRange(start, end)
                    .Where(t => t.Type == TransactionType.Продажа)
                    .ToList();

                var dailySales = transactions
                    .GroupBy(t => t.Date.Date)
                    .Select(g => new DailySalesDto
                    {
                        Date = g.Key,
                        Transactions = g.Count(),
                        Items = g.Sum(t => t.Quantity),
                        Revenue = g.Sum(t => t.Quantity * t.UnitPrice)
                    })
                    .OrderBy(d => d.Date)
                    .ToList();

                var salesByCategory = transactions
                    .GroupBy(t => t.Product.Category)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(t => t.Quantity * t.UnitPrice)
                    );

                var topProducts = transactions
                    .GroupBy(t => t.Product.Name)
                    .Select(g => new TopProductDto
                    {
                        Name = g.Key,
                        Article = g.First().Product.Article,
                        Quantity = g.Sum(t => t.Quantity),
                        Revenue = g.Sum(t => t.Quantity * t.UnitPrice)
                    })
                    .OrderByDescending(p => p.Revenue)
                    .Take(10)
                    .ToList();

                var report = new SalesReportDto
                {
                    StartDate = start,
                    EndDate = end,
                    TotalTransactions = transactions.Count,
                    TotalItems = transactions.Sum(t => t.Quantity),
                    TotalRevenue = transactions.Sum(t => t.Quantity * t.UnitPrice),
                    DailySales = dailySales,
                    SalesByCategory = salesByCategory,
                    TopProducts = topProducts
                };

                return report;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка формирования отчета по продажам: {ex.Message}");
            }
        }

        public byte[] ExportStockReportToExcel(StockReportDto report)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Остатки товаров");

                    // Заголовок
                    worksheet.Cells[1, 1].Value = $"Отчет по остаткам на {report.ReportDate:dd.MM.yyyy}";
                    worksheet.Cells[1, 1, 1, 8].Merge = true;
                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 1].Style.Font.Size = 14;

                    // Итоги
                    worksheet.Cells[3, 1].Value = "Всего товаров:";
                    worksheet.Cells[3, 2].Value = report.TotalProducts;

                    worksheet.Cells[4, 1].Value = "Всего единиц:";
                    worksheet.Cells[4, 2].Value = report.TotalItems;

                    worksheet.Cells[5, 1].Value = "Общая стоимость:";
                    worksheet.Cells[5, 2].Value = report.TotalValue;
                    worksheet.Cells[5, 2].Style.Numberformat.Format = "#,##0.00 ₽";

                    worksheet.Cells[6, 1].Value = "Товаров с малым остатком:";
                    worksheet.Cells[6, 2].Value = report.LowStockCount;

                    worksheet.Cells[7, 1].Value = "Товаров с истекающим сроком:";
                    worksheet.Cells[7, 2].Value = report.ExpiringCount;

                    // Таблица с товарами
                    worksheet.Cells[9, 1].Value = "№";
                    worksheet.Cells[9, 2].Value = "Категория";
                    worksheet.Cells[9, 3].Value = "Товар";
                    worksheet.Cells[9, 4].Value = "Артикул";
                    worksheet.Cells[9, 5].Value = "Количество";
                    worksheet.Cells[9, 6].Value = "Цена";
                    worksheet.Cells[9, 7].Value = "Сумма";
                    worksheet.Cells[9, 8].Value = "Статус";

                    // Стиль заголовков
                    using (var range = worksheet.Cells[9, 1, 9, 8])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    // Данные
                    int row = 10;
                    foreach (var item in report.Items)
                    {
                        worksheet.Cells[row, 1].Value = row - 9;
                        worksheet.Cells[row, 2].Value = item.Category;
                        worksheet.Cells[row, 3].Value = item.Name;
                        worksheet.Cells[row, 4].Value = item.Article;
                        worksheet.Cells[row, 5].Value = item.Quantity;
                        worksheet.Cells[row, 6].Value = item.Price;
                        worksheet.Cells[row, 7].Formula = $"E{row}*F{row}";
                        worksheet.Cells[row, 8].Value = item.Status;

                        // Подсветка
                        if (item.Quantity == 0)
                        {
                            worksheet.Cells[row, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        }
                        else if (item.Quantity <= 5)
                        {
                            worksheet.Cells[row, 5].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightCoral);
                        }

                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();
                    return package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта отчета в Excel: {ex.Message}");
            }
        }

        public byte[] ExportSalesReportToExcel(SalesReportDto report)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Продажи");

                    // Заголовок
                    worksheet.Cells[1, 1].Value = $"Отчет по продажам за период {report.StartDate:dd.MM.yyyy} - {report.EndDate:dd.MM.yyyy}";
                    worksheet.Cells[1, 1, 1, 6].Merge = true;
                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 1].Style.Font.Size = 14;

                    // Итоги
                    worksheet.Cells[3, 1].Value = "Всего транзакций:";
                    worksheet.Cells[3, 2].Value = report.TotalTransactions;

                    worksheet.Cells[4, 1].Value = "Всего товаров:";
                    worksheet.Cells[4, 2].Value = report.TotalItems;

                    worksheet.Cells[5, 1].Value = "Выручка:";
                    worksheet.Cells[5, 2].Value = report.TotalRevenue;
                    worksheet.Cells[5, 2].Style.Numberformat.Format = "#,##0.00 ₽";

                    worksheet.Cells[6, 1].Value = "Средний чек:";
                    worksheet.Cells[6, 2].Value = report.AverageCheck;
                    worksheet.Cells[6, 2].Style.Numberformat.Format = "#,##0.00 ₽";

                    // Продажи по дням
                    worksheet.Cells[8, 1].Value = "Продажи по дням";
                    worksheet.Cells[8, 1, 8, 4].Merge = true;
                    worksheet.Cells[8, 1].Style.Font.Bold = true;

                    worksheet.Cells[9, 1].Value = "Дата";
                    worksheet.Cells[9, 2].Value = "Кол-во продаж";
                    worksheet.Cells[9, 3].Value = "Кол-во товаров";
                    worksheet.Cells[9, 4].Value = "Выручка";

                    int row = 10;
                    foreach (var day in report.DailySales)
                    {
                        worksheet.Cells[row, 1].Value = day.Date.ToString("dd.MM.yyyy");
                        worksheet.Cells[row, 2].Value = day.Transactions;
                        worksheet.Cells[row, 3].Value = day.Items;
                        worksheet.Cells[row, 4].Value = day.Revenue;
                        worksheet.Cells[row, 4].Style.Numberformat.Format = "#,##0.00 ₽";
                        row++;
                    }

                    // Топ товаров
                    worksheet.Cells[8, 6].Value = "Топ товаров";
                    worksheet.Cells[8, 6, 8, 9].Merge = true;
                    worksheet.Cells[8, 6].Style.Font.Bold = true;

                    worksheet.Cells[9, 6].Value = "Товар";
                    worksheet.Cells[9, 7].Value = "Артикул";
                    worksheet.Cells[9, 8].Value = "Кол-во";
                    worksheet.Cells[9, 9].Value = "Выручка";

                    row = 10;
                    foreach (var product in report.TopProducts)
                    {
                        worksheet.Cells[row, 6].Value = product.Name;
                        worksheet.Cells[row, 7].Value = product.Article;
                        worksheet.Cells[row, 8].Value = product.Quantity;
                        worksheet.Cells[row, 9].Value = product.Revenue;
                        worksheet.Cells[row, 9].Style.Numberformat.Format = "#,##0.00 ₽";
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();
                    return package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта отчета в Excel: {ex.Message}");
            }
        }

        public bool SaveReport(CreateReportDto reportDto, byte[] fileData, int userId)
        {
            try
            {
                var report = new Report
                {
                    ReportName = $"{GetReportTypeName(reportDto.ReportType)} от {DateTime.Now:dd.MM.yyyy}",
                    ReportType = reportDto.ReportType,
                    DateFrom = reportDto.DateFrom,
                    DateTo = reportDto.DateTo,
                    CreatedByUserId = userId,
                    GeneratedAt = DateTime.Now,
                    FileData = fileData,
                    FileFormat = "xlsx",
                    Parameters = reportDto.Parameters,
                    CreatedAt = DateTime.Now
                };

                _reportRepository.Add(report);
                return _reportRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения отчета: {ex.Message}");
            }
        }

        public ReportDto GetReportById(int id)
        {
            try
            {
                var report = _reportRepository.GetById(id);
                if (report == null)
                    return null;

                var user = _userRepository.GetById(report.CreatedByUserId);

                return new ReportDto
                {
                    Id = report.Id,
                    ReportName = report.ReportName,
                    ReportType = report.ReportType,
                    DateFrom = report.DateFrom,
                    DateTo = report.DateTo,
                    CreatedByUser = user?.FullName,
                    GeneratedAt = report.GeneratedAt,
                    FilePath = report.FilePath,
                    FileFormat = report.FileFormat,
                    Summary = report.Summary
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения отчета: {ex.Message}");
            }
        }

        private string GetStockStatus(Product product)
        {
            if (product.Quantity <= 0)
                return "Нет в наличии";
            if (product.Quantity <= product.MinQuantity)
                return "Мало";
            return "Норма";
        }

        private string GetReportTypeName(ReportType type)
        {
            switch (type)
            {
                case ReportType.ОстаткиТоваров: return "Остатки товаров";
                case ReportType.ДвижениеТоваров: return "Движение товаров";
                case ReportType.ПродажиЗаПериод: return "Продажи за период";
                case ReportType.ИстекающийСрок: return "Товары с истекающим сроком";
                case ReportType.Поставки: return "Поставки от поставщиков";
                case ReportType.Инвентаризация: return "Инвентаризация";
                case ReportType.Прибыль: return "Прибыль и убытки";
                case ReportType.ТопПродаж: return "Топ продаж";
                default: return "Отчет";
            }
        }
    }
}