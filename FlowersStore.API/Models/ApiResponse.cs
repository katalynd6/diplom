using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace FlowersStore.API.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public int StatusCode { get; set; }
        public List<string> Errors { get; set; }

        public ApiResponse()
        {
            Success = true;
            StatusCode = (int)HttpStatusCode.OK;
            Errors = new List<string>();
        }

        public static ApiResponse<T> Ok(T data, string message = "Успешно")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message,
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        public static ApiResponse<T> Error(string message, int statusCode = 400)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode
            };
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponse
    {
        public string Token { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

    public class DashboardData
    {
        public DashboardStats Stats { get; set; }
        public List<NotificationDto> Notifications { get; set; }
        public List<UpcomingSupplyDto> UpcomingSupplies { get; set; }
        public List<ExpiringProductDto> ExpiringProducts { get; set; }
        public List<DailySalesDto> SalesChart { get; set; }
    }

    public class DashboardStats
    {
        public int TotalProducts { get; set; }
        public int LowStockCount { get; set; }
        public int ExpiringCount { get; set; }
        public decimal TodaySales { get; set; }
        public decimal MonthSales { get; set; }
        public int PendingSupplies { get; set; }
        public int ActiveSuppliers { get; set; }
    }

    public class NotificationDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; } // warning, danger, info, success
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
    }

    public class UpcomingSupplyDto
    {
        public int Id { get; set; }
        public string SupplyNumber { get; set; }
        public string SupplierName { get; set; }
        public DateTime ExpectedDate { get; set; }
        public int DaysLeft { get; set; }
        public string Status { get; set; }
    }

    public class ExpiringProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int DaysLeft { get; set; }
        public int Quantity { get; set; }
        public string Location { get; set; }
    }

    public class DailySalesDto
    {
        public string Date { get; set; }
        public decimal Sales { get; set; }
        public int ItemsCount { get; set; }
    }
}