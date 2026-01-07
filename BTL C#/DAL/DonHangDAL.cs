using BTL_C_.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_C_.DAL
{
    public class DonHangDAL
    {
        private string connString = "Server=.;Database=PosDB;Trusted_Connection=True;";
        public List<DonHang> GetRecent()
        {
            return new List<DonHang> { new DonHang { Id = "HD001", OrderDate = DateTime.Now, TotalAmount = 54000 } };
        }
    }
}