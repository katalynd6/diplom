using FlowersStore.API.Models;
using FlowersStore.Application.DTOs;
using FlowersStore.Application.Services;
using FlowersStore.Domain.Enums;
using FlowersStore.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace FlowersStore.API.Controllers
{
    [RoutePrefix("api/transactions")]
    [Authorize]
    public class TransactionsController : ApiController
    {
        private readonly TransactionService _transactionService;

        public TransactionsController()
        {
            _transactionService = new TransactionService();
        }

        /// Получить транзакции за период
        [HttpGet]
        [Route("")]
        public IHttpActionResult Get([FromUri] DateTime? start, [FromUri] DateTime? end)
        {
            try
            {
                var startDate = start ?? DateTime.Now.AddDays(-30);
                var endDate = end ?? DateTime.Now;

                var transactions = _transactionService.GetTransactionsByDate(startDate, endDate);
                return Ok(ApiResponse<IEnumerable<TransactionDto>>.Ok(transactions));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить транзакцию по ID
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var transaction = _transactionService.GetTransactionById(id);
                if (transaction == null)
                    return Content(HttpStatusCode.NotFound, ApiResponse<object>.Error("Транзакция не найдена"));

                return Ok(ApiResponse<TransactionDto>.Ok(transaction));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить транзакции по товару
        [HttpGet]
        [Route("product/{productId}")]
        public IHttpActionResult GetByProduct(int productId)
        {
            try
            {
                var transactions = _transactionService.GetTransactionsByProduct(productId);
                return Ok(ApiResponse<IEnumerable<TransactionDto>>.Ok(transactions));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить транзакции по типу
        [HttpGet]
        [Route("type/{type}")]
        public IHttpActionResult GetByType(int type)
        {
            try
            {
                var transactions = _transactionService.GetTransactionsByType(type);
                return Ok(ApiResponse<IEnumerable<TransactionDto>>.Ok(transactions));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Создать транзакцию (поступление)
        [HttpPost]
        [Route("receipt")]
        [Authorize(Roles = "Администратор,Менеджер,Кладовщик")]
        public IHttpActionResult CreateReceipt([FromBody] CreateTransactionDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(string.Join(", ", errors)));
                }

                dto.Type = TransactionType.Поступление;

                // Получение ID пользователя из Claims
                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                var result = _transactionService.AddTransaction(dto, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Поступление успешно создано"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка создания поступления"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Создать транзакцию (продажа)
        [HttpPost]
        [Route("sale")]
        [Authorize(Roles = "Администратор,Менеджер")]
        public IHttpActionResult CreateSale([FromBody] CreateTransactionDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(string.Join(", ", errors)));
                }

                dto.Type = TransactionType.Продажа;

                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                var result = _transactionService.AddTransaction(dto, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Продажа успешно создана"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка создания продажи"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Создать транзакцию (списание)
        [HttpPost]
        [Route("writeoff")]
        [Authorize(Roles = "Администратор,Кладовщик")]
        public IHttpActionResult CreateWriteOff([FromBody] CreateTransactionDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(string.Join(", ", errors)));
                }

                dto.Type = TransactionType.Списание;

                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                var result = _transactionService.AddTransaction(dto, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Списание успешно создано"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка создания списания"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить отчет по транзакциям
        [HttpGet]
        [Route("report")]
        public IHttpActionResult GetReport([FromUri] DateTime? start, [FromUri] DateTime? end)
        {
            try
            {
                var startDate = start ?? DateTime.Now.AddDays(-30);
                var endDate = end ?? DateTime.Now;

                var report = _transactionService.GetTransactionReport(startDate, endDate);
                return Ok(ApiResponse<TransactionReportDto>.Ok(report));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Экспорт транзакций в Excel
        [HttpGet]
        [Route("export")]
        [Authorize(Roles = "Администратор,Менеджер")]
        public HttpResponseMessage ExportToExcel([FromUri] DateTime? start, [FromUri] DateTime? end)
        {
            try
            {
                var startDate = start ?? DateTime.Now.AddDays(-30);
                var endDate = end ?? DateTime.Now;

                var excelData = _transactionService.ExportTransactionsToExcel(startDate, endDate);

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(excelData)
                };

                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"Транзакции_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                return response;
            }
            catch (Exception ex)
            {
                var errorResponse = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
                return errorResponse;
            }
        }
    }
}