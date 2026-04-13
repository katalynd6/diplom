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

namespace FlowersStore.API.Controllers
{
    [RoutePrefix("api/suppliers")]
    [Authorize]
    public class SuppliersController : ApiController
    {
        private readonly SupplierService _supplierService;

        public SuppliersController()
        {
            _supplierService = new SupplierService();
        }

        /// Получить всех поставщиков
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var suppliers = _supplierService.GetAllSuppliers();
                return Ok(ApiResponse<IEnumerable<SupplierDto>>.Ok(suppliers));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить поставщика по ID
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var supplier = _supplierService.GetSupplierById(id);
                if (supplier == null)
                    return Content(HttpStatusCode.NotFound, ApiResponse<object>.Error("Поставщик не найден"));

                return Ok(ApiResponse<SupplierDto>.Ok(supplier));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Поиск поставщиков
        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search([FromUri] string term)
        {
            try
            {
                var results = _supplierService.SearchSuppliers(term);
                return Ok(ApiResponse<IEnumerable<SupplierDto>>.Ok(results));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить активных поставщиков
        [HttpGet]
        [Route("active")]
        public IHttpActionResult GetActive()
        {
            try
            {
                var suppliers = _supplierService.GetActiveSuppliers();
                return Ok(ApiResponse<IEnumerable<SupplierDto>>.Ok(suppliers));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Получить краткую информацию о поставщиках
        [HttpGet]
        [Route("brief")]
        public IHttpActionResult GetBrief()
        {
            try
            {
                var suppliers = _supplierService.GetSuppliersBrief();
                return Ok(ApiResponse<IEnumerable<SupplierBriefDto>>.Ok(suppliers));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Создать поставщика
        [HttpPost]
        [Route("")]
        [Authorize(Roles = "Администратор")]
        public IHttpActionResult Create([FromBody] CreateSupplierDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(string.Join(", ", errors)));
                }

                var result = _supplierService.AddSupplier(dto);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Поставщик успешно создан"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка создания поставщика"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Обновить поставщика
        [HttpPut]
        [Route("{id}")]
        [Authorize(Roles = "Администратор")]
        public IHttpActionResult Update(int id, [FromBody] UpdateSupplierDto dto)
        {
            try
            {
                if (id != dto.Id)
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("ID не совпадают"));

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(string.Join(", ", errors)));
                }

                var result = _supplierService.UpdateSupplier(dto);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Поставщик успешно обновлен"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка обновления поставщика"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }

        /// Удалить поставщика
        [HttpDelete]
        [Route("{id}")]
        [Authorize(Roles = "Администратор")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var result = _supplierService.DeleteSupplier(id);

                if (result)
                    return Ok(ApiResponse<object>.Ok(null, "Поставщик успешно удален"));

                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error("Ошибка удаления поставщика"));
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, ApiResponse<object>.Error(ex.Message));
            }
        }
    }
}