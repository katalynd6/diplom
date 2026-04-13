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
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;

        public TransactionService()
        {
            var context = new AppDbContext();
            _transactionRepository = new TransactionRepository(context);
            _productRepository = new ProductRepository(context);
            _userRepository = new UserRepository(context);
        }

        public bool AddTransaction(CreateTransactionDto dto, int userId)
        {
            try
            {
                // Проверка товара
                var product = _productRepository.GetById(dto.ProductId);
                if (product == null)
                    throw new Exception("Товар не найден");

                // Для продажи проверяем наличие
                if (dto.Type == TransactionType.Продажа && product.Quantity < dto.Quantity)
                    throw new Exception("Недостаточно товара на складе");

                // Создаем транзакцию
                var transaction = new Transaction
                {
                    Type = dto.Type,
                    Date = dto.Date,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    DocumentNumber = dto.DocumentNumber ?? GenerateDocumentNumber(dto.Type),
                    Counterparty = dto.Counterparty,
                    UserId = userId,
                    Comment = dto.Comment,
                    SupplyId = dto.SupplyId,
                    InventoryId = dto.InventoryId,
                    CreatedAt = DateTime.Now
                };

                _transactionRepository.Add(transaction);
                var result = _transactionRepository.SaveChanges() > 0;

                // Обновляем количество товара
                if (result)
                {
                    int newQuantity;
                    switch (dto.Type)
                    {
                        case TransactionType.Поступление:
                        case TransactionType.ВозвратОтПокупателя:
                            newQuantity = product.Quantity + dto.Quantity;
                            break;
                        case TransactionType.Продажа:
                        case TransactionType.Списание:
                        case TransactionType.ВозвратПоставщику:
                            newQuantity = product.Quantity - dto.Quantity;
                            break;
                        default:
                            newQuantity = product.Quantity;
                            break;
                    }

                    _productRepository.UpdateStock(product.Id, newQuantity);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при создании транзакции: {ex.Message}");
            }
        }

        public TransactionDto GetTransactionById(int id)
        {
            try
            {
                var transaction = _transactionRepository.GetById(id);
                return transaction != null ? MapToDto(transaction) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения транзакции: {ex.Message}");
            }
        }

        public IEnumerable<TransactionDto> GetTransactionsByDate(DateTime start, DateTime end)
        {
            try
            {
                var transactions = _transactionRepository.GetByDateRange(start, end);
                return transactions.Select(t => MapToDto(t));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения транзакций за период: {ex.Message}");
            }
        }

        public IEnumerable<TransactionDto> GetTransactionsByProduct(int productId)
        {
            try
            {
                var transactions = _transactionRepository.GetByProduct(productId);
                return transactions.Select(t => MapToDto(t));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения транзакций по товару: {ex.Message}");
            }
        }

        public IEnumerable<TransactionDto> GetTransactionsByType(int type)
        {
            try
            {
                var transactions = _transactionRepository.GetByType((TransactionType)type);
                return transactions.Select(t => MapToDto(t));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения транзакций по типу: {ex.Message}");
            }
        }

        public IEnumerable<TransactionDto> GetTransactionsByUser(int userId)
        {
            try
            {
                var transactions = _transactionRepository.GetByUser(userId);
                return transactions.Select(t => MapToDto(t));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения транзакций пользователя: {ex.Message}");
            }
        }

        public IEnumerable<TransactionDto> GetTransactionsByDocument(string documentNumber)
        {
            try
            {
                var transactions = _transactionRepository.GetByDocumentNumber(documentNumber);
                return transactions.Select(t => MapToDto(t));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска транзакций по документу: {ex.Message}");
            }
        }

        public TransactionReportDto GetTransactionReport(DateTime start, DateTime end)
        {
            try
            {
                var transactions = _transactionRepository.GetByDateRange(start, end).ToList();

                var report = new TransactionReportDto
                {
                    StartDate = start,
                    EndDate = end,
                    TotalTransactions = transactions.Count,
                    TotalIncome = transactions.Where(t => t.Type == TransactionType.Поступление)
                                            .Sum(t => t.Quantity * t.UnitPrice),
                    TotalExpense = transactions.Where(t => t.Type == TransactionType.Продажа ||
                                                          t.Type == TransactionType.Списание)
                                             .Sum(t => t.Quantity * t.UnitPrice),
                    ReceiptsCount = transactions.Count(t => t.Type == TransactionType.Поступление),
                    ReceiptsSum = transactions.Where(t => t.Type == TransactionType.Поступление)
                                             .Sum(t => t.Quantity * t.UnitPrice),
                    SalesCount = transactions.Count(t => t.Type == TransactionType.Продажа),
                    SalesSum = transactions.Where(t => t.Type == TransactionType.Продажа)
                                          .Sum(t => t.Quantity * t.UnitPrice),
                    WriteOffsCount = transactions.Count(t => t.Type == TransactionType.Списание),
                    WriteOffsSum = transactions.Where(t => t.Type == TransactionType.Списание)
                                              .Sum(t => t.Quantity * t.UnitPrice),
                    SalesByCategory = GetSalesByCategory(start, end),
                    RecentTransactions = transactions.OrderByDescending(t => t.Date)
                                                     .Take(20)
                                                     .Select(t => MapToDto(t))
                                                     .ToList()
                };

                return report;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка формирования отчета: {ex.Message}");
            }
        }

        public Dictionary<string, decimal> GetSalesByCategory(DateTime start, DateTime end)
        {
            try
            {
                return _transactionRepository.GetSalesByCategory(start, end);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения продаж по категориям: {ex.Message}");
            }
        }

        public Dictionary<string, int> GetTopProducts(int count = 10, DateTime? start = null, DateTime? end = null)
        {
            try
            {
                if (start.HasValue && end.HasValue)
                {
                    // Заглушка - в репозитории нет метода с периодом
                    return _transactionRepository.GetTopProducts(count);
                }
                return _transactionRepository.GetTopProducts(count);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения топа товаров: {ex.Message}");
            }
        }

        public byte[] ExportTransactionsToExcel(DateTime start, DateTime end)
        {
            try
            {
                var transactions = GetTransactionsByDate(start, end).ToList();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Операции");

                    // Заголовки
                    worksheet.Cells[1, 1].Value = "Дата";
                    worksheet.Cells[1, 2].Value = "Тип";
                    worksheet.Cells[1, 3].Value = "Товар";
                    worksheet.Cells[1, 4].Value = "Артикул";
                    worksheet.Cells[1, 5].Value = "Количество";
                    worksheet.Cells[1, 6].Value = "Цена";
                    worksheet.Cells[1, 7].Value = "Сумма";
                    worksheet.Cells[1, 8].Value = "Документ";
                    worksheet.Cells[1, 9].Value = "Контрагент";
                    worksheet.Cells[1, 10].Value = "Пользователь";

                    // Стиль заголовков
                    using (var range = worksheet.Cells[1, 1, 1, 10])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    // Данные
                    int row = 2;
                    foreach (var t in transactions)
                    {
                        worksheet.Cells[row, 1].Value = t.Date.ToString("dd.MM.yyyy HH:mm");
                        worksheet.Cells[row, 2].Value = t.TypeName;
                        worksheet.Cells[row, 3].Value = t.ProductName;
                        worksheet.Cells[row, 4].Value = t.ProductArticle;
                        worksheet.Cells[row, 5].Value = t.Quantity;
                        worksheet.Cells[row, 6].Value = t.UnitPrice;
                        worksheet.Cells[row, 7].Formula = $"E{row}*F{row}";
                        worksheet.Cells[row, 8].Value = t.DocumentNumber;
                        worksheet.Cells[row, 9].Value = t.Counterparty;
                        worksheet.Cells[row, 10].Value = t.UserName;

                        // Подсветка типа
                        switch (t.Type)
                        {
                            case TransactionType.Поступление:
                                worksheet.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);
                                break;
                            case TransactionType.Продажа:
                                worksheet.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                                break;
                            case TransactionType.Списание:
                                worksheet.Cells[row, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightCoral);
                                break;
                        }

                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();
                    return package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта в Excel: {ex.Message}");
            }
        }

        public byte[] ExportReportToExcel(TransactionReportDto report)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Отчет");

                    // Заголовок
                    worksheet.Cells[1, 1].Value = "Отчет по операциям";
                    worksheet.Cells[1, 1, 1, 4].Merge = true;
                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 1].Style.Font.Size = 16;

                    worksheet.Cells[2, 1].Value = $"Период: {report.StartDate:dd.MM.yyyy} - {report.EndDate:dd.MM.yyyy}";
                    worksheet.Cells[2, 1, 2, 4].Merge = true;

                    // Итоги
                    worksheet.Cells[4, 1].Value = "Всего операций:";
                    worksheet.Cells[4, 2].Value = report.TotalTransactions;

                    worksheet.Cells[5, 1].Value = "Поступления:";
                    worksheet.Cells[5, 2].Value = report.ReceiptsCount;
                    worksheet.Cells[5, 3].Value = report.ReceiptsSum;
                    worksheet.Cells[5, 3].Style.Numberformat.Format = "#,##0.00 ₽";

                    worksheet.Cells[6, 1].Value = "Продажи:";
                    worksheet.Cells[6, 2].Value = report.SalesCount;
                    worksheet.Cells[6, 3].Value = report.SalesSum;
                    worksheet.Cells[6, 3].Style.Numberformat.Format = "#,##0.00 ₽";

                    worksheet.Cells[7, 1].Value = "Списания:";
                    worksheet.Cells[7, 2].Value = report.WriteOffsCount;
                    worksheet.Cells[7, 3].Value = report.WriteOffsSum;
                    worksheet.Cells[7, 3].Style.Numberformat.Format = "#,##0.00 ₽";

                    worksheet.Cells[8, 1].Value = "Баланс:";
                    worksheet.Cells[8, 2].Value = report.Balance;
                    worksheet.Cells[8, 2].Style.Numberformat.Format = "#,##0.00 ₽";

                    // Продажи по категориям
                    worksheet.Cells[10, 1].Value = "Продажи по категориям";
                    worksheet.Cells[10, 1].Style.Font.Bold = true;

                    int row = 11;
                    foreach (var cat in report.SalesByCategory)
                    {
                        worksheet.Cells[row, 1].Value = cat.Key;
                        worksheet.Cells[row, 2].Value = cat.Value;
                        worksheet.Cells[row, 2].Style.Numberformat.Format = "#,##0.00 ₽";
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();
                    return package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка экспорта отчета: {ex.Message}");
            }
        }

        private string GenerateDocumentNumber(TransactionType type)
        {
            string prefix;
            switch (type)
            {
                case TransactionType.Поступление:
                    prefix = "REC";
                    break;
                case TransactionType.Продажа:
                    prefix = "SALE";
                    break;
                case TransactionType.Списание:
                    prefix = "WRT";
                    break;
                case TransactionType.ВозвратПоставщику:
                    prefix = "RETS";
                    break;
                case TransactionType.ВозвратОтПокупателя:
                    prefix = "RETC";
                    break;
                default:
                    prefix = "TR";
                    break;
            }

            return $"{prefix}-{DateTime.Now:yyyyMMdd-HHmmss}";
        }

        private TransactionDto MapToDto(Transaction transaction)
        {
            var product = _productRepository.GetById(transaction.ProductId);
            var user = _userRepository.GetById(transaction.UserId);

            return new TransactionDto
            {
                Id = transaction.Id,
                Type = transaction.Type,
                Date = transaction.Date,
                ProductId = transaction.ProductId,
                ProductName = product?.Name,
                ProductArticle = product?.Article,
                Quantity = transaction.Quantity,
                UnitPrice = transaction.UnitPrice,
                DocumentNumber = transaction.DocumentNumber,
                Counterparty = transaction.Counterparty,
                UserId = transaction.UserId,
                UserName = user?.FullName,
                Comment = transaction.Comment,
                SupplyId = transaction.SupplyId,
                InventoryId = transaction.InventoryId,
                CreatedAt = transaction.CreatedAt
            };
        }
    }
}