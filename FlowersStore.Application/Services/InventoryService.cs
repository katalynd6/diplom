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
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITransactionRepository _transactionRepository;

        public InventoryService()
        {
            var context = new AppDbContext();
            _inventoryRepository = new InventoryRepository(context);
            _productRepository = new ProductRepository(context);
            _userRepository = new UserRepository(context);
            _transactionRepository = new TransactionRepository(context);
        }

        public InventoryDto CreateInventory(CreateInventoryDto dto, int userId)
        {
            try
            {
                // Проверка уникальности номера
                if (_inventoryRepository.GetByInventoryNumber(dto.InventoryNumber) != null)
                    throw new Exception("Инвентаризация с таким номером уже существует");

                // Создаем инвентаризацию
                var inventory = new Inventory
                {
                    InventoryNumber = dto.InventoryNumber,
                    InventoryDate = dto.InventoryDate,
                    Status = InventoryStatus.Черновик,
                    CreatedByUserId = userId,
                    Reason = dto.Reason,
                    Notes = dto.Notes,
                    CreatedAt = DateTime.Now
                };

                _inventoryRepository.Add(inventory);
                _inventoryRepository.SaveChanges();

                // Добавляем все товары в инвентаризацию
                var products = _productRepository.GetAll().ToList();
                foreach (var product in products)
                {
                    var item = new InventoryItem
                    {
                        InventoryId = inventory.Id,
                        ProductId = product.Id,
                        ExpectedQuantity = product.Quantity,
                        ActualQuantity = 0,
                        IsCounted = false,
                        CreatedAt = DateTime.Now
                    };
                    _inventoryRepository.AddInventoryItem(item);
                }

                inventory.TotalItems = products.Count;
                _inventoryRepository.Update(inventory);
                _inventoryRepository.SaveChanges();

                return GetInventoryById(inventory.Id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания инвентаризации: {ex.Message}");
            }
        }

        public InventoryDto GetInventoryById(int id)
        {
            try
            {
                var inventory = _inventoryRepository.GetById(id);
                if (inventory == null)
                    return null;

                return MapToDto(inventory);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения инвентаризации: {ex.Message}");
            }
        }

        public InventoryDto GetInventoryByNumber(string number)
        {
            try
            {
                var inventory = _inventoryRepository.GetByInventoryNumber(number);
                return inventory != null ? MapToDto(inventory) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска инвентаризации: {ex.Message}");
            }
        }

        public IEnumerable<InventoryDto> GetAllInventories()
        {
            try
            {
                var inventories = _inventoryRepository.GetAll();
                return inventories.Select(i => MapToDto(i)).OrderByDescending(i => i.InventoryDate);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения списка инвентаризаций: {ex.Message}");
            }
        }

        public IEnumerable<InventoryDto> GetInventoriesByStatus(InventoryStatus status)
        {
            try
            {
                var inventories = _inventoryRepository.GetByStatus(status);
                return inventories.Select(i => MapToDto(i));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения инвентаризаций по статусу: {ex.Message}");
            }
        }

        public IEnumerable<InventoryDto> GetPendingInventories()
        {
            try
            {
                var inventories = _inventoryRepository.GetPendingInventories();
                return inventories.Select(i => MapToDto(i));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения ожидающих инвентаризаций: {ex.Message}");
            }
        }

        public bool StartInventory(int inventoryId)
        {
            try
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null)
                    throw new Exception("Инвентаризация не найдена");

                if (inventory.Status != InventoryStatus.Черновик)
                    throw new Exception("Инвентаризацию можно начать только из статуса 'Черновик'");

                inventory.Status = InventoryStatus.ВПроцессе;
                inventory.StartDate = DateTime.Now;

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка начала инвентаризации: {ex.Message}");
            }
        }

        public bool CountItem(CountInventoryItemDto dto, int userId)
        {
            try
            {
                var item = _inventoryRepository.GetInventoryItems(0)
                    .FirstOrDefault(i => i.Id == dto.InventoryItemId);

                if (item == null)
                    throw new Exception("Позиция инвентаризации не найдена");

                var inventory = _inventoryRepository.GetById(item.InventoryId);
                if (inventory.Status != InventoryStatus.ВПроцессе)
                    throw new Exception("Инвентаризация не в процессе подсчета");

                item.ActualQuantity = dto.ActualQuantity;
                item.Reason = dto.Reason;
                item.Notes = dto.Notes;
                item.IsCounted = true;
                item.CountedAt = DateTime.Now;
                item.CountedByUserId = userId;
                item.UpdatedAt = DateTime.Now;

                _inventoryRepository.UpdateInventoryItem(item);

                // Обновляем статистику инвентаризации
                var items = _inventoryRepository.GetInventoryItems(inventory.Id).ToList();
                inventory.CountedItems = items.Count(i => i.IsCounted);
                inventory.MatchedItems = items.Count(i => i.ActualQuantity == i.ExpectedQuantity);
                inventory.DiscrepancyItems = items.Count(i => i.ActualQuantity != i.ExpectedQuantity);
                inventory.TotalDiscrepancySum = items.Sum(i =>
                    (i.ActualQuantity - i.ExpectedQuantity) * (i.Product?.Price ?? 0));

                _inventoryRepository.Update(inventory);
                _inventoryRepository.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка подсчета товара: {ex.Message}");
            }
        }

        public bool CompleteInventory(int inventoryId)
        {
            try
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null)
                    throw new Exception("Инвентаризация не найдена");

                if (inventory.Status != InventoryStatus.ВПроцессе)
                    throw new Exception("Инвентаризацию можно завершить только из статуса 'В процессе'");

                var items = _inventoryRepository.GetInventoryItems(inventoryId).ToList();
                if (items.Any(i => !i.IsCounted))
                    throw new Exception("Не все товары подсчитаны");

                inventory.Status = InventoryStatus.Завершена;
                inventory.EndDate = DateTime.Now;

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка завершения инвентаризации: {ex.Message}");
            }
        }

        public bool ApproveInventory(int inventoryId, int userId)
        {
            try
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null)
                    throw new Exception("Инвентаризация не найдена");

                if (inventory.Status != InventoryStatus.Завершена)
                    throw new Exception("Можно утвердить только завершенную инвентаризацию");

                // Создаем транзакции для расхождений
                var items = _inventoryRepository.GetInventoryItems(inventoryId).ToList();
                foreach (var item in items.Where(i => i.ActualQuantity != i.ExpectedQuantity))
                {
                    var discrepancy = item.ActualQuantity - item.ExpectedQuantity;
                    if (discrepancy != 0)
                    {
                        var transaction = new Transaction
                        {
                            Type = discrepancy > 0 ? TransactionType.Поступление : TransactionType.Списание,
                            Date = DateTime.Now,
                            ProductId = item.ProductId,
                            Quantity = Math.Abs(discrepancy),
                            UnitPrice = item.Product.Price,
                            DocumentNumber = $"INV-{inventory.InventoryNumber}",
                            UserId = userId,
                            InventoryId = inventoryId,
                            Comment = $"Корректировка по инвентаризации {inventory.InventoryNumber}"
                        };

                        _transactionRepository.Add(transaction);

                        // Обновляем количество товара
                        var product = _productRepository.GetById(item.ProductId);
                        if (product != null)
                        {
                            product.Quantity = item.ActualQuantity;
                            product.LastInventoryDate = DateTime.Now;
                            product.LastInventoryByUserId = userId;
                            _productRepository.Update(product);
                        }
                    }
                }

                _transactionRepository.SaveChanges();

                inventory.Status = InventoryStatus.Утверждена;
                inventory.ApprovedByUserId = userId;

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка утверждения инвентаризации: {ex.Message}");
            }
        }

        public bool CancelInventory(int inventoryId, string reason)
        {
            try
            {
                var inventory = _inventoryRepository.GetById(inventoryId);
                if (inventory == null)
                    throw new Exception("Инвентаризация не найдена");

                if (inventory.Status == InventoryStatus.Утверждена ||
                    inventory.Status == InventoryStatus.Отменена)
                    throw new Exception("Нельзя отменить утвержденную или уже отмененную инвентаризацию");

                inventory.Status = InventoryStatus.Отменена;
                inventory.Notes = (inventory.Notes + $"\nОтменена: {reason}").Trim();

                _inventoryRepository.Update(inventory);
                return _inventoryRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка отмены инвентаризации: {ex.Message}");
            }
        }

        public InventoryDto GetInventorySummary(int inventoryId)
        {
            return GetInventoryById(inventoryId);
        }

        public byte[] ExportInventoryReport(int inventoryId)
        {
            try
            {
                var inventory = GetInventoryById(inventoryId);
                if (inventory == null)
                    throw new Exception("Инвентаризация не найдена");

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Инвентаризация");

                    // Заголовок
                    worksheet.Cells[1, 1].Value = $"Инвентаризация №{inventory.InventoryNumber}";
                    worksheet.Cells[1, 1, 1, 8].Merge = true;
                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 1].Style.Font.Size = 16;

                    worksheet.Cells[2, 1].Value = $"Дата: {inventory.InventoryDate:dd.MM.yyyy}";
                    worksheet.Cells[3, 1].Value = $"Статус: {inventory.StatusName}";
                    worksheet.Cells[4, 1].Value = $"Причина: {inventory.Reason}";

                    // Итоги
                    worksheet.Cells[6, 1].Value = "Всего позиций:";
                    worksheet.Cells[6, 2].Value = inventory.TotalItems;

                    worksheet.Cells[7, 1].Value = "Посчитано:";
                    worksheet.Cells[7, 2].Value = inventory.CountedItems;

                    worksheet.Cells[8, 1].Value = "Совпало:";
                    worksheet.Cells[8, 2].Value = inventory.MatchedItems;

                    worksheet.Cells[9, 1].Value = "Расхождений:";
                    worksheet.Cells[9, 2].Value = inventory.DiscrepancyItems;

                    worksheet.Cells[10, 1].Value = "Сумма расхождений:";
                    worksheet.Cells[10, 2].Value = inventory.TotalDiscrepancySum;
                    worksheet.Cells[10, 2].Style.Numberformat.Format = "#,##0.00 ₽";

                    // Таблица с товарами
                    worksheet.Cells[12, 1].Value = "№";
                    worksheet.Cells[12, 2].Value = "Товар";
                    worksheet.Cells[12, 3].Value = "Артикул";
                    worksheet.Cells[12, 4].Value = "Категория";
                    worksheet.Cells[12, 5].Value = "Ожидалось";
                    worksheet.Cells[12, 6].Value = "Фактически";
                    worksheet.Cells[12, 7].Value = "Расхождение";
                    worksheet.Cells[12, 8].Value = "Сумма";

                    // Стиль заголовков таблицы
                    using (var range = worksheet.Cells[12, 1, 12, 8])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    // Данные
                    int row = 13;
                    foreach (var item in inventory.Items)
                    {
                        worksheet.Cells[row, 1].Value = row - 12;
                        worksheet.Cells[row, 2].Value = item.ProductName;
                        worksheet.Cells[row, 3].Value = item.ProductArticle;
                        worksheet.Cells[row, 4].Value = item.ProductCategory;
                        worksheet.Cells[row, 5].Value = item.ExpectedQuantity;
                        worksheet.Cells[row, 6].Value = item.ActualQuantity;
                        worksheet.Cells[row, 7].Value = item.Discrepancy;
                        worksheet.Cells[row, 8].Value = item.DiscrepancySum;

                        // Подсветка расхождений
                        if (item.Discrepancy != 0)
                        {
                            worksheet.Cells[row, 7].Style.Fill.BackgroundColor.SetColor(
                                item.Discrepancy > 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightCoral);
                        }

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

        private InventoryDto MapToDto(Inventory inventory)
        {
            var createdBy = _userRepository.GetById(inventory.CreatedByUserId);
            var approvedBy = inventory.ApprovedByUserId.HasValue
                ? _userRepository.GetById(inventory.ApprovedByUserId.Value)
                : null;

            var items = _inventoryRepository.GetInventoryItems(inventory.Id).ToList();
            var itemDtos = items.Select(i => new InventoryItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name,
                ProductArticle = i.Product?.Article,
                ProductCategory = i.Product?.Category,
                ExpectedQuantity = i.ExpectedQuantity,
                ActualQuantity = i.ActualQuantity,
                DiscrepancySum = i.DiscrepancySum,
                Reason = i.Reason,
                Notes = i.Notes,
                IsCounted = i.IsCounted,
                CountedAt = i.CountedAt,
                CountedByUser = i.CountedByUser?.FullName
            }).ToList();

            return new InventoryDto
            {
                Id = inventory.Id,
                InventoryNumber = inventory.InventoryNumber,
                InventoryDate = inventory.InventoryDate,
                StartDate = inventory.StartDate,
                EndDate = inventory.EndDate,
                Status = inventory.Status,
                CreatedByUser = createdBy?.FullName,
                ApprovedByUser = approvedBy?.FullName,
                Reason = inventory.Reason,
                Notes = inventory.Notes,
                TotalItems = inventory.TotalItems,
                CountedItems = items.Count(i => i.IsCounted),
                MatchedItems = inventory.MatchedItems,
                DiscrepancyItems = inventory.DiscrepancyItems,
                TotalDiscrepancySum = inventory.TotalDiscrepancySum,
                Items = itemDtos,
                CreatedAt = inventory.CreatedAt
            };
        }
    }
}