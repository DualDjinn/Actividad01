using ActividadPractica01.Domain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPractica01.Data
{
    public class BillRespository : IBillRepository
    {
        public bool AddBill(Bill bill)
        {
            bool result = true;
            SqlTransaction? transaction = null;
            SqlConnection? connection = null;
            try
            {
                connection = DataHelper.GetInstance().OpenConnection();
                connection.Open();
                // A partir de aqui comienza la transaccion
                transaction = connection.BeginTransaction();
                var cmd = new SqlCommand("SP_INSERTAR_MAESTRO", connection, transaction);
                //Sin esta linea nunca va a andar, porque no le estariamos diciendo que cmd es de tipo SP, si no por defecto el cmd seria texto
                cmd.CommandType = CommandType.StoredProcedure;
                //Parametros de entrada
                cmd.Parameters.AddWithValue("@fecha", bill.Date);
                //Parametro de salida
                SqlParameter param = new SqlParameter("@nro_factura", SqlDbType.Int);
                param.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(param);
                cmd.ExecuteNonQuery();

                //Id o codigo de la factura
                int billId = (int)param.Value;

                //Ejecutar tantas veces del sp detalle como filas del detalle tenga
                foreach (var detail in bill.GetDetails())
                {
                    var cmdDetail = new SqlCommand("SP_INSERTAR_DETALLE", connection, transaction);
                    cmdDetail.CommandType = CommandType.StoredProcedure;
                    cmdDetail.Parameters.AddWithValue("nro_factura", billId);
                    cmdDetail.Parameters.AddWithValue("cod_articulo", detail.Product.Code);
                    cmdDetail.Parameters.AddWithValue("precio_unitario", detail.Product.Price);
                    cmdDetail.Parameters.AddWithValue("cantidad", detail.Count);
                    cmdDetail.ExecuteNonQuery();
                }

                //Ahora hay que confirmar la transaccion y ademas devolver el booleano
                transaction.Commit();

            }
            catch (SqlException ex)
            { 
                if(transaction != null)
                {
                    transaction.Rollback();
                }
                result = false;
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
            return result;
        }

        public List<Bill> GetAllBill()
        {
            List<Bill> lst = new List<Bill>();

            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_FACTURAS") as DataTable;
            if (dt != null)
            {
                // Mapear
                foreach (DataRow row in dt.Rows)
                {
                    Bill b = new Bill();
                    b.NmbBill = Convert.ToInt32(row["nro_factura"]);
                    b.Date = Convert.ToDateTime(row["fecha"]);
                    b.Client = Convert.ToInt32(row["cod_cliente"]);
                    lst.Add(b);
                }
            }

            return lst;
        }

        public Bill GetBillByCode(int code)
        {
            throw new NotImplementedException();
        }
    }
}
