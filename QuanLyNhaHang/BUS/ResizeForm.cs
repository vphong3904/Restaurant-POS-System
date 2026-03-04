using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhaHang.BUS
{
    public static class ResizeForm
    {
        private const int Padding = 10; // padding duy nhất là 1

        public static IntPtr XuLyResize(Form form, Message m)
        {
            const int WM_NCHITTEST = 0x84;

            const int HTLEFT = 10;
            const int HTRIGHT = 11;
            const int HTTOP = 12;
            const int HTTOPLEFT = 13;
            const int HTTOPRIGHT = 14;
            const int HTBOTTOM = 15;
            const int HTBOTTOMLEFT = 16;
            const int HTBOTTOMRIGHT = 17;

            if (m.Msg == WM_NCHITTEST)
            {
                // Lấy tọa độ chuột trong vùng client của Form
                Point cursor = form.PointToClient(Cursor.Position);

                // Kiểm tra các vùng gần viền của Form với padding = 2
                bool top = cursor.Y <= Padding;
                bool bottom = cursor.Y >= form.ClientSize.Height - Padding;
                bool left = cursor.X <= Padding;
                bool right = cursor.X >= form.ClientSize.Width - Padding;

                // Nếu chuột ở góc, trả về giá trị phù hợp
                if (top && left) return (IntPtr)HTTOPLEFT;
                if (top && right) return (IntPtr)HTTOPRIGHT;
                if (bottom && left) return (IntPtr)HTBOTTOMLEFT;
                if (bottom && right) return (IntPtr)HTBOTTOMRIGHT;
                if (left) return (IntPtr)HTLEFT;
                if (right) return (IntPtr)HTRIGHT;
                if (top) return (IntPtr)HTTOP;
                if (bottom) return (IntPtr)HTBOTTOM;
            }

            return IntPtr.Zero;
        }
    }
}
