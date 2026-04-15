using RedStore.Model;
using RedStore.Repositories;

namespace RedStore.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
             _repository = repository;
        }
        public List<Product> GetAllProducts() => _repository.GetAllProducts();
        public void CreateProduct(Product product) => _repository.CreateProduct(product);

        public void DeleteProduct(Product product) => _repository.DeleteProduct(product);

        public Product GetProductById(int id) => _repository.GetProductById(id);

        public void UpdateProduct(Product product) => _repository.UpdateProduct(product);
    }
}
