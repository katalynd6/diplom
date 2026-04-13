using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public interface IReportRepository : IBaseRepository<Report>
    {
        Report GetByReportNumber(string reportNumber);
        IEnumerable<Report> GetByReportType(ReportType reportType);
        IEnumerable<Report> GetByDateRange(DateTime startDate, DateTime endDate);
        IEnumerable<Report> GetByUser(int userId);
        IEnumerable<Report> GetByCreatedDate(DateTime date); 
        IEnumerable<Report> GetRecentReports(int count = 10);
        IEnumerable<Report> GetByFileFormat(string fileFormat);
        int DeleteOldReports(DateTime olderThan);
        ReportStatistics GetStatistics();
    }

    public class ReportStatistics
    {
        public int TotalReports { get; set; }
        public Dictionary<ReportType, int> ReportsByType { get; set; }
        public Dictionary<string, int> ReportsByUser { get; set; }
        public Dictionary<string, int> ReportsByMonth { get; set; }
        public ReportType MostPopularReportType { get; set; }
        public string MostActiveUser { get; set; }
        public DateTime? LastReportDate { get; set; }
    }
}
