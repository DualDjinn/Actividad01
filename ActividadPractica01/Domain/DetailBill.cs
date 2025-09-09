using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ActividadPractica01.Domain
{
    public class DetailBill
    {
        public Product Product { get; set; }
        public int Count { get; set; }

        public float SubTotal()
        {
            return (float)Product.Price * Count;
        }

        public override string ToString()
        {
            return $"*************************************************** \n" +
                   $"DETALLES \n" +
                   $"*************************************************** \n" +
                   $"Producto: {Product.Name}\n" +
                   $"Precio: {Product.Price}\n" +
                   $"Cantidad: {Count} \n" +
                   $"SubTotal: {SubTotal()} \n" +
                   $"*************************************************** \n";
        }
    }
}
