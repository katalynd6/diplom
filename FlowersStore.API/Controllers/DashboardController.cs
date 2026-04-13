using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using FlowersStore.API.Models;
using FlowersStore.Infrastructure.Data;
using FlowersStore.Infrastructure.Repositories;
using FlowersStore.Domain.Enums;
using System.Data.Entity;

namespace FlowersStore.API.Controllers
{
    [RoutePrefix("api/dashboard")]
    [Authorize]
    public class DashboardController : ApiController
    {
        private readonly AppDbContext _context;
        private readonly IProductRepository _productRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ISupplyRepository _supplyRepository;

        public DashboardController()
        {
            _context = new AppDbContext();
            _productRepository = new ProductRepository(_context);
            _transactionRepository = new TransactionRepository(_context);
            _supplyRepository = new SupplyRepository(_context);
        }

        /// Получить данные для дашборда
        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> GetDashboardData([FromUri] DateTime? date = null)
        {
            try
            {
                var targetDate = date ?? DateTime.Now;
                var startOfDay = targetDate.Date;
                var endOfDay = startOfDay.AddDays(1);

                // Статистика
                var products = _productRepository.GetAll().ToList();
                var todaySales = _transactionRepository.GetTotalSales(startOfDay, endOfDay);
                var monthSales = _transactionRepository.GetTotalSales(
                    new DateTime(targetDate.Year, targetDate.Month, 1),
                    new DateTime(targetDate.Year, targetDate.Month, 1).AddMonths(1).AddDays(-1)
                );

                var stats = new DashboardStats
                {
                    TotalProducts = products.Count,
                    LowStockCount = products.Count(p => p.Quantity <= p.MinQuantity),
                    ExpiringCount = products.Count(p => p.ExpiryDate.HasValue && p.ExpiryDate <= DateTime.Now.AddDays(7)),
                    TodaySales = todaySales,
                    MonthSales = monthSales,
                    PendingSupplies = _supplyRepository.GetPendingSupplies().Count(),
                    ActiveSuppliers = _context.Suppliers.Count(s => s.IsActive && !s.IsDeleted)
                };

                // Уведомления
                var notifications = new List<NotificationDto>();

                // Товары с малым остатком
                foreach (var product in products.Where(p => p.Quantity <= p.MinQuantity).Take(5))
                {
                    notifications.Add(new NotificationDto
                    {
                        Id = product.Id,
                        Title = "Малый остаток",
                        Message = $"Товар '{product.Name}' заканчивается. Осталось: {product.Quantity} шт.",
                        Type = "warning",
                        Date = DateTime.Now,
                        IsRead = false
                    });
                }

                // Просроченные товары
                foreach (var product in products.Where(p => p.ExpiryDate.HasValue && p.ExpiryDate <= DateTime.Now).Take(5))
                {
                    notifications.Add(new NotificationDto
                    {
                        Id = product.Id,
                        Title = "Просроченный товар",
                        Message = $"Товар '{product.Name}' просрочен. Срок годности истек {product.ExpiryDate:dd.MM.yyyy}",
                        Type = "danger",
                        Date = DateTime.Now,
                        IsRead = false
                    });
                }

                // Истекающие товары
                foreach (var product in products.Where(p => p.ExpiryDate.HasValue && p.ExpiryDate > DateTime.Now && p.ExpiryDate <= DateTime.Now.AddDays(7)).Take(5))
                {
                    var daysLeft = (int)(product.ExpiryDate.Value - DateTime.Now).TotalDays;
                    notifications.Add(new NotificationDto
                    {
                        Id = product.Id,
                        Title = "Истекает срок годности",
                        Message = $"Товар '{product.Name}' истекает через {daysLeft} дней",
                        Type = "info",
                        Date = DateTime.Now,
                        IsRead = false
                    });
                }

                // Предстоящие поставки
                var upcomingSupplies = _supplyRepository.GetPendingSupplies().Take(5).Select(s => new UpcomingSupplyDto
                {
                    Id = s.Id,
                    SupplyNumber = s.SupplyNumber,
                    SupplierName = s.Supplier.Name,
                    ExpectedDate = s.ExpectedDate ?? s.SupplyDate,
                    DaysLeft = (int)((s.ExpectedDate ?? s.SupplyDate) - DateTime.Now).TotalDays,
                    Status = s.Status.ToString()
                }).ToList();

                // Истекающие товары для списка
                var expiringProducts = products
                    .Where(p => p.ExpiryDate.HasValue && p.ExpiryDate > DateTime.Now && p.ExpiryDate <= DateTime.Now.AddDays(7))
                    .Take(10)
                    .Select(p => new ExpiringProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Article = p.Article,
                        ExpiryDate = p.ExpiryDate.Value,
                        DaysLeft = (int)(p.ExpiryDate.Value - DateTime.Now).TotalDays,
                        Quantity = p.Quantity,
                        Location = p.Location ?? "Не указано"
                    }).ToList();

                // График продаж за последние 7 дней
                var salesChart = new List<DailySalesDto>();
                for (int i = 6; i >= 0; i--)
                {
                    var day = targetDate.AddDays(-i);
                    var dayStart = day.Date;
                    var dayEnd = dayStart.AddDays(1);
                    var daySales = _transactionRepository.GetTotalSales(dayStart, dayEnd);

                    salesChart.Add(new DailySalesDto
                    {
                        Date = day.ToString("dd.MM"),
                        Sales = daySales,
                        ItemsCount = _context.Transactions
                            .Where(t => t.Type == TransactionType.Продажа && t.Date >= dayStart && t.Date < dayEnd)
                            .Sum(t => (int?)t.Quantity) ?? 0
                    });
                }

                var result = new DashboardData
                {
                    Stats = stats,
                    Notifications = notifications,
                    UpcomingSupplies = upcomingSupplies,
                    ExpiringProducts = expiringProducts,
                    SalesChart = salesChart
                };

                return Ok(ApiResponse<DashboardData>.Ok(result));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить уведомления
        [HttpGet]
        [Route("notifications")]
        public async Task<IHttpActionResult> GetNotifications()
        {
            try
            {
                var products = _productRepository.GetAll().ToList();
                var notifications = new List<NotificationDto>();

                foreach (var product in products.Where(p => p.Quantity <= p.MinQuantity))
                {
                    notifications.Add(new NotificationDto
                    {
                        Id = product.Id,
                        Title = "Малый остаток",
                        Message = $"Товар '{product.Name}' заканчивается. Осталось: {product.Quantity} шт.",
                        Type = "warning",
                        Date = DateTime.Now,
                        IsRead = false
                    });
                }

                foreach (var product in products.Where(p => p.ExpiryDate.HasValue && p.ExpiryDate <= DateTime.Now))
                {
                    notifications.Add(new NotificationDto
                    {
                        Id = product.Id,
                        Title = "Просроченный товар",
                        Message = $"Товар '{product.Name}' просрочен",
                        Type = "danger",
                        Date = DateTime.Now,
                        IsRead = false
                    });
                }

                return Ok(ApiResponse<IEnumerable<NotificationDto>>.Ok(notifications.Take(20)));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }
    }
}