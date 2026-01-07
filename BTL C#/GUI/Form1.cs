using BTL_C_.BLL;
using BTL_C_.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_C_
{
    public partial class Form1 : Form
    {
        private SanPhamBLL productBLL = new SanPhamBLL();
        private NhanVienBLL staffBLL = new NhanVienBLL();
        private DonHangBLL orderBLL = new DonHangBLL();

        private Panel pnlSidebar, pnlHeader, pnlContent;
        private Label lblTitle;
        private Button btnActiveMenu;

        private readonly Color clrAccent = Color.FromArgb(59, 130, 246);
        private readonly Color clrSidebar = Color.FromArgb(15, 23, 42);
        private readonly Color clrBg = Color.FromArgb(248, 250, 252);

        public Form1()
        {
            this.DoubleBuffered = true;
            InitializeModernUI();
            ShowStaffManagement();
        }

        private void InitializeModernUI()
        {
            this.Text = "POS MASTER - Kiến Trúc 3 Lớp Chuẩn";
            this.Size = new Size(1300, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = clrBg;

            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 280, BackColor = clrSidebar };
            Panel pnlLogo = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(30, 40, 0, 0) };
            Label lblLogo = new Label { Text = "POS PRO", Font = new Font("Segoe UI Black", 22F, FontStyle.Bold), ForeColor = Color.White, AutoSize = true };
            pnlLogo.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(pnlLogo);

            AddMenuBtn("Hệ thống", (s, e) => ShowSystemStats());
            AddMenuBtn("Chấm công", (s, e) => ShowAttendance());
            AddMenuBtn("Sản phẩm", (s, e) => ShowProductManagement());
            AddMenuBtn("Nhân viên", (s, e) => ShowStaffManagement());

            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.White };
            lblTitle = new Label { Text = "Dashboard", Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(40, 28), AutoSize = true };
            pnlHeader.Controls.Add(lblTitle);

            pnlContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40) };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private void AddMenuBtn(string text, EventHandler click)
        {
            Button btn = new Button
            {
                Text = "      " + text,
                Dock = DockStyle.Top,
                Height = 65,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(30, 41, 59) },
                Cursor = Cursors.Hand
            };
            btn.Click += click;
            btn.Click += (s, e) =>
            {
                if (btnActiveMenu != null) btnActiveMenu.BackColor = Color.Transparent;
                btn.BackColor = Color.FromArgb(30, 41, 59);
                btnActiveMenu = btn;
            };
            pnlSidebar.Controls.Add(btn);
            btn.BringToFront();
        }

        private void ShowStaffManagement()
        {
            lblTitle.Text = "Quản Lý Nhân Viên";
            pnlContent.Controls.Clear();
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 80 };
            pnlTop.Controls.Add(CreateActionBtn("THÊM NHÂN VIÊN", clrAccent));
            DataGridView dgv = CreateGrid();
            dgv.DataSource = staffBLL.GetList();
            pnlContent.Controls.Add(dgv);
            pnlContent.Controls.Add(pnlTop);
        }

        private void ShowProductManagement()
        {
            lblTitle.Text = "Quản Lý Sản Phẩm";
            pnlContent.Controls.Clear();
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 80 };
            pnlTop.Controls.Add(CreateActionBtn("THÊM SẢN PHẨM", clrAccent));
            FlowLayoutPanel flp = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
            foreach (var sp in productBLL.GetActive())
            {
                flp.Controls.Add(CreateProductCard(sp));
            }
            pnlContent.Controls.Add(flp);
            pnlContent.Controls.Add(pnlTop);
        }

        private void ShowSystemStats()
        {
            lblTitle.Text = "Báo Cáo Doanh Thu";
            pnlContent.Controls.Clear();
            FlowLayoutPanel flp = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 150 };
            flp.Controls.Add(CreateStatCard("DOANH THU", orderBLL.GetTotalRevenue().ToString("N0") + "đ", clrAccent));
            Button btnPrint = CreateActionBtn("IN HÓA ĐƠN", Color.Black);
            btnPrint.Location = new Point(0, 180);
            btnPrint.Click += (s, e) => PrintInvoice();
            pnlContent.Controls.Add(btnPrint);
            pnlContent.Controls.Add(flp);
        }

        private void ShowAttendance() { lblTitle.Text = "Bảng Chấm Công"; pnlContent.Controls.Clear(); }

        private Button CreateActionBtn(string text, Color color) => new Button { Text = text, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(200, 50), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand, FlatAppearance = { BorderSize = 0 } };

        private Control CreateProductCard(SanPham sp)
        {
            Panel card = new Panel { Size = new Size(240, 260), BackColor = Color.White, Margin = new Padding(0, 0, 30, 30) };
            card.Paint += (s, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(226, 232, 240)), 0, 0, card.Width - 1, card.Height - 1);
            Panel pnlImg = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = sp.ThemeColor };
            Label name = new Label { Text = sp.Name, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Dock = DockStyle.Bottom, Height = 60, TextAlign = ContentAlignment.MiddleCenter };
            card.Controls.Add(name); card.Controls.Add(pnlImg);
            return card;
        }

        private Panel CreateStatCard(string label, string val, Color color)
        {
            Panel p = new Panel { Width = 280, Height = 120, BackColor = Color.White, Margin = new Padding(0, 0, 30, 0) };
            Label l = new Label { Text = label, Top = 25, Left = 25, ForeColor = Color.Gray, AutoSize = true };
            Label v = new Label { Text = val, Top = 50, Left = 25, Font = new Font("Segoe UI Black", 18F, FontStyle.Bold), ForeColor = color, AutoSize = true };
            p.Controls.Add(l); p.Controls.Add(v); return p;
        }

        private DataGridView CreateGrid() => new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowTemplate = { Height = 55 }, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, EnableHeadersVisualStyles = false };

        private void PrintInvoice()
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) => { ev.Graphics.DrawString("BIÊN LAI POS MASTER", new Font("Arial", 20, FontStyle.Bold), Brushes.Black, 100, 100); ev.Graphics.DrawString("Tổng: 54,000đ", new Font("Arial", 14, FontStyle.Bold), Brushes.Blue, 100, 200); };
            PrintPreviewDialog ppd = new PrintPreviewDialog { Document = pd }; ppd.ShowDialog();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: Add initialization code here if needed
        }

    }
}