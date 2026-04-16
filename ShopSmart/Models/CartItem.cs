using ShopSmart.Helpers;

namespace ShopSmart.Models
{
    public struct CartItem
    {
        private int _productId;
        private int _quantity;
        private ProductType _productType;

        public int ProductId
        {
            get { return _productId; }
            set { _productId = value; }
        }

        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        public ProductType ProductType
        {
            get { return _productType; }
            set { _productType = value; }
        }
        public CartItem(int productId, int quantity, ProductType productType)
        {
            ProductId   = productId;
            Quantity    = quantity;
            ProductType = productType;
        }
    }
}
