using BTL_C_.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_C_.DAL
{
    public class NhanVienDAL
    {
        private string connString = "Server=.;Database=PosDB;Trusted_Connection=True;";

        public List<NhanVien> GetAll()
        {
            var list = new List<NhanVien>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM NhanVien", conn);
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new NhanVien
                        {
                            Id = (int)dr["Id"],
                            FullName = dr["FullName"].ToString(),
                            Role = dr["Role"].ToString(),
                            Status = dr["Status"].ToString(),
                            Phone = dr["Phone"].ToString()
                        });
                    }
                }
            }
            catch
            {
                list.Add(new NhanVien { Id = 1, FullName = "Nguyễn Văn A", Role = "Quản lý", Status = "Đang làm việc", Phone = "0901234567" });
                list.Add(new NhanVien { Id = 2, FullName = "Trần Thị B", Role = "Thu ngân", Status = "Đang làm việc", Phone = "0907654321" });
            }
            return list;
        }
    }
}