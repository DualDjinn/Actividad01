using ActividadPractica01.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Services
{
    public class BillService
    {
        private readonly IBillRepository repository;

        public BillService()
        {
            repository = new BillRespository();
        }

        public List<Domain.Bill> GetBills()
        {
            return repository.GetAllBill();
        }

        public Domain.Bill GetBillByCode(int id)
        {
            return repository.GetBillByCode(id);
        }

        public bool AddBill(Domain.Bill bill)
        {
            return repository.AddBill(bill);
        }

        /*
        public bool DeleteBill(int code)
        {
            return repository.DeleteProduct(code);
        }*/
    }
}
