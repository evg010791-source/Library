namespace WinFormsApp4
{
    public partial class MainForm : Form
    {
        private HeaderControl header;
        private Button SidebarButton;
        private Panel contentPanel;
        private Sidebar sidebar;
        public MainForm()
        {
            
            InitializeForm();
            InitializeControls();
        }

        public void InitializeForm()
        {
            this.Text = "Колледжная библиотека";
            this.Size = new Size(1200, 700);

            this.StartPosition = FormStartPosition.CenterScreen;

            this.MinimumSize = new Size(800, 500);
            this.BackColor = Color.FromArgb(240, 242, 245);

            this.DoubleBuffered = true;
        }

        public void InitializeControls()
        {
            header = new HeaderControl()
            {
                Location = new Point(0, 0),
                Size = new Size(this.ClientSize.Width, 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(header);
            SidebarButton = new Button
            {
                Location = new Point(10, 90),
                Size = new Size(30, 30),
                BackColor = Color.FromArgb(52, 73, 94),
                Anchor = AnchorStyles.Left | AnchorStyles.Top
            };
            SidebarButton.Click += SidebarButton_Click;
            this.Controls.Add(SidebarButton);

            contentPanel = new Panel
            {
                Location = new Point(250, 80),
                Size = new Size(this.ClientSize.Width - 250, this.ClientSize.Height - 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White
            };
            this.Controls.Add(contentPanel);

            sidebar = new Sidebar
            {
                Location = new Point(0, 80),
                Size = new Size(250, this.ClientSize.Height - 80),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            sidebar.StateChanged += Sidebar_StateChanged;
            

            this.Controls.Add(sidebar);
        }

        private void Sidebar_StateChanged(object? sender, bool e)
        {
            if (sidebar.IsExpanded)
            {
                contentPanel.Location = new Point(250, 80);
                contentPanel.Size = new Size(this.ClientSize.Width - 250, this.ClientSize.Height - 80);
                SidebarButton.Text = "->";
            } else
            {
                contentPanel.Location = new Point(50, 80);
                contentPanel.Size = new Size(this.ClientSize.Width - 50, this.ClientSize.Height - 80);
                SidebarButton.Text = "<-";
            }
        }

        private void SidebarButton_Click(object? sender, EventArgs e)
        {
            sidebar.Start();           
        }
    }
}
