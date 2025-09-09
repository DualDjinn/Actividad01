using ActividadPractica01.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Services
{
    public class ProductService
    {
        private readonly IProductRepository repository;
        public ProductService()
        {
            repository = new ProductRepository();
        }

        public List<Domain.Product> GetAllProducts()
        {
            return repository.GetAllProducts();
        }

        public Domain.Product GetProductByCode(int id)
        {
            return repository.GetProductByCode(id);
        }

        public bool AddProduct(Domain.Product product)
        {
            return repository.AddProduct(product);
        }

        public bool DeleteProduct(int code)
        {
            return repository.DeleteProduct(code);
        }
    }
}
