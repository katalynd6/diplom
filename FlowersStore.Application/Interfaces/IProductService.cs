using FlowersStore.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Interfaces
{
    public interface IProductService
    {
        IEnumerable<ProductDto> GetAllProducts();
        ProductDto GetProductById(int id);
        ProductDto GetProductByArticle(string article);
        ProductDto GetProductByBarcode(string barcode);
        bool AddProduct(CreateProductDto productDto, int userId);
        bool UpdateProduct(UpdateProductDto productDto, int userId);
        bool DeleteProduct(int id);
        IEnumerable<ProductDto> SearchProducts(ProductSearchDto searchDto);
        IEnumerable<ProductDto> GetProductsByCategory(string category);
        IEnumerable<ProductDto> GetLowStockProducts();
        IEnumerable<ProductDto> GetExpiringProducts(int days = 7);
        IEnumerable<ProductDto> GetProductsBySupplier(int supplierId);
        ProductStatsDto GetProductStats();
        bool ArticleExists(string article, int? excludeId = null);
        bool BarcodeExists(string barcode, int? excludeId = null);
        byte[] ExportToExcel();
        List<CreateProductDto> ImportFromExcel(byte[] fileData);
    }
}
