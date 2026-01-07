using BTL_C_.DAL;
using BTL_C_.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_C_.BLL
{
    public class SanPhamBLL
    {
        private SanPhamDAL dal = new SanPhamDAL();
        public List<SanPham> GetActive() => dal.GetAll();
        public void Save(SanPham p) => dal.Create(p);
        public void Remove(int id) => dal.Delete(id);
    }
}