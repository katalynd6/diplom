using FlowersStore.Application.DTOs;
using FlowersStore.Application.Interfaces;
using FlowersStore.Domain.Entities;
using FlowersStore.Infrastructure.Data;
using FlowersStore.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _supplierRepository;
        private readonly IProductRepository _productRepository;
        private readonly ISupplyRepository _supplyRepository;

        public SupplierService()
        {
            var context = new AppDbContext();
            _supplierRepository = new SupplierRepository(context);
            _productRepository = new ProductRepository(context);
            _supplyRepository = new SupplyRepository(context);
        }

        public IEnumerable<SupplierDto> GetAllSuppliers()
        {
            try
            {
                var suppliers = _supplierRepository.GetAll();
                return suppliers.Select(s => MapToDto(s)).OrderBy(s => s.Name);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения поставщиков: {ex.Message}");
            }
        }

        public SupplierDto GetSupplierById(int id)
        {
            try
            {
                var supplier = _supplierRepository.GetById(id);
                return supplier != null ? MapToDto(supplier) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения поставщика: {ex.Message}");
            }
        }

        public SupplierDto GetSupplierByName(string name)
        {
            try
            {
                var supplier = _supplierRepository.GetByName(name);
                return supplier != null ? MapToDto(supplier) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска поставщика по имени: {ex.Message}");
            }
        }

        public SupplierDto GetSupplierByInn(string inn)
        {
            try
            {
                var supplier = _supplierRepository.GetByInn(inn);
                return supplier != null ? MapToDto(supplier) : null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска поставщика по ИНН: {ex.Message}");
            }
        }

        public bool AddSupplier(CreateSupplierDto dto)
        {
            try
            {
                // Проверка ИНН
                if (!string.IsNullOrEmpty(dto.Inn) && _supplierRepository.GetByInn(dto.Inn) != null)
                    throw new Exception("Поставщик с таким ИНН уже существует");

                var supplier = new Supplier
                {
                    Name = dto.Name,
                    ContactPerson = dto.ContactPerson,
                    Phone = dto.Phone,
                    Email = dto.Email,
                    Address = dto.Address,
                    Inn = dto.Inn,
                    Kpp = dto.Kpp,
                    BankDetails = dto.BankDetails,
                    PaymentDelayDays = dto.PaymentDelayDays,
                    DeliveryTerms = dto.DeliveryTerms,
                    MinOrderAmount = dto.MinOrderAmount,
                    Discount = dto.Discount,
                    Rating = dto.Rating,
                    Notes = dto.Notes,
                    IsActive = dto.IsActive,
                    CreatedAt = DateTime.Now
                };

                _supplierRepository.Add(supplier);
                return _supplierRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении поставщика: {ex.Message}");
            }
        }

        public bool UpdateSupplier(UpdateSupplierDto dto)
        {
            try
            {
                var supplier = _supplierRepository.GetById(dto.Id);
                if (supplier == null)
                    throw new Exception("Поставщик не найден");

                // Проверка ИНН
                if (!string.IsNullOrEmpty(dto.Inn) &&
                    supplier.Inn != dto.Inn &&
                    _supplierRepository.GetByInn(dto.Inn) != null)
                    throw new Exception("Поставщик с таким ИНН уже существует");

                supplier.Name = dto.Name;
                supplier.ContactPerson = dto.ContactPerson;
                supplier.Phone = dto.Phone;
                supplier.Email = dto.Email;
                supplier.Address = dto.Address;
                supplier.Inn = dto.Inn;
                supplier.Kpp = dto.Kpp;
                supplier.BankDetails = dto.BankDetails;
                supplier.PaymentDelayDays = dto.PaymentDelayDays;
                supplier.DeliveryTerms = dto.DeliveryTerms;
                supplier.MinOrderAmount = dto.MinOrderAmount;
                supplier.Discount = dto.Discount;
                supplier.Rating = dto.Rating;
                supplier.Notes = dto.Notes;
                supplier.IsActive = dto.IsActive;
                supplier.UpdatedAt = DateTime.Now;

                _supplierRepository.Update(supplier);
                return _supplierRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении поставщика: {ex.Message}");
            }
        }

        public bool DeleteSupplier(int id)
        {
            try
            {
                var supplier = _supplierRepository.GetById(id);
                if (supplier == null)
                    throw new Exception("Поставщик не найден");

                // Проверяем, есть ли товары от этого поставщика
                var products = _productRepository.Find(p => p.SupplierId == id);
                if (products.Any())
                    throw new Exception("Нельзя удалить поставщика, у которого есть товары");

                _supplierRepository.Delete(id);
                return _supplierRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении поставщика: {ex.Message}");
            }
        }

        public IEnumerable<SupplierDto> SearchSuppliers(string searchTerm)
        {
            try
            {
                var suppliers = _supplierRepository.Search(searchTerm);
                return suppliers.Select(s => MapToDto(s));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка поиска поставщиков: {ex.Message}");
            }
        }

        public IEnumerable<SupplierDto> GetActiveSuppliers()
        {
            try
            {
                var suppliers = _supplierRepository.GetActiveSuppliers();
                return suppliers.Select(s => MapToDto(s));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения активных поставщиков: {ex.Message}");
            }
        }

        public IEnumerable<SupplierBriefDto> GetSuppliersBrief()
        {
            try
            {
                var suppliers = _supplierRepository.GetAll();
                return suppliers.Select(s => new SupplierBriefDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    ContactPerson = s.ContactPerson,
                    Phone = s.Phone,
                    Rating = s.Rating,
                    IsActive = s.IsActive
                }).OrderBy(s => s.Name);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения списка поставщиков: {ex.Message}");
            }
        }

        public Dictionary<int, int> GetProductsCountBySupplier()
        {
            try
            {
                return _productRepository.GetAll()
                    .Where(p => p.SupplierId > 0) // Or check for default value
                    .GroupBy(p => p.SupplierId)
                    .ToDictionary(g => g.Key, g => g.Count());
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения статистики: {ex.Message}");
            }
        }

        public Dictionary<int, decimal> GetTotalSuppliedBySupplier()
        {
            try
            {
                return _supplyRepository.GetAll()
                    .Where(s => s.Status == Domain.Enums.SupplyStatus.Получена)
                    .GroupBy(s => s.SupplierId)
                    .ToDictionary(g => g.Key, g => g.Sum(s => s.TotalAmount));
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения статистики: {ex.Message}");
            }
        }

        public bool InnExists(string inn, int? excludeId = null)
        {
            try
            {
                if (string.IsNullOrEmpty(inn))
                    return false;

                var supplier = _supplierRepository.GetByInn(inn);
                if (supplier == null)
                    return false;

                if (excludeId.HasValue && supplier.Id == excludeId.Value)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка проверки ИНН: {ex.Message}");
            }
        }

        private SupplierDto MapToDto(Supplier supplier)
        {
            var productsCount = _productRepository.Find(p => p.SupplierId == supplier.Id).Count();
            var supplies = _supplyRepository.GetBySupplier(supplier.Id).ToList();
            var suppliesCount = supplies.Count;
            var totalSupplied = supplies.Where(s => s.Status == Domain.Enums.SupplyStatus.Получена)
                                       .Sum(s => s.TotalAmount);

            return new SupplierDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                ContactPerson = supplier.ContactPerson,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address,
                Inn = supplier.Inn,
                Kpp = supplier.Kpp,
                BankDetails = supplier.BankDetails,
                PaymentDelayDays = supplier.PaymentDelayDays,
                DeliveryTerms = supplier.DeliveryTerms,
                MinOrderAmount = supplier.MinOrderAmount,
                Discount = supplier.Discount,
                Rating = supplier.Rating,
                Notes = supplier.Notes,
                IsActive = supplier.IsActive,
                CreatedAt = supplier.CreatedAt,
                ProductsCount = productsCount,
                SuppliesCount = suppliesCount,
                TotalSupplied = totalSupplied
            };
        }
    }
}
