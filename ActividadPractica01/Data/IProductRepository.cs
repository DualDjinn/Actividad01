using ActividadPractica01.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Data
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();
        Product GetProductByCode(int code);
        bool AddProduct(Product product);
        bool DeleteProduct(int code);
    }
}
