using FlowersStore.API.Models;
using FlowersStore.Application.DTOs;
using FlowersStore.Application.Services;
using FlowersStore.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace FlowersStore.API.Controllers
{
    [RoutePrefix("api/reports")]
    [Authorize]
    public class ReportsController : ApiController
    {
        private readonly ReportService _reportService;
        private readonly ProductService _productService;
        private readonly TransactionService _transactionService;

        public ReportsController()
        {
            _reportService = new ReportService();
            _productService = new ProductService();
            _transactionService = new TransactionService();
        }

        /// Получить отчет по остаткам
        [HttpGet]
        [Route("stock")]
        public IHttpActionResult GetStockReport([FromUri] DateTime? date)
        {
            try
            {
                var reportDate = date ?? DateTime.Now;
                var report = _reportService.GenerateStockReport(reportDate);
                return Ok(ApiResponse<StockReportDto>.Ok(report));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Экспорт отчета по остаткам в Excel
        [HttpGet]
        [Route("stock/export")]
        public HttpResponseMessage ExportStockReport([FromUri] DateTime? date)
        {
            try
            {
                var reportDate = date ?? DateTime.Now;
                var report = _reportService.GenerateStockReport(reportDate);
                var excelData = _reportService.ExportStockReportToExcel(report);

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(excelData)
                };

                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"Остатки_{reportDate:yyyyMMdd}.xlsx"
                };

                return response;
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        /// Получить отчет по продажам
        [HttpGet]
        [Route("sales")]
        public IHttpActionResult GetSalesReport([FromUri] DateTime? start, [FromUri] DateTime? end)
        {
            try
            {
                var startDate = start ?? DateTime.Now.AddDays(-30);
                var endDate = end ?? DateTime.Now;

                var report = _reportService.GenerateSalesReport(startDate, endDate);
                return Ok(ApiResponse<SalesReportDto>.Ok(report));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Экспорт отчета по продажам в Excel
        [HttpGet]
        [Route("sales/export")]
        public HttpResponseMessage ExportSalesReport([FromUri] DateTime? start, [FromUri] DateTime? end, [FromUri] string format = "excel")
        {
            try
            {
                var startDate = start ?? DateTime.Now.AddDays(-30);
                var endDate = end ?? DateTime.Now;

                var report = _reportService.GenerateSalesReport(startDate, endDate);
                var excelData = _reportService.ExportSalesReportToExcel(report);

                var fileName = $"Продажи_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}";

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(excelData)
                };

                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"{fileName}.xlsx"
                };

                return response;
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        /// Получить топ продаж
        [HttpGet]
        [Route("top-products")]
        public IHttpActionResult GetTopProducts([FromUri] int count = 10)
        {
            try
            {
                var topProducts = _transactionService.GetTopProducts(count);
                return Ok(ApiResponse<Dictionary<string, int>>.Ok(topProducts));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить статистику по дашборду
        [HttpGet]
        [Route("stats")]
        public IHttpActionResult GetStats()
        {
            try
            {
                var productStats = _productService.GetProductStats();
                return Ok(ApiResponse<object>.Ok(productStats));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }
    }
}