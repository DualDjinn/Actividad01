using ActividadPractica01.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Data
{
    public class ProductRepository : IProductRepository
    {
        public bool AddProduct(Product product)
        {
            bool exists = GetProductByCode(product.Code) != null;
            var parameters = new List<Parameter>
                {
                    new Parameter("@descripcion", product.Name),
                    new Parameter("@stock_minimo", product.StockMinimo),
                    new Parameter("@stock", product.Stock),
                    new Parameter("@pre_unitario", product.Price),
                    new Parameter("@observaciones", product.Observation)
                };

            if (!exists)
            {
                parameters.Add(new Parameter("@cod_articulo", 0));
            }
            else
            {
                parameters.Add(new Parameter("@cod_articulo", product.Code));
            }

            DataTable result = DataHelper.GetInstance().ExecuteSPQuery("SP_GUARDAR_ARTICULO", parameters) as DataTable;
            return result != null && result.Rows.Count > 0;
        }

        public bool DeleteProduct(int code)
        {
            var parameters = new List<Parameter>
                {
                    new Parameter("@cod_articulo", code)
                };

            DataTable result = DataHelper.GetInstance().ExecuteSPQuery("SP_REGISTRAR_BAJA_ARTICULO", parameters) as DataTable;
            return result != null && result.Rows.Count > 0;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> lst = new List<Product>();

            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_ARTICULOS") as DataTable;
            if (dt != null)
            {
                // Mapear
                foreach (DataRow row in dt.Rows)
                {
                    Product p = new Product();
                    p.Code = Convert.ToInt32(row["cod_articulo"]);
                    p.Name = row["descripcion"].ToString();
                    p.StockMinimo = row["stock_minimo"] != DBNull.Value ? Convert.ToInt32(row["stock_minimo"]) : 0;
                    p.Stock = Convert.ToInt32(row["stock"]);
                    p.Price = Convert.ToInt32(row["pre_unitario"]);
                    p.Observation = row["observaciones"].ToString();
                    p.Activo = Convert.ToBoolean(row["esta_activo"]);
                    lst.Add(p);
                }
            }

            return lst;
        }

        public Product GetProductByCode(int code)
        {
            var parameters = new List<Parameter>
                {
                    new Parameter("@cod_articulo", code)
                };

            DataTable result = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_ARTICULO_POR_CODIGO", parameters) as DataTable;
            if (result == null || result.Rows.Count == 0) return null;
            Product p = new Product();
            p.Code = Convert.ToInt32(result.Rows[0]["cod_articulo"]);
            p.Name = result.Rows[0]["descripcion"].ToString();
            p.StockMinimo = Convert.ToInt32(result.Rows[0]["stock_minimo"]);
            p.Stock = Convert.ToInt32(result.Rows[0]["stock"]);
            p.Price = Convert.ToInt32(result.Rows[0]["pre_unitario"]);
            p.Observation = result.Rows[0]["observaciones"].ToString();
            p.Activo = Convert.ToBoolean(result.Rows[0]["esta_activo"]);
            return p;
        }
    }
}
