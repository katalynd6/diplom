using FlowersStore.Application.DTOs;
using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Interfaces
{
    public interface IInventoryService
    {
        InventoryDto CreateInventory(CreateInventoryDto inventoryDto, int userId);
        InventoryDto GetInventoryById(int id);
        InventoryDto GetInventoryByNumber(string number);
        IEnumerable<InventoryDto> GetAllInventories();
        IEnumerable<InventoryDto> GetInventoriesByStatus(InventoryStatus status);
        IEnumerable<InventoryDto> GetPendingInventories();
        bool StartInventory(int inventoryId);
        bool CountItem(CountInventoryItemDto countDto, int userId);
        bool CompleteInventory(int inventoryId);
        bool ApproveInventory(int inventoryId, int userId);
        bool CancelInventory(int inventoryId, string reason);
        InventoryDto GetInventorySummary(int inventoryId);
        byte[] ExportInventoryReport(int inventoryId);
    }
}
