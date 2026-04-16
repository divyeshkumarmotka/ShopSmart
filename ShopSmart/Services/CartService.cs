using ShopSmart.Helpers;
using ShopSmart.Models;
using ShopSmart.Models.Exceptions;

namespace ShopSmart.Services
{
    public class CartService
    {
        private readonly List<CartItem>  _cart    = new();
        private readonly ProductCatalog  _catalog;

        public CartService(ProductCatalog catalog) => _catalog = catalog;

        public IReadOnlyList<CartItem> Items => _cart.AsReadOnly();
        public int Count => _cart.Count;

        public void AddToCart(int productId, int quantity)
        {
            var product = GetProductOrThrow(productId);

            if (product.StockQty < quantity)
                throw new OutOfStockException(product.ProductName, quantity, product.StockQty);

            product.StockQty -= quantity;

            var existing = _cart.FindIndex(c => c.ProductId == productId);
            if (existing >= 0)
            {
                var item = _cart[existing];
                item.Quantity += quantity;
                _cart[existing] = item;
            }
            else
            {
                _cart.Add(new CartItem(productId, quantity, product.ProductType));
            }

            NotificationService.Notify(
                $"'{product.ProductName}' ×{quantity} added to cart. Stock remaining: {product.StockQty}",
                NotificationType.Success);
        }
        public void RemoveFromCart(int displayIndex)
        {
            int idx = displayIndex - 1;
            if (idx < 0 || idx >= _cart.Count)
                throw new ShopSmartException($"Invalid cart index '{displayIndex}'. Valid range: 1–{_cart.Count}.");

            var item    = _cart[idx];
            var product = _catalog.FindById(item.ProductId);
            if (product is not null) product.StockQty += item.Quantity;

            _cart.RemoveAt(idx);
            NotificationService.Notify("Item removed from cart and stock restored.", NotificationType.Warning);
        }

        public void UpdateQuantity(int displayIndex, int newQuantity)
        {
            int idx = displayIndex - 1;
            if (idx < 0 || idx >= _cart.Count)
                throw new ShopSmartException($"Invalid cart index '{displayIndex}'.");

            var item    = _cart[idx];
            var product = GetProductOrThrow(item.ProductId);

            int delta = newQuantity - item.Quantity;
            if (delta > 0 && product.StockQty < delta)
                throw new OutOfStockException(product.ProductName, delta, product.StockQty);

            product.StockQty -= delta;
            item.Quantity     = newQuantity;
            _cart[idx]        = item;

            NotificationService.Notify($"Quantity updated to {newQuantity}.", NotificationType.Success);
        }

        public decimal CalculateSubtotal()
            => _cart.Sum(item =>
            {
                var p = _catalog.FindById(item.ProductId);
                return p is null ? 0m : p.Price * item.Quantity;
            });

        public decimal ApplyCoupon(string couponCode, decimal subtotal)
        {
            return couponCode.ToLower() switch
            {
                "save10"   => subtotal * 0.10m,
                "save20"   => subtotal * 0.20m,
                "flat500"  => subtotal >= 500m  ? 500m  : throw new InvalidCouponException(couponCode, "Order must be ≥ ₹500."),
                "flat1000" => subtotal >= 5000m ? 1000m : throw new InvalidCouponException(couponCode, "Order must be ≥ ₹5000."),
                "newuser"  => subtotal * 0.15m,
                _          => throw new InvalidCouponException(couponCode, "Code does not exist."),
            };
        }

        public void DisplayCart(string couponCode = "")
        {
            if (_cart.Count == 0)
            {
                NotificationService.Notify("Your cart is empty.", NotificationType.Warning);
                return;
            }

            decimal subtotal = RenderCartRows();
            decimal discount = ResolveDiscount(couponCode, subtotal);
            RenderCartTotals(subtotal, discount, couponCode);
        }

        private decimal RenderCartRows()
        {
            Console.WriteLine(new string('■', 75));
            Console.WriteLine($"■ {"YOUR SHOPPING CART (" + _cart.Count + " items)",-71} ■");
            Console.WriteLine(new string('■', 75));
            Console.WriteLine($"■ {"#",-4}■ {"Product",-20}■ {"Qty",-6}■ {"Price",-12}■ {"Subtotal",-14}■");
            Console.WriteLine(new string('■', 75));

            decimal subtotal = 0m;
            int     index    = 1;

            foreach (var item in _cart)
            {
                var product = _catalog.FindById(item.ProductId);
                if (product is null) continue;

                decimal lineTotal = item.Quantity * product.Price;
                subtotal += lineTotal;

                Console.WriteLine(
                    $"■ {index.ToString(),-4}■ {product.ProductName,-20}■ {item.Quantity.ToString(),-6}" +
                    $"■ {"₹" + product.Price.ToString("N0"),-12}■ {"₹" + lineTotal.ToString("N0"),-14}■");
                index++;
            }

            Console.WriteLine(new string('■', 75));
            return subtotal;
        }

        private decimal ResolveDiscount(string couponCode, decimal subtotal)
        {
            if (string.IsNullOrWhiteSpace(couponCode)) return 0m;
            try   { return ApplyCoupon(couponCode, subtotal); }
            catch (InvalidCouponException ex)
            {
                NotificationService.Notify(ex.Message, NotificationType.Warning);
                return 0m;
            }
        }

        private static void RenderCartTotals(decimal subtotal, decimal discount, string couponCode)
        {
            decimal gst      = PriceHelper.CalculateGst(subtotal);
            decimal delivery = PriceHelper.CalculateDelivery(subtotal);
            decimal total    = subtotal + gst - discount + delivery;

            Console.WriteLine($"■ {"Subtotal",-50}{"₹" + subtotal.ToString("N0"),-20}■");
            Console.WriteLine($"■ {"GST (18%)",-50}{"₹" + gst.ToString("N0"),-20}■");
            Console.WriteLine($"■ {"Delivery",-50}{(delivery == 0 ? "FREE" : "₹" + delivery.ToString("N0")),-20}■");

            if (discount > 0)
                Console.WriteLine($"■ {"Discount (" + couponCode.ToUpper() + ")",-50}{"-₹" + discount.ToString("N0"),-20}■");

            Console.WriteLine(new string('■', 75));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"■ {"TOTAL PAYABLE",-50}{"₹" + total.ToString("N0"),-20}■");
            Console.ResetColor();
            Console.WriteLine(new string('■', 75));
        }

        private Product GetProductOrThrow(int productId)
        {
            var product = _catalog.FindById(productId);
            if (product is null) throw new ProductNotFoundException(productId);
            return product;
        }
    }
}
