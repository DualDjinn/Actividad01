using ActividadPractica01.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Data
{
    public interface IBillRepository
    {
        bool AddBill(Bill bill);
        List<Bill> GetAllBill();
        Bill GetBillByCode(int code);
        //bool DeleteBill(int code);
    }
}
