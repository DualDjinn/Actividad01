using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Domain
{
    public class Bill
    {
        public int NmbBill { get; set; } 
        public DateTime Date { get; set; }
        public int Client {  get; set; }

        public Bill()
        {
            details = new List<DetailBill>();
        }
        
        private List<DetailBill> details;

        public List<DetailBill> GetDetails()
        {
            return details;
        }

        public void AddDetail(DetailBill detail)
        {
            if(detail != null)
                details.Add(detail);
        }

        public void Remove(int index)
        {
            details.RemoveAt(index);
        }

        public float Total()
        {
            float total = 0;    
            foreach (var detail in details)
            {
                total += detail.SubTotal();
            }
            return total;
        }

        public override string ToString()
        {
            return $"*************************************************** \n" +
                   $"Numero Factura: {NmbBill}\n" +
                   $"Fecha: {Date}\n" +
                   $"Codigo Cliente: {Client}\n" +
                   $"*************************************************** \n";
        }
    }
}
