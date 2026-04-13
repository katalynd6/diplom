using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using FlowersStore.API.Models;
using FlowersStore.Application.DTOs;
using FlowersStore.Application.Services;
using FlowersStore.Application.Helpers;

namespace FlowersStore.API.Controllers
{
    [RoutePrefix("api/products")]
    [Authorize]
    public class ProductsController : ApiController
    {
        private readonly ProductService _productService;

        public ProductsController()
        {
            _productService = new ProductService();
        }

        /// Получить все товары
        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> GetAll()
        {
            try
            {
                var products = _productService.GetAllProducts();
                return Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(products));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить товар по ID
        [HttpGet]
        [Route("{id}")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            try
            {
                var product = _productService.GetProductById(id);
                if (product == null)
                    return Content(HttpStatusCode.NotFound, ApiResponse<object>.Error("Товар не найден", 404));

                return Ok(ApiResponse<ProductDto>.Ok(product));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Поиск товаров
        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search([FromUri] ProductSearchDto searchDto)
        {
            try
            {
                if (searchDto == null || string.IsNullOrEmpty(searchDto.SearchTerm))
                {
                    var term = System.Web.HttpContext.Current?.Request.QueryString["term"];
                    if (!string.IsNullOrEmpty(term))
                    {
                        searchDto = new ProductSearchDto { SearchTerm = term };
                    }
                }

                var results = _productService.SearchProducts(searchDto);
                return Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(results));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить товары с малым остатком
        [HttpGet]
        [Route("low-stock")]
        public async Task<IHttpActionResult> GetLowStock()
        {
            try
            {
                var products = _productService.GetLowStockProducts();
                return Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(products));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить истекающие товары
        [HttpGet]
        [Route("expiring")]
        public async Task<IHttpActionResult> GetExpiring([FromUri] int days = 7)
        {
            try
            {
                var products = _productService.GetExpiringProducts(days);
                return Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(products));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Создать товар
        [HttpPost]
        [Route("")]
        [Authorize(Roles = "Администратор,Менеджер")]
        public async Task<IHttpActionResult> Create([FromBody] CreateProductDto dto)
        {
            try
            {
                // В Web API 2 получение ID пользователя из Claims
                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                // Если CurrentUser - статический класс, убедитесь, что он заполнен
                var result = _productService.AddProduct(dto, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Товар успешно создан"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка создания товара"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Обновить товар
        [HttpPut]
        [Route("{id}")]
        [Authorize(Roles = "Администратор,Менеджер")]
        public async Task<IHttpActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("ID не совпадают"));

                var principal = RequestContext.Principal as System.Security.Claims.ClaimsPrincipal;
                var userIdClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                var userId = userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;

                var result = _productService.UpdateProduct(dto, userId);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Товар успешно обновлен"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка обновления товара"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Удалить товар
        [HttpDelete]
        [Route("{id}")]
        [Authorize(Roles = "Администратор")]
        public async Task<IHttpActionResult> Delete(int id)
        {
            try
            {
                var result = _productService.DeleteProduct(id);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Товар успешно удален"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка удаления товара"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Экспорт товаров в Excel
        [HttpGet]
        [Route("export")]
        [Authorize(Roles = "Администратор,Менеджер")]
        public HttpResponseMessage ExportToExcel()
        {
            try
            {
                var excelData = _productService.ExportToExcel();

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(excelData)
                };

                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"Товары_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                return response;
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        /// Получить статистику по товарам
        [HttpGet]
        [Route("stats")]
        public async Task<IHttpActionResult> GetStats()
        {
            try
            {
                var stats = _productService.GetProductStats();
                return Ok(ApiResponse<object>.Ok(stats));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }
    }
}