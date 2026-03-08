using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3C4
{
    public class Sinhvien
    {
        //Thuộc tính
        public string MaSV { get; set; }
        public string Hoten { get; set; }
        public DateTime NgaySinh { get; set; }

        //Hàm khởi tạo
        public Sinhvien(string msv,string hoten, DateTime ns)
        {
            this.MaSV = msv;
            this.Hoten = hoten;
            this.NgaySinh = ns;
        }

        public virtual string getInfor()
        {
            return $"Mã sinh viên: {MaSV}\r\nHọ tên: {Hoten}\r\nNgày sinh:{NgaySinh.ToShortDateString()}";
        }
    }


}
