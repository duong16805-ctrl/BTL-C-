using BTL_C_.DAL;
using BTL_C_.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_C_.BLL
{
    public class DonHangBLL
    {
        private DonHangDAL dal = new DonHangDAL();
        public decimal GetTotalRevenue() => dal.GetRecent().Sum(x => x.TotalAmount);
        public List<DonHang> GetHistory() => dal.GetRecent();
    }
}