using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp4
{
    public class Sidebar : Control
    {
        private List<SidebarMenuItem> menuItems;
        private System.Windows.Forms.Timer slideTimer;
        private System.Windows.Forms.Timer animTimer;
        private const int ANIM_SPEED = 15;
        private int profileSubitemsHeight = 0;
        private const int MaxHeight = 120;
        private bool isProfileExpanded = false;
        private int targetWidth;
        private const int expandedWidth = 250;
        private const int collapsedWidth = 50;
        private bool isExpanded = true;
        private int speed = 20;

        public bool IsExpanded => isExpanded;

        public event EventHandler<bool> StateChanged;

        public Sidebar()
        {
            this.DoubleBuffered = true;

            this.BackColor = Color.FromArgb(52, 73, 94);
            this.Width = 250;

            InitializeMenuItems();
            SetupSlideAnimation();
            SetupAnim();
        }
        private void SetupAnim()
        {
            animTimer = new();
            animTimer.Interval = 15;
            animTimer.Tick += AnimTimer_Tick;
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            if (isProfileExpanded && profileSubitemsHeight < MaxHeight)
            {
                profileSubitemsHeight += ANIM_SPEED;
                if (profileSubitemsHeight > MaxHeight) 
                    profileSubitemsHeight = MaxHeight;

                this.Invalidate();
            } 
            else if (!isProfileExpanded && profileSubitemsHeight > 0)
            {
                profileSubitemsHeight -= ANIM_SPEED;
                if (profileSubitemsHeight < 0)
                {
                    profileSubitemsHeight = 0;
                    animTimer.Stop();
                }
                this.Invalidate();
            } 
            else
            {
                animTimer.Stop();
            }
        }

        private void SetupSlideAnimation()
        {
            slideTimer = new System.Windows.Forms.Timer();
            slideTimer.Interval = 10;
            slideTimer.Tick += SlideTimer_Tick;
        }

        private void SlideTimer_Tick(object? sender, EventArgs e)
        {
            if (this.Width != targetWidth)
            {
                if (this.Width < targetWidth)
                {
                    this.Width = Math.Min(this.Width + speed, targetWidth);
                }
                else
                {
                    this.Width = Math.Max(this.Width - speed, targetWidth);
                }
                this.Invalidate();

                StateChanged?.Invoke(this, isExpanded);
            }
            else
            {
                slideTimer.Stop();
            }
        }
        public void Start()
        {
            isExpanded = !isExpanded;
            targetWidth = isExpanded ? expandedWidth : collapsedWidth;
            slideTimer.Start();
        }

        private void InitializeMenuItems()
        {
            menuItems = new List<SidebarMenuItem>
            {
                new SidebarMenuItem
                {
                    Text = "Профиль",
                    IsExpandable = true,
                    SubItems = new List<SidebarMenuItem>
                    {
                        new SidebarMenuItem { Text = "Личные данные" },
                        new SidebarMenuItem { Text = "Статистика" },
                        new SidebarMenuItem { Text = "Настройки" }
                    }
                },
                new SidebarMenuItem { Text = "Книги" },
                new SidebarMenuItem { Text = "Мои Книги" },
                new SidebarMenuItem { Text = "Рекомендации" }
            };
        }
        protected override void OnPaint(PaintEventArgs e) 
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(52, 73, 94),
                Color.FromArgb(44, 62, 80),                
                90.0F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }

            if (isExpanded == true)
            {
                DrawExpandedSidebar(e.Graphics);
            }
            else
            {
                DrawCollapsedSidebar(e.Graphics);
            }               
        }

        private void DrawExpandedSidebar(Graphics g)
        {
            int y = 60;
            foreach (var item in menuItems)
            {
                DrawExpandedMenuItem(g, item, ref y);
                if (item.Text == "Профиль" && item.IsExpanded && profileSubitemsHeight > 0)
                {
                    int x = y;
                    foreach (var subItem in item.SubItems)
                    {
                        DrawExpandedSubMenuItem(g, subItem, ref x);
                    }
                    y = x;
                }
            }
        }

        private void DrawExpandedSubMenuItem(Graphics g, SidebarMenuItem subItem, ref int x)
        {
            Rectangle itemRect = new Rectangle();
            if (subItem.IsHovered)
            {
                using (SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                {
                    g.FillRectangle(hoverBrush, itemRect);
                }
            }

            using (Font font = new Font("Segue UI", 12))
            using (SolidBrush solidBrush = new SolidBrush(Color.Black))
            {
                g.DrawString(subItem.Text, font, solidBrush, 15, x + 10);
            }
            x += 35;

        }

        private void DrawCollapsedSidebar(Graphics g)
        {
            int y = 60;
            foreach (var item in menuItems)
            {
                DrawCollapsedMenuItem(g, item, ref y);
            }
        }

        private void DrawCollapsedMenuItem(Graphics g, SidebarMenuItem item, ref int y)
        {
            Rectangle itemRect = new Rectangle(5, y, this.Width - 10, 40);
            if (item.IsHovered == true)
            {
                using (SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                {
                    g.FillRectangle(hoverBrush, itemRect);
                }
            }

            using (Font font = new Font("Segue UI", 12))
            using (SolidBrush solidBrush = new SolidBrush(Color.White))
            {
                string firstChar = item.Text[0].ToString();
                g.DrawString(firstChar, font, solidBrush, 15, y + 10);
            }
            y += 40;
        }
       
        private void DrawExpandedMenuItem(Graphics g, SidebarMenuItem item, ref int y)
        {
            Rectangle itemRect = new Rectangle(5, y, this.Width - 10, 40);
            if (item.IsHovered == true)
            {
                using (SolidBrush hoverBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                {
                    g.FillRectangle(hoverBrush, itemRect);
                }
            }

            using (Font font = new Font("Segue UI", 12))
            using (SolidBrush solidBrush = new SolidBrush(Color.White))
            {
                g.DrawString(item.Text, font, solidBrush, 15, y + 10);
            }
            y += 40;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int y = 60;
            foreach (var item in menuItems)
            {
                CheckHover(item, e.Location, ref y);

                if (item.Text == "Профиль" && isExpanded == true && item.IsExpandable)
                {
                    foreach (var subitem in item.SubItems)
                    {
                        CheckSubItemHover(subitem, e.Location, ref y);

                    }
                }
            }

            this.Invalidate();
            base.OnMouseMove(e);
        }

        private void CheckSubItemHover(SidebarMenuItem subitem, Point location, ref int y)
        {
            Rectangle itemRect = new Rectangle(25, y, this.Width - 30, 35);
            subitem.IsHovered = itemRect.Contains(location);
            y += 40;
        }

        private void CheckHover(SidebarMenuItem item, Point mouseLoc, ref int y)
        {
            Rectangle itemRect = new Rectangle(5, y, this.Width - 10, 40);
            item.IsHovered = itemRect.Contains(mouseLoc);
            y += 40;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int y = 60;
            foreach (var item in menuItems)
            {
                if (CheckClick(item, e.Location, ref y)) 
                    return;
                
                if (item.Text == "Профиль" && item.IsExpanded)
                {
                    foreach(var subitem in item.SubItems)
                    {
                        if (CheckSubItemClick(subitem, e.Location, ref y))
                            return;                
                    }
                }   
            }
            base.OnMouseClick(e);
        }
        private bool CheckSubItemClick(SidebarMenuItem item, Point mouseLoc, ref int y)
        {
            Rectangle itemRect = new Rectangle(25, y, this.Width - 30, 35);
            if (itemRect.Contains(mouseLoc)) 
            {
                MenuItemClicked?.Invoke(this, item);
                this.Invalidate();
                return true;
            }

            y += 35;
            return false;
        }
        private bool CheckClick(SidebarMenuItem item, Point mouseLoc, ref int y)
        {
            
            Rectangle itemRect = new Rectangle(5, y, this.Width - 10, 40);
            if (itemRect.Contains(mouseLoc))
            {
                if (item.IsExpandable)
                {
                    isProfileExpanded = !isProfileExpanded;
                    item.IsExpanded = isProfileExpanded;
                    animTimer.Start();
                }
                else
                {
                    MenuItemClicked?.Invoke(this, item);
                }
                this.Invalidate();
                return true;
            }
            y += 40;
            return false;
        }

        public event EventHandler<SidebarMenuItem> MenuItemClicked;
    }
}
