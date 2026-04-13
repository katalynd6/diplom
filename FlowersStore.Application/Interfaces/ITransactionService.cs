using FlowersStore.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Interfaces
{
    public interface ITransactionService
    {
        bool AddTransaction(CreateTransactionDto transactionDto, int userId);
        TransactionDto GetTransactionById(int id);
        IEnumerable<TransactionDto> GetTransactionsByDate(DateTime start, DateTime end);
        IEnumerable<TransactionDto> GetTransactionsByProduct(int productId);
        IEnumerable<TransactionDto> GetTransactionsByType(int type);
        IEnumerable<TransactionDto> GetTransactionsByUser(int userId);
        IEnumerable<TransactionDto> GetTransactionsByDocument(string documentNumber);
        TransactionReportDto GetTransactionReport(DateTime start, DateTime end);
        Dictionary<string, decimal> GetSalesByCategory(DateTime start, DateTime end);
        Dictionary<string, int> GetTopProducts(int count = 10, DateTime? start = null, DateTime? end = null);
        byte[] ExportTransactionsToExcel(DateTime start, DateTime end);
        byte[] ExportReportToExcel(TransactionReportDto report);
    }
}
