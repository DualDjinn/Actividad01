using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Domain
{
    public class Product
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public int StockMinimo { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public string Observation { get; set; }
        public bool Activo { get; set; }

        public override string ToString()
        {
            return $"*************************************************** \n" +
                   $"Codigo: {Code}\n" +
                   $"Nombre: {Name}\n" +
                   $"Stock Minimo: {StockMinimo}\n" +
                   $"Stock Actual: {Stock}\n" +
                   $"Precio: ${Price}\n" +
                   $"Observaciones: {Observation}\n" +
                   $"Producto Activo: {Activo}\n" +
                   $"*************************************************** \n";
        }
    }
}
