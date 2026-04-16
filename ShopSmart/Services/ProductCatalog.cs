using System.Collections;
using ShopSmart.Helpers;
using ShopSmart.Models;

namespace ShopSmart.Services
{
    public class ProductCatalog : IEnumerable<Product>
    {
        public readonly List<Product> Products = new();

        public int Count => Products.Count;

        public ProductCatalog()
        {
            Products.AddRange(PhysicalProduct.GetSeedData());
            Products.AddRange(DigitalProduct.GetSeedData());
        }

        public Product? FindById(int productId)
            => Products.FirstOrDefault(p => p.ProductId == productId);

        public List<Product> FindByCategory(ProductCategory category)
        {
            Predicate<Product> match = p => p.Category == category;
            return Products.FindAll(match);
        }

        public List<Product> SearchByName(string term)
            => Products
                .Where(p => p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        public List<Product> SearchByPriceRange(decimal min, decimal max)
            => Products.Where(p => p.Price >= min && p.Price <= max).ToList();

        public void AddProduct(Product product)
        {
            Products.Add(product);
            NotificationService.Notify($"Product '{product.ProductName}' added to catalog.", NotificationType.Success);
        }

        public void UpdateProduct(Product updatedProduct)
        {
            var existing = FindById(updatedProduct.ProductId);
            if (existing is null)
            {
                NotificationService.Notify($"Product with ID {updatedProduct.ProductId} not found. Update failed.", NotificationType.Error);
                return;
            }
            int index = Products.IndexOf(existing);
            Products[index] = updatedProduct;
            NotificationService.Notify($"Product '{updatedProduct.ProductName}' updated successfully.", NotificationType.Success);
        }

        public bool RemoveProduct(int productId)
        {
            var product = FindById(productId);
            if (product is null) return false;
            Products.Remove(product);
            NotificationService.Notify($"Product '{product.ProductName}' removed from catalog.", NotificationType.Warning);
            return true;
        }

        public List<Product> SortDefault()
        {
            var arr = Products.ToArray();
            Array.Sort(arr);                      
            return arr.ToList();
        }
        public List<Product> SortWith(SortField field)
        {
            var arr = Products.ToArray();
            Array.Sort(arr, new ProductComparer(field));
            return arr.ToList();
        }

        public decimal CalculateTotalStockValue()
            => Products.Sum(p => p.Price * p.StockQty);


        public IEnumerator<Product> GetEnumerator()    => Products.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator()        => GetEnumerator();
        // Day-5: Load products from persisted DTOs
        public void LoadFromDtos(List<ShopSmart.Models.ProductDto> dtos)
        {
            Products.Clear();
            foreach (var dto in dtos)
                Products.Add(dto.ToProduct());
        }


    }
}
