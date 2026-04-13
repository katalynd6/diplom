using FlowersStore.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Interfaces
{
    public interface IReportService
    {
        StockReportDto GenerateStockReport(DateTime onDate);
        SalesReportDto GenerateSalesReport(DateTime start, DateTime end);
        byte[] ExportStockReportToExcel(StockReportDto report);
        byte[] ExportSalesReportToExcel(SalesReportDto report);
        bool SaveReport(CreateReportDto reportDto, byte[] fileData, int userId);
        ReportDto GetReportById(int id);
    }
}
