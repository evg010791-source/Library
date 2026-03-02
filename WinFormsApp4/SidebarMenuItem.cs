using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp4
{
    public class SidebarMenuItem
    {
        public string Text { get; set; }
        public Image Icon { get; set; }
        public bool IsHovered { get; set; }
        public bool IsExpandable { get; set; }
        public bool IsExpanded { get; set; }
        public List<SidebarMenuItem> SubItems { get; set; } = new List<SidebarMenuItem>();
        public Image ExpandedIcon { get; set; }
        public Image CollapsedIcon { get; set; }
    }
}
