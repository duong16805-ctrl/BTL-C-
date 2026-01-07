using BTL_C_.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_C_.DAL
{
    public class SanPhamDAL
    {
        private string connString = "Server=.;Database=PosDB;Trusted_Connection=True;";

        public List<SanPham> GetAll()
        {
            var list = new List<SanPham>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM SanPham", conn);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new SanPham
                        {
                            Id = (int)dr["Id"],
                            Name = dr["Name"].ToString(),
                            Price = (decimal)dr["Price"],
                            Category = dr["Category"].ToString(),
                            Stock = (int)dr["Stock"],
                            ThemeColor = Color.FromArgb((int)dr["ThemeColor"])
                        });
                    }
                }
            }
            catch
            {
                // Dữ liệu mẫu (Mock data) khi chưa kết nối CSDL
                list.Add(new SanPham { Id = 1, Name = "Cà Phê Đen", Price = 25000, Category = "Đồ uống", Stock = 50, ThemeColor = Color.FromArgb(121, 85, 72) });
                list.Add(new SanPham { Id = 2, Name = "Cà Phê Sữa", Price = 29000, Category = "Đồ uống", Stock = 42, ThemeColor = Color.FromArgb(188, 170, 164) });
            }
            return list;
        }
        public void Create(SanPham p) { /* Logic Insert */ }
        public void Update(SanPham p) { /* Logic Update */ }
        public void Delete(int id) { /* Logic Delete */ }
    }
}