using RedStore.Model;

namespace RedStore.Repositories
{
    public class ProductRepository  : IProductRepository
    {
        private readonly List<Product> _products = new();

        public List<Product> GetAllProducts() => _products;
        public Product GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id)!;

        public void CreateProduct(Product product)
        {
            product.Id = _products.Count + 1;
            _products.Add(product);
        }
        public void UpdateProduct(Product updatedProduct)
        {
           var existingProduct = GetProductById(updatedProduct.Id);
            if (existingProduct != null)
            {
                _products[existingProduct.Id - 1] = updatedProduct;
            }
        }


        public void DeleteProduct(Product product) => _products.Remove(product);

        
    }
}
