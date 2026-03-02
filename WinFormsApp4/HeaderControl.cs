using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp4
{
    public class HeaderControl : Control
    {
        private string organizationName = "Колледжная библиотека";
        private string userName = "Иванов Иван";
        private string userRole = "Студент";
        private string userGroup = "3ИС23Н";
        public HeaderControl()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(44,62,80);
            this.Height = 80;
        }
        protected override void OnPaint(PaintEventArgs e) 
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(44, 62, 80),
                Color.FromArgb(52, 73, 94),
                90.0F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }

            using (Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                e.Graphics.DrawString(organizationName, titleFont, brush, 75, 15);
            }


            using (Font titleFont = new Font("Segoe UI", 10))
            using (SolidBrush brush = new SolidBrush(Color.LightGray))
            {
                string info = $"{userName} | {userRole} | {userGroup}";
                SizeF textSize = e.Graphics.MeasureString(info, titleFont);
                e.Graphics.DrawString(info, titleFont, brush, this.Width - (int)textSize.Width - 110, 45 );
            }


        }

    }
}
