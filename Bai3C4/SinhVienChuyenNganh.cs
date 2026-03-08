using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3C4
{
    internal class SinhVienChuyenNganh : Sinhvien
    {
        public string chuyennganh { get; set; }
        public double DTB { get; set; }

        public SinhVienChuyenNganh(string masv,string hoten,DateTime ns,string chuyennganh,double dtb) : base(masv,hoten,ns)
        { 
            this.chuyennganh = chuyennganh;
            this.DTB = dtb;
        }

        public string xeploai()
        {
            if (this.DTB >= 8) return "Giỏi";
            if (this.DTB >= 7) return "Khá";
            return "Trung Bình";          
        }

        public override string getInfor()
        {
            return base.getInfor() + $"\r\nChuyên ngành: {chuyennganh}\r\nĐiểm trung bình: {DTB}\r\nXếp loại: {xeploai()}";
        }
    }
}
