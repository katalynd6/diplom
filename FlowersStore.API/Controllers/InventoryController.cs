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
using System.Web.Http;

namespace FlowersStore.API.Controllers
{
    [RoutePrefix("api/inventory")]
    [Authorize]
    public class InventoryController : ApiController
    {
        private readonly InventoryService _inventoryService;

        public InventoryController()
        {
            _inventoryService = new InventoryService();
        }

        /// Получить все инвентаризации
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var inventories = _inventoryService.GetAllInventories();
                return Ok(ApiResponse<IEnumerable<InventoryDto>>.Ok(inventories));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить инвентаризацию по ID
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var inventory = _inventoryService.GetInventoryById(id);
                if (inventory == null)
                    return Content(HttpStatusCode.NotFound, ApiResponse<object>.Error("Инвентаризация не найдена"));

                return Ok(ApiResponse<InventoryDto>.Ok(inventory));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить инвентаризации по статусу
        [HttpGet]
        [Route("status/{status}")]
        public IHttpActionResult GetByStatus(int status)
        {
            try
            {
                var inventories = _inventoryService.GetInventoriesByStatus((InventoryStatus)status);
                return Ok(ApiResponse<IEnumerable<InventoryDto>>.Ok(inventories));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Создать инвентаризацию
        [HttpPost]
        [Route("")]
        [Authorize(Roles = "Администратор,Кладовщик")]
        public IHttpActionResult Create([FromBody] CreateInventoryDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(string.Join(", ", errors)));
                }

                // Получение ID пользователя из Claims
                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                var result = _inventoryService.CreateInventory(dto, userId);

                if (result != null)
                    return Ok(ApiResponse<InventoryDto>.Ok(result, "Инвентаризация успешно создана"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка создания инвентаризации"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Начать инвентаризацию
        [HttpPost]
        [Route("{id}/start")]
        [Authorize(Roles = "Администратор,Кладовщик")]
        public IHttpActionResult Start(int id)
        {
            try
            {
                var result = _inventoryService.StartInventory(id);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Инвентаризация начата"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка начала инвентаризации"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Подсчитать товар в инвентаризации
        [HttpPost]
        [Route("count")]
        [Authorize(Roles = "Администратор,Кладовщик")]
        public IHttpActionResult CountItem([FromBody] CountInventoryItemDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(string.Join(", ", errors)));
                }

                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                var result = _inventoryService.CountItem(dto, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Товар подсчитан"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка подсчета товара"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Завершить инвентаризацию
        [HttpPost]
        [Route("{id}/complete")]
        [Authorize(Roles = "Администратор,Кладовщик")]
        public IHttpActionResult Complete(int id)
        {
            try
            {
                var result = _inventoryService.CompleteInventory(id);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Инвентаризация завершена"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка завершения инвентаризации"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }
        
        /// Утвердить инвентаризацию
        [HttpPost]
        [Route("{id}/approve")]
        [Authorize(Roles = "Администратор")]
        public IHttpActionResult Approve(int id)
        {
            try
            {
                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                var result = _inventoryService.ApproveInventory(id, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Инвентаризация утверждена"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка утверждения инвентаризации"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Отменить инвентаризацию
        [HttpPost]
        [Route("{id}/cancel")]
        [Authorize(Roles = "Администратор")]
        public IHttpActionResult Cancel(int id, [FromBody] string reason)
        {
            try
            {
                var result = _inventoryService.CancelInventory(id, reason);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Инвентаризация отменена"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка отмены инвентаризации"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Экспорт результатов инвентаризации в Excel
        [HttpGet]
        [Route("{id}/export")]
        [Authorize(Roles = "Администратор,Кладовщик")]
        public HttpResponseMessage ExportToExcel(int id)
        {
            try
            {
                var excelData = _inventoryService.ExportInventoryReport(id);

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(excelData)
                };

                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"Инвентаризация_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                return response;
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }
    }
}