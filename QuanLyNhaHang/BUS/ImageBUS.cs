using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhaHang.BUS
{
    public static class ImageBUS
    {
        public static string GetProjectImagesPath()
        {
            return Path.Combine(Directory.GetParent(Application.StartupPath).Parent.FullName,"Images");
        }

        public static string GetImageFullPath(string fileName)
        {
            return Path.Combine(GetProjectImagesPath(), fileName);
        }
    }

}
