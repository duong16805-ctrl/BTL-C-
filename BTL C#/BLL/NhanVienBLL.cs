using BTL_C_.DAL;
using BTL_C_.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_C_.BLL
{
    public class NhanVienBLL
    {
        private NhanVienDAL dal = new NhanVienDAL();
        public List<NhanVien> GetList() => dal.GetAll();
    }
}