using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using FlowersStore.Infrastructure.Data;

namespace FlowersStore.Infrastructure.Repositories
{
    public class ReportRepository : BaseRepository<Report>, IReportRepository
    {
        public ReportRepository(AppDbContext context) : base(context)
        {
        }

        public Report GetByReportNumber(string reportNumber)
        {
            if (string.IsNullOrEmpty(reportNumber))
                return null;

            return _dbSet
                .Include(r => r.CreatedByUser)
                .FirstOrDefault(r => r.ReportNumber == reportNumber && !r.IsDeleted);
        }

        public IEnumerable<Report> GetByReportType(ReportType reportType)
        {
            return _dbSet
                .Include(r => r.CreatedByUser)
                .Where(r => r.ReportType == reportType && !r.IsDeleted)
                .OrderByDescending(r => r.GeneratedAt)
                .ToList();
        }

        public IEnumerable<Report> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return _dbSet
                .Include(r => r.CreatedByUser)
                .Where(r => r.GeneratedAt >= startDate
                            && r.GeneratedAt <= endDate
                            && !r.IsDeleted)
                .OrderByDescending(r => r.GeneratedAt)
                .ToList();
        }

        public IEnumerable<Report> GetByUser(int userId)
        {
            return _dbSet
                .Include(r => r.CreatedByUser)
                .Where(r => r.CreatedByUserId == userId && !r.IsDeleted)
                .OrderByDescending(r => r.GeneratedAt)
                .ToList();
        }

        public IEnumerable<Report> GetByCreatedDate(DateTime date)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return _dbSet
                .Include(r => r.CreatedByUser)
                .Where(r => r.GeneratedAt >= startOfDay
                            && r.GeneratedAt < endOfDay
                            && !r.IsDeleted)
                .OrderByDescending(r => r.GeneratedAt)
                .ToList();
        }

        public IEnumerable<Report> GetRecentReports(int count = 10)
        {
            return _dbSet
                .Include(r => r.CreatedByUser)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.GeneratedAt)
                .Take(count)
                .ToList();
        }

        public IEnumerable<Report> GetByFileFormat(string fileFormat)
        {
            if (string.IsNullOrEmpty(fileFormat))
                return new List<Report>();

            return _dbSet
                .Include(r => r.CreatedByUser)
                .Where(r => r.FileFormat == fileFormat && !r.IsDeleted)
                .OrderByDescending(r => r.GeneratedAt)
                .ToList();
        }

        public int DeleteOldReports(DateTime olderThan)
        {
            var oldReports = _dbSet
                .Where(r => r.GeneratedAt < olderThan && !r.IsDeleted)
                .ToList();

            foreach (var report in oldReports)
            {
                report.IsDeleted = true;
                report.UpdatedAt = DateTime.Now;
                _dbSet.Attach(report);
                _context.Entry(report).State = EntityState.Modified;
            }

            return _context.SaveChanges();
        }

        public ReportStatistics GetStatistics()
        {
            var reports = _dbSet
                .Include(r => r.CreatedByUser)
                .Where(r => !r.IsDeleted)
                .ToList();

            var statistics = new ReportStatistics
            {
                TotalReports = reports.Count,
                ReportsByType = new Dictionary<ReportType, int>(),
                ReportsByUser = new Dictionary<string, int>(),
                ReportsByMonth = new Dictionary<string, int>()
            };

            // Статистика по типам отчетов
            foreach (ReportType type in Enum.GetValues(typeof(ReportType)))
            {
                var count = reports.Count(r => r.ReportType == type);
                if (count > 0)
                {
                    statistics.ReportsByType[type] = count;
                }
            }

            // Находим самый популярный тип отчета
            if (statistics.ReportsByType.Any())
            {
                statistics.MostPopularReportType = statistics.ReportsByType
                    .OrderByDescending(x => x.Value)
                    .First().Key;
            }

            // Статистика по пользователям
            foreach (var report in reports)
            {
                var userName = report.CreatedByUser?.FullName ?? "Неизвестный";
                if (statistics.ReportsByUser.ContainsKey(userName))
                    statistics.ReportsByUser[userName]++;
                else
                    statistics.ReportsByUser[userName] = 1;
            }

            // Находим самого активного пользователя
            if (statistics.ReportsByUser.Any())
            {
                statistics.MostActiveUser = statistics.ReportsByUser
                    .OrderByDescending(x => x.Value)
                    .First().Key;
            }

            // Статистика по месяцам (последние 12 месяцев)
            var today = DateTime.Now;
            for (int i = 11; i >= 0; i--)
            {
                var monthDate = today.AddMonths(-i);
                var monthName = monthDate.ToString("MMMM yyyy");
                var count = reports.Count(r => r.GeneratedAt.Year == monthDate.Year
                                                && r.GeneratedAt.Month == monthDate.Month);
                statistics.ReportsByMonth[monthName] = count;
            }

            // Дата последнего отчета
            if (reports.Any())
            {
                statistics.LastReportDate = reports.Max(r => r.GeneratedAt);
            }

            return statistics;
        }
    }
}