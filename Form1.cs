using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace CrochetBusinessApp
{
    // =====================================================================
    //  THEME + DRAWING HELPERS  (visual only - no database logic in here)
    // =====================================================================

    public static class Theme
    {
        static string headingFont;
        static string bodyFont;

        static Theme()
        {
            // Uses the first font that is installed. For the best look install
            // "Playfair Display" and "Poppins" (free on fonts.google.com).
            headingFont = Pick(new string[] { "Playfair Display", "Cormorant Garamond", "Georgia" });
            bodyFont = Pick(new string[] { "Poppins", "Montserrat", "Segoe UI Variable Text", "Segoe UI" });
        }

        static string Pick(string[] names)
        {
            using (InstalledFontCollection fc = new InstalledFontCollection())
            {
                foreach (string n in names)
                    foreach (FontFamily f in fc.Families)
                        if (string.Equals(f.Name, n, StringComparison.OrdinalIgnoreCase))
                            return n;
            }
            return "Segoe UI";
        }

        public static Font Heading(float size)
        {
            return new Font(headingFont, size, FontStyle.Bold);
        }

        public static Font Body(float size)
        {
            return new Font(bodyFont, size, FontStyle.Regular);
        }

        public static Font BodyBold(float size)
        {
            return new Font(bodyFont, size, FontStyle.Bold);
        }

        public static Font Symbol(float size)
        {
            return new Font("Segoe UI Symbol", size, FontStyle.Bold);
        }
    }

    public static class UI
    {
        public static GraphicsPath RoundPath(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            radius = Math.Min(radius, Math.Min(r.Width, r.Height) / 2);
            if (radius < 1)
            {
                p.AddRectangle(r);
                return p;
            }
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static GraphicsPath EllipsePath(Rectangle r)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddEllipse(r);
            return p;
        }

        public static Color Lighten(Color c, float amount)
        {
            return Color.FromArgb(c.A,
                (int)(c.R + (255 - c.R) * amount),
                (int)(c.G + (255 - c.G) * amount),
                (int)(c.B + (255 - c.B) * amount));
        }

        /// <summary>Loads Images\fileName from the app folder. Returns null if the file is missing.</summary>
        public static Image LoadImage(string fileName)
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "Images", fileName);
                if (!File.Exists(path)) return null;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (Image img = Image.FromStream(fs))
                    return new Bitmap(img);
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>Vertical/diagonal gradient panel with soft glow circles (sidebar).</summary>
    public class GradientPanel : Panel
    {
        public Color Color1 = Color.FromArgb(128, 60, 182);
        public Color Color2 = Color.FromArgb(66, 28, 100);
        public float Angle = 90f;

        public GradientPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), Color1, Color2, Angle))
                g.FillRectangle(b, 0, 0, Width, Height);

            using (SolidBrush glow = new SolidBrush(Color.FromArgb(34, 255, 140, 205)))
                g.FillEllipse(glow, -90, Height - 230, 320, 320);
            using (SolidBrush glow2 = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
                g.FillEllipse(glow2, Width - 120, -80, 220, 220);

            base.OnPaint(e);
        }
    }

    /// <summary>Rounded card with optional shadow, gradient fill, accent pill and decor circles.</summary>
    public class RoundedPanel : Panel
    {
        public int Radius = 20;
        public Color FillColor = Color.White;
        public Color BorderColor = Color.FromArgb(234, 222, 248);
        public Color AccentColor = Color.Empty;
        public bool UseGradient = false;
        public Color GradientFrom = Color.White;
        public Color GradientTo = Color.White;
        public float GradientAngle = 20f;
        public bool Shadow = false;
        public bool Decor = false;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int s = Shadow ? 7 : 0;
            Rectangle rect = new Rectangle(0, 0, Width - 1 - s, Height - 1 - s);
            if (rect.Width < 12 || rect.Height < 12) { base.OnPaint(e); return; }

            if (Shadow)
            {
                for (int i = 0; i < s; i++)
                {
                    Rectangle sr = new Rectangle(1 + (i / 2), 2 + i, rect.Width, rect.Height);
                    using (GraphicsPath sp = UI.RoundPath(sr, Radius))
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(11, 110, 50, 160)))
                        g.FillPath(sb, sp);
                }
            }

            using (GraphicsPath path = UI.RoundPath(rect, Radius))
            {
                if (UseGradient)
                {
                    using (LinearGradientBrush gb = new LinearGradientBrush(rect, GradientFrom, GradientTo, GradientAngle))
                        g.FillPath(gb, path);
                }
                else
                {
                    using (SolidBrush fill = new SolidBrush(FillColor))
                        g.FillPath(fill, path);
                    using (Pen border = new Pen(BorderColor, 1.5f))
                        g.DrawPath(border, path);
                }

                if (Decor)
                {
                    Region old = g.Clip;
                    g.SetClip(path);
                    using (SolidBrush c1 = new SolidBrush(Color.FromArgb(34, 255, 255, 255)))
                        g.FillEllipse(c1, rect.Right - 150, -70, 250, 250);
                    using (SolidBrush c2 = new SolidBrush(Color.FromArgb(24, 255, 255, 255)))
                        g.FillEllipse(c2, rect.Right - 320, rect.Bottom - 70, 170, 170);
                    using (SolidBrush c3 = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
                        g.FillEllipse(c3, rect.Left - 40, rect.Bottom - 40, 110, 110);
                    g.Clip = old;
                }
            }

            if (AccentColor != Color.Empty)
            {
                Rectangle pr = new Rectangle(24, rect.Bottom - 17, 46, 5);
                using (GraphicsPath pill = UI.RoundPath(pr, 2))
                using (LinearGradientBrush pb = new LinearGradientBrush(pr, AccentColor, UI.Lighten(AccentColor, 0.45f), 0f))
                    g.FillPath(pb, pill);
            }

            base.OnPaint(e);
        }
    }

    /// <summary>Picture holder with rounded / circular crop. Shows a gradient placeholder until you add your image.</summary>
    public class ImageBox : Control
    {
        public Image Picture;
        public bool Circle = false;
        public int Radius = 14;
        public string PlaceholderText = "";
        public Color PlaceholderColor = Color.FromArgb(233, 219, 250);
        public Color PlaceholderColor2 = Color.Empty;
        public Color PlaceholderTextColor = Color.White;
        public float PlaceholderFontSize = 13f;

        public ImageBox()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width < 4 || rect.Height < 4) return;

            using (GraphicsPath path = Circle ? UI.EllipsePath(rect) : UI.RoundPath(rect, Radius))
            {
                if (Picture != null)
                {
                    GraphicsState state = g.Save();
                    g.SetClip(path);
                    float scale = Math.Max((float)Width / Picture.Width, (float)Height / Picture.Height);
                    float w = Picture.Width * scale;
                    float h = Picture.Height * scale;
                    g.DrawImage(Picture, (Width - w) / 2f, (Height - h) / 2f, w, h);
                    g.Restore(state);
                }
                else
                {
                    if (PlaceholderColor2 != Color.Empty)
                    {
                        using (LinearGradientBrush gb = new LinearGradientBrush(rect, PlaceholderColor, PlaceholderColor2, 45f))
                            g.FillPath(gb, path);
                    }
                    else
                    {
                        using (SolidBrush b = new SolidBrush(PlaceholderColor))
                            g.FillPath(b, path);
                    }

                    if (!string.IsNullOrEmpty(PlaceholderText))
                    {
                        using (Font f = Theme.Symbol(PlaceholderFontSize))
                        using (SolidBrush tb = new SolidBrush(PlaceholderTextColor))
                        using (StringFormat sf = new StringFormat())
                        {
                            sf.Alignment = StringAlignment.Center;
                            sf.LineAlignment = StringAlignment.Center;
                            g.DrawString(PlaceholderText, f, tb, new RectangleF(0, 0, Width, Height), sf);
                        }
                    }
                }
            }
        }
    }

    /// <summary>Flat rounded button with optional gradient, hover effect and icon.</summary>
    public class PillButton : Control
    {
        public Color Color1 = Color.Empty;     // Empty = no fill (only shows on hover)
        public Color Color2 = Color.Empty;
        public int Radius = 14;
        public bool LeftAlign = false;
        public Image Icon;
        bool hover = false;

        public PillButton()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.StandardClick, true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width < 4 || rect.Height < 4) return;

            using (GraphicsPath path = UI.RoundPath(rect, Radius))
            {
                if (Color1 != Color.Empty)
                {
                    Color c1 = hover ? UI.Lighten(Color1, 0.18f) : Color1;
                    Color c2 = hover ? UI.Lighten(Color2 == Color.Empty ? Color1 : Color2, 0.18f) : (Color2 == Color.Empty ? Color1 : Color2);
                    using (LinearGradientBrush b = new LinearGradientBrush(rect, c1, c2, 0f))
                        g.FillPath(b, path);
                }
                else if (hover)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
                        g.FillPath(b, path);
                }
            }

            int textLeft = LeftAlign ? 20 : 0;
            if (Icon != null)
            {
                g.DrawImage(Icon, 16, (Height - 20) / 2, 20, 20);
                textLeft = 46;
            }

            using (SolidBrush tb = new SolidBrush(ForeColor))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = LeftAlign ? StringAlignment.Near : StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(Text, Font, tb, new RectangleF(textLeft, 0, Width - textLeft - 6, Height), sf);
            }
        }
    }

    // =====================================================================
    //  MAIN FORM
    // =====================================================================

    public partial class Form1 : Form
    {
        // Same variable names as before - only the colour values changed to the purple theme
        Color brown = Color.FromArgb(74, 36, 110);      // deep plum (text / headings)
        Color cream = Color.FromArgb(250, 245, 255);    // soft lavender background
        Color sage = Color.FromArgb(168, 108, 218);     // main orchid purple
        Color muted = Color.FromArgb(132, 116, 152);    // muted lilac-grey text
        Color white = Color.White;

        // Extra theme colours
        Color pink = Color.FromArgb(240, 140, 195);
        Color lilac = Color.FromArgb(242, 232, 253);
        Color violet = Color.FromArgb(150, 132, 215);

        // Dashboard controls and data
        DataGridView ordersGrid;
        System.Collections.Generic.Dictionary<string, Label> dashboardValues =
            new System.Collections.Generic.Dictionary<string, Label>();

        double[] weeklySales = new double[7];
        string[] weekDays = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        string[] stockNames = new string[0];
        decimal[] stockLevels = new decimal[0];
        decimal[] stockReorderLevels = new decimal[0];

        RoundedPanel salesPanel;
        RoundedPanel stockPanel;
        System.Collections.Generic.List<Label> topProductNameLabels =
            new System.Collections.Generic.List<Label>();
        System.Collections.Generic.List<Label> topProductSoldLabels =
            new System.Collections.Generic.List<Label>();

        // SAMPLE (percent)

        public Form1()
        {
            InitializeComponent();

            // Build the existing custom dashboard, then load real database records.
            CreateDashboard();

            try
            {
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The dashboard opened, but its database information could not be loaded.\\n\\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ---------- small helpers ----------

        private Label MakeLabel(string text, Font font, Color color, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = font;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.AutoEllipsis = true;
            return l;
        }

        private RoundedPanel MakeCardPanel(string title, string subtitle)
        {
            RoundedPanel p = new RoundedPanel();
            p.Dock = DockStyle.Fill;
            p.Margin = new Padding(0, 0, 14, 12);
            p.BackColor = cream;
            p.FillColor = white;
            p.Radius = 22;
            p.Shadow = true;
            p.Controls.Add(MakeLabel(title, Theme.Heading(13), brown, 26, 20, 360, 30));
            p.Controls.Add(MakeLabel(subtitle, Theme.Body(8.5f), muted, 28, 52, 360, 20));
            return p;
        }

        private Panel MakeSectionHeader(string title, string subtitle)
        {
            Panel p = new Panel();
            p.BackColor = Color.Transparent;
            p.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 8, 6, 30);
                using (GraphicsPath gp = UI.RoundPath(r, 3))
                using (LinearGradientBrush b = new LinearGradientBrush(r, sage, pink, 90f))
                    e.Graphics.FillPath(b, gp);
            };
            p.Controls.Add(MakeLabel(title, Theme.Heading(16), brown, 18, 2, 500, 36));
            p.Controls.Add(MakeLabel(subtitle, Theme.Body(9), muted, 20, 38, 500, 22));
            return p;
        }

        private void ComingSoon(string name)
        {
            MessageBox.Show(name + " section will be developed next.");
        }

        // ---------- dashboard ----------

        private void CreateDashboard()
        {
            this.Text = "KNIWT | Crochet Business Management System";
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            this.MinimumSize = new Size(Math.Min(1100, wa.Width), Math.Min(700, wa.Height));
            this.Size = new Size(Math.Min(1280, wa.Width - 40), Math.Min(800, wa.Height - 40));
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = cream;
            this.Font = Theme.Body(10);
            this.DoubleBuffered = true;

            // =============== SIDEBAR ===============
            GradientPanel sidebar = new GradientPanel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 245;
            sidebar.Color1 = Color.FromArgb(132, 62, 186);
            sidebar.Color2 = Color.FromArgb(64, 26, 98);

            // --- header (logo + heading) ---
            Panel headerHost = new Panel();
            headerHost.Dock = DockStyle.Top;
            headerHost.Height = 150;
            headerHost.BackColor = Color.Transparent;

            // >>> PICTURE: LOGO  -> Images\logo.png (square, ~120x120)
            ImageBox logoPic = new ImageBox();
            logoPic.Circle = true;
            logoPic.PlaceholderText = "\u2665";
            logoPic.PlaceholderColor = pink;
            logoPic.PlaceholderColor2 = sage;
            logoPic.PlaceholderFontSize = 17f;
            logoPic.Picture = UI.LoadImage("logo.png");
            logoPic.Size = new Size(54, 54);
            logoPic.Location = new Point(22, 28);
            headerHost.Controls.Add(logoPic);

            headerHost.Controls.Add(MakeLabel("KNIWT", Theme.Heading(17), white, 84, 26, 150, 32));
            headerHost.Controls.Add(MakeLabel("CROCHET BUSINESS", Theme.BodyBold(7), Color.FromArgb(230, 205, 250), 86, 60, 150, 18));

            Label divider = new Label();
            divider.BackColor = Color.FromArgb(150, 100, 190);
            divider.Location = new Point(22, 100);
            divider.Size = new Size(200, 1);
            headerHost.Controls.Add(divider);

            headerHost.Controls.Add(MakeLabel("MAIN MENU", Theme.BodyBold(8), Color.FromArgb(215, 180, 240), 27, 118, 170, 22));

            // --- scrolling menu area (never cuts items off) ---
            Panel menuPanel = new Panel();
            menuPanel.Dock = DockStyle.Fill;
            menuPanel.BackColor = Color.Transparent;
            menuPanel.AutoScroll = true;

            string[] menuItems =
            {
                "Dashboard",
                "Customers",
                "Products",
                "Orders",
                "Inventory",
                "Payments",
                "Suppliers",
                "Expenses",
                "Reports"
            };

            int y = 4;

            foreach (string item in menuItems)
            {
                PillButton btn = new PillButton();
                btn.Text = item;
                btn.Size = new Size(210, 42);
                btn.Location = new Point(17, y);
                btn.LeftAlign = true;
                btn.Radius = 14;
                btn.Font = Theme.Body(10);
                btn.ForeColor = Color.FromArgb(242, 232, 252);

                // >>> PICTURES: MENU ICONS -> Images\menu_dashboard.png, menu_customers.png ... (white, ~40x40, optional)
                Image menuIcon = UI.LoadImage("menu_" + item.ToLower() + ".png");
                if (menuIcon != null)
                    btn.Icon = new Bitmap(menuIcon, new Size(20, 20));

                if (item == "Dashboard")
                {
                    btn.Color1 = Color.FromArgb(196, 120, 232);
                    btn.Color2 = Color.FromArgb(238, 132, 196);
                    btn.ForeColor = white;
                    btn.Font = Theme.BodyBold(10);
                }

                btn.Click += (sender, e) =>
                {
                    if (item == "Dashboard")
                    {
                        MessageBox.Show("You are already on the Dashboard.");
                    }
                    else if (item == "Customers")
                    {
                        using (CustomerManagementForm form = new CustomerManagementForm())
                        {
                            form.ShowDialog(this);
                        }
                    }
                    else if (item == "Products")
                    {
                        using (ProductManagementForm form = new ProductManagementForm())
                        {
                            form.ShowDialog(this);
                        }
                    }
                    else if (item == "Orders")
                    {
                        using (OrderManagementForm form = new OrderManagementForm())
                        {
                            form.ShowDialog(this);
                        }
                    }
                    else if (item == "Payments")
                    {
                        using (PaymentManagementForm form = new PaymentManagementForm())
                        {
                            form.ShowDialog(this);
                        }
                    }

                    else if (item == "Inventory")
                    {
                        using (InventoryManagementForm form = new InventoryManagementForm())
                        {
                            form.ShowDialog(this);
                        }
                    }
                    else if (item == "Suppliers")
                    {
                        using (SupplierManagementForm form = new SupplierManagementForm())
                        {
                            form.ShowDialog(this);
                        }
                    }
                    else if (item == "Expenses")
                    {
                        using (ExpenseManagementForm form = new ExpenseManagementForm())
                        {
                            form.ShowDialog(this);
                        }
                    }
                    else if (item == "Reports")
                    {
                        using (ReportsForm form = new ReportsForm())
                        {
                            form.ShowDialog(this);
                        }
                    }
                    else
                    {
                        MessageBox.Show(item + " section will be developed next.");
                    }

                };
                menuPanel.Controls.Add(btn);
                y += 46;
            }

            // --- tip card (hidden automatically on short windows) ---
            Panel tipHost = new Panel();
            tipHost.Dock = DockStyle.Bottom;
            tipHost.Height = 128;
            tipHost.BackColor = Color.Transparent;
            tipHost.Padding = new Padding(17, 8, 17, 12);

            RoundedPanel tip = new RoundedPanel();
            tip.Dock = DockStyle.Fill;
            tip.BackColor = Color.Transparent;
            tip.FillColor = Color.FromArgb(40, 255, 255, 255);
            tip.BorderColor = Color.FromArgb(60, 255, 255, 255);
            tip.Radius = 18;
            tip.Controls.Add(MakeLabel("\u2665  Today's Tip", Theme.BodyBold(9), Color.FromArgb(255, 205, 230), 14, 12, 170, 22));
            tip.Controls.Add(MakeLabel("Keep your yarn stock updated so no order gets delayed.", Theme.Body(8.5f), Color.FromArgb(240, 228, 252), 14, 38, 175, 62));
            tipHost.Controls.Add(tip);

            Label version = new Label();
            version.Text = "Crochet Business System\nVersion 1.0";
            version.ForeColor = Color.FromArgb(205, 180, 228);
            version.Font = Theme.Body(8);
            version.BackColor = Color.Transparent;
            version.Dock = DockStyle.Bottom;
            version.Height = 52;
            version.Padding = new Padding(25, 0, 0, 0);
            version.TextAlign = ContentAlignment.MiddleLeft;

            // add order matters for docking: fill first, header last
            sidebar.Controls.Add(menuPanel);
            sidebar.Controls.Add(tipHost);
            sidebar.Controls.Add(version);
            sidebar.Controls.Add(headerHost);

            sidebar.Resize += (s, e) => { tipHost.Visible = sidebar.Height > 780; };

            // =============== TOP BAR ===============
            Panel topbar = new Panel();
            topbar.Dock = DockStyle.Top;
            topbar.Height = 88;
            topbar.BackColor = white;
            topbar.Paint += (s, e) =>
            {
                if (topbar.Width < 2) return;
                Rectangle line = new Rectangle(0, topbar.Height - 3, topbar.Width, 3);
                using (LinearGradientBrush b = new LinearGradientBrush(line, sage, pink, 0f))
                    e.Graphics.FillRectangle(b, line);
            };

            Label topTitle = MakeLabel("Business Overview", Theme.Heading(14), brown, 30, 11, 280, 30);
            topTitle.BackColor = white;
            topbar.Controls.Add(topTitle);

            Label groupLabel = MakeLabel(
                "Habia Amjad (FA25-BCS-033)\nKhadija Kashif (FA25-BCS-117)\nHafsa Afzal (FA25-BCS-144)",
            Theme.Body(7f), muted, 31, 37, 310, 47);
            groupLabel.BackColor = white;
            topbar.Controls.Add(groupLabel);

            // search box
            RoundedPanel searchHost = new RoundedPanel();
            searchHost.Radius = 19;
            searchHost.Size = new Size(320, 40);
            searchHost.BackColor = white;
            searchHost.FillColor = lilac;
            searchHost.BorderColor = Color.FromArgb(228, 212, 246);

            TextBox search = new TextBox();
            string placeholder = "Search customers, products, orders...";
            search.BorderStyle = BorderStyle.None;
            search.BackColor = lilac;
            search.ForeColor = muted;
            search.Font = Theme.Body(9);
            search.Text = placeholder;
            search.Location = new Point(18, 11);
            search.Width = 285;
            search.GotFocus += (s, e) => { if (search.Text == placeholder) { search.Text = ""; search.ForeColor = brown; } };
            search.LostFocus += (s, e) => { if (search.Text.Trim() == "") { search.Text = placeholder; search.ForeColor = muted; } };
            searchHost.Controls.Add(search);
            topbar.Controls.Add(searchHost);

            Label admin = new Label();
            admin.Text = "ADMINISTRATOR";
            admin.Font = Theme.BodyBold(9);
            admin.ForeColor = brown;
            admin.BackColor = white;
            admin.Size = new Size(150, 22);
            admin.TextAlign = ContentAlignment.MiddleRight;
            admin.Location = new Point(850, 14);
            topbar.Controls.Add(admin);

            Label adminRole = new Label();
            adminRole.Text = "KNIWT";
            adminRole.Font = Theme.Body(8);
            adminRole.ForeColor = muted;
            adminRole.BackColor = white;
            adminRole.Size = new Size(150, 20);
            adminRole.TextAlign = ContentAlignment.MiddleRight;
            adminRole.Location = new Point(850, 36);
            topbar.Controls.Add(adminRole);

            // >>> PICTURE: ADMIN AVATAR -> Images\admin.png (square photo / avatar)
            ImageBox adminPic = new ImageBox();
            adminPic.Circle = true;
            adminPic.PlaceholderText = "\u2605";
            adminPic.PlaceholderColor = sage;
            adminPic.PlaceholderColor2 = pink;
            adminPic.Picture = UI.LoadImage("admin.png");
            adminPic.Size = new Size(46, 46);
            adminPic.BackColor = white;
            topbar.Controls.Add(adminPic);

            topbar.Resize += (s, e) =>
            {
                adminPic.Location = new Point(topbar.Width - adminPic.Width - 30, 12);
                admin.Left = adminPic.Left - admin.Width - 10;
                adminRole.Left = admin.Left;
                searchHost.Location = new Point(Math.Max(320, (topbar.Width - searchHost.Width) / 2 - 40), 17);
            };

            // =============== MAIN CONTENT ===============
            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = cream;
            content.AutoScroll = true;

            // page layout: every row has a fixed height, the page grows downward and scrolls (nothing gets cut off)
            TableLayoutPanel page = new TableLayoutPanel();
            page.Dock = DockStyle.Top;
            page.AutoSize = true;
            page.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            page.BackColor = cream;
            page.Padding = new Padding(30, 16, 30, 10);
            page.ColumnCount = 1;
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowCount = 8;
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));    // 0 header
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 176));   // 1 banner
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));   // 2 quick actions
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));    // 3 stats header
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 316));   // 4 cards
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));    // 5 insights header
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 690));   // 6 insights
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));    // 7 footer

            // ----- page header -----
            Panel pageHeader = new Panel();
            pageHeader.BackColor = Color.Transparent;
            pageHeader.Dock = DockStyle.Fill;
            pageHeader.Controls.Add(MakeLabel("Dashboard", Theme.Heading(26), brown, 0, 0, 500, 50));
            pageHeader.Controls.Add(MakeLabel("Welcome back! Here's an overview of your business.", Theme.Body(10), muted, 4, 52, 650, 24));
            page.Controls.Add(pageHeader, 0, 0);

            // ----- welcome banner -----
            string greeting = DateTime.Now.Hour < 12 ? "Good Morning" : (DateTime.Now.Hour < 18 ? "Good Afternoon" : "Good Evening");

            RoundedPanel banner = new RoundedPanel();
            banner.Dock = DockStyle.Fill;
            banner.Margin = new Padding(0, 0, 0, 14);
            banner.Radius = 26;
            banner.BackColor = cream;
            banner.UseGradient = true;
            banner.GradientFrom = Color.FromArgb(142, 74, 204);
            banner.GradientTo = Color.FromArgb(240, 136, 196);
            banner.GradientAngle = 15f;
            banner.Decor = true;
            banner.Shadow = true;

            banner.Controls.Add(MakeLabel(greeting.ToUpper() + ", ADMINISTRATOR", Theme.BodyBold(8.5f), Color.FromArgb(255, 228, 244), 32, 22, 500, 20));

            Label bannerTitle = MakeLabel("A little creativity, a lot of possibilities.", Theme.Heading(19), white, 30, 46, 600, 40);
            banner.Controls.Add(bannerTitle);

            Label bannerText = MakeLabel("Manage your customers, crochet products and orders in one place.", Theme.Body(9.5f), Color.FromArgb(252, 238, 250), 32, 92, 600, 24);
            banner.Controls.Add(bannerText);

            PillButton bannerBtn = new PillButton();
            bannerBtn.Text = "+  New Order";
            bannerBtn.Font = Theme.BodyBold(9.5f);
            bannerBtn.ForeColor = Color.FromArgb(120, 56, 170);
            bannerBtn.Color1 = white;
            bannerBtn.Color2 = Color.FromArgb(252, 236, 248);
            bannerBtn.Radius = 18;
            bannerBtn.Size = new Size(150, 38);
            bannerBtn.Location = new Point(32, 124);
            bannerBtn.Click += (s, e) => ComingSoon("New Order");
            banner.Controls.Add(bannerBtn);

            // >>> PICTURE: BANNER IMAGE -> Images\banner.png (yarn / crochet illustration, ~400x240, transparent PNG is best)
            ImageBox bannerPic = new ImageBox();
            bannerPic.Radius = 20;
            bannerPic.PlaceholderText = "\u2740";
            bannerPic.PlaceholderFontSize = 30f;
            bannerPic.PlaceholderColor = Color.FromArgb(120, 255, 255, 255);
            bannerPic.Picture = UI.LoadImage("banner.png");
            bannerPic.Size = new Size(230, 130);
            banner.Controls.Add(bannerPic);

            banner.Resize += (s, e) =>
            {
                bannerPic.Location = new Point(banner.Width - bannerPic.Width - 40, 22);
                int w = Math.Max(200, bannerPic.Left - 60);
                bannerTitle.Width = w;
                bannerText.Width = w;
            };
            page.Controls.Add(banner, 0, 1);

            // ----- quick actions -----
            Panel quickHost = new Panel();
            quickHost.Dock = DockStyle.Fill;
            quickHost.BackColor = Color.Transparent;
            quickHost.Controls.Add(MakeLabel("QUICK ACTIONS", Theme.BodyBold(8.5f), muted, 2, 6, 300, 20));

            FlowLayoutPanel quickFlow = new FlowLayoutPanel();
            quickFlow.Location = new Point(0, 32);
            quickFlow.Size = new Size(1000, 54);
            quickFlow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            quickFlow.BackColor = Color.Transparent;
            quickFlow.WrapContents = false;

            string[] qaTexts = { "+  New Customer", "+  New Product", "+  New Order", "+  Record Payment" };
            Color[] qaFrom = { Color.FromArgb(150, 80, 210), Color.FromArgb(214, 110, 190), Color.FromArgb(120, 100, 215), Color.FromArgb(180, 100, 215) };
            Color[] qaTo = { Color.FromArgb(196, 120, 232), Color.FromArgb(244, 150, 200), Color.FromArgb(170, 140, 238), Color.FromArgb(236, 136, 196) };

            for (int i = 0; i < qaTexts.Length; i++)
            {
                string label = qaTexts[i].Substring(3);
                PillButton qa = new PillButton();
                qa.Text = qaTexts[i];
                qa.Font = Theme.BodyBold(9.5f);
                qa.Color1 = qaFrom[i];
                qa.Color2 = qaTo[i];
                qa.Radius = 16;
                qa.Size = new Size(190, 46);
                qa.Margin = new Padding(0, 0, 16, 0);
                qa.Click += (s, e) =>
                {
                    if (label.Contains("New Customer"))
                    {
                        using (CustomerManagementForm form = new CustomerManagementForm())
                            form.ShowDialog(this);
                    }
                    else if (label.Contains("New Product"))
                    {
                        using (ProductManagementForm form = new ProductManagementForm())
                            form.ShowDialog(this);
                    }
                    else if (label.Contains("New Order"))
                    {
                        using (OrderManagementForm form = new OrderManagementForm())
                            form.ShowDialog(this);
                    }
                    else if (label.Contains("Record Payment"))
                    {
                        using (PaymentManagementForm form = new PaymentManagementForm())
                            form.ShowDialog(this);
                    }
                };
                quickFlow.Controls.Add(qa);
            }
            quickHost.Controls.Add(quickFlow);
            page.Controls.Add(quickHost, 0, 2);

            // ----- statistics heading -----
            Panel statsHeader = MakeSectionHeader("Business Summary", "Live records from your database");
            statsHeader.Dock = DockStyle.Fill;
            page.Controls.Add(statsHeader, 0, 3);

            // ----- statistic cards -----
            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Dock = DockStyle.Fill;
            cards.ColumnCount = 3;
            cards.RowCount = 2;
            cards.BackColor = cream;
            cards.Padding = new Padding(0);

            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            // >>> PICTURES: CARD ICONS -> Images\icon_customers.png, icon_products.png, icon_orders.png,
            //                              icon_sales.png, icon_stock.png, icon_expenses.png (square ~120x120)
            cards.Controls.Add(CreateCard("10", "Total Customers", "Registered customers", sage, "icon_customers.png"), 0, 0);
            cards.Controls.Add(CreateCard("5", "Total Products", "Crochet products", pink, "icon_products.png"), 1, 0);
            cards.Controls.Add(CreateCard("3", "Total Orders", "Customer orders", violet, "icon_orders.png"), 2, 0);
            cards.Controls.Add(CreateCard("—", "Total Sales", "Sales summary", sage, "icon_sales.png"), 0, 1);
            cards.Controls.Add(CreateCard("—", "Material Stock", "Inventory overview", pink, "icon_stock.png"), 1, 1);
            cards.Controls.Add(CreateCard("—", "Expenses", "Business expenses", violet, "icon_expenses.png"), 2, 1);
            page.Controls.Add(cards, 0, 4);

            // ----- insights heading -----
            Panel insightsHeader = MakeSectionHeader("Insights & Activity", "Orders, sales and stock from your database");
            insightsHeader.Dock = DockStyle.Fill;
            page.Controls.Add(insightsHeader, 0, 5);

            // ----- insights grid -----
            TableLayoutPanel lower = new TableLayoutPanel();
            lower.Dock = DockStyle.Fill;
            lower.BackColor = cream;
            lower.ColumnCount = 2;
            lower.RowCount = 2;
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            lower.RowStyles.Add(new RowStyle(SizeType.Absolute, 350));
            lower.RowStyles.Add(new RowStyle(SizeType.Absolute, 330));

            // --- Recent Orders ---
            RoundedPanel ordersPanel = MakeCardPanel("Recent Orders", "Latest customer orders");
            ordersPanel.Padding = new Padding(22, 86, 22, 26);

            ordersGrid = new DataGridView();
            ordersGrid.Dock = DockStyle.Fill;
            ordersGrid.BackgroundColor = white;
            ordersGrid.BorderStyle = BorderStyle.None;
            ordersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ordersGrid.GridColor = Color.FromArgb(240, 232, 250);
            ordersGrid.RowHeadersVisible = false;
            ordersGrid.AllowUserToAddRows = false;
            ordersGrid.AllowUserToResizeRows = false;
            ordersGrid.ReadOnly = true;
            ordersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersGrid.EnableHeadersVisualStyles = false;
            ordersGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ordersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ordersGrid.ColumnHeadersHeight = 38;
            ordersGrid.RowTemplate.Height = 38;
            ordersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ordersGrid.ColumnHeadersDefaultCellStyle.BackColor = lilac;
            ordersGrid.ColumnHeadersDefaultCellStyle.ForeColor = brown;
            ordersGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = lilac;
            ordersGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = brown;
            ordersGrid.ColumnHeadersDefaultCellStyle.Font = Theme.BodyBold(8.5f);
            ordersGrid.DefaultCellStyle.BackColor = white;
            ordersGrid.DefaultCellStyle.ForeColor = brown;
            ordersGrid.DefaultCellStyle.Font = Theme.Body(9);
            ordersGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 238, 254);
            ordersGrid.DefaultCellStyle.SelectionForeColor = brown;

            ordersGrid.Columns.Add("OrderID", "ORDER ID");
            ordersGrid.Columns.Add("Customer", "CUSTOMER");
            ordersGrid.Columns.Add("Product", "PRODUCT");
            ordersGrid.Columns.Add("Status", "STATUS");
            ordersGrid.Columns.Add("Amount", "AMOUNT");

            // SAMPLE ROWS - replace with your database data (e.g. ordersGrid.DataSource = ...)
            ordersGrid.Rows.Add("#1001", "Customer 1", "Crochet Bunny", "Completed", "1,200");
            ordersGrid.Rows.Add("#1002", "Customer 2", "Tote Bag", "Pending", "2,500");
            ordersGrid.Rows.Add("#1003", "Customer 3", "Baby Blanket", "Shipped", "4,800");
            ordersGrid.Rows.Add("#1004", "Customer 4", "Flower Keychain", "Pending", "600");
            ordersGrid.Rows.Add("#1005", "Customer 5", "Amigurumi Bear", "Completed", "1,800");

            Font statusFont = Theme.BodyBold(8.5f);
            ordersGrid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == 3 && e.Value != null)
                {
                    string st = e.Value.ToString();
                    Color c = st == "Completed" ? Color.FromArgb(60, 150, 110) : (st == "Pending" ? Color.FromArgb(214, 90, 160) : sage);
                    e.CellStyle.ForeColor = c;
                    e.CellStyle.SelectionForeColor = c;
                    e.CellStyle.Font = statusFont;
                }
            };
            ordersGrid.ClearSelection();
            ordersPanel.Controls.Add(ordersGrid);
            ordersPanel.Controls.SetChildIndex(ordersGrid, 0);
            lower.Controls.Add(ordersPanel, 0, 0);

            // --- Weekly Sales chart ---
            salesPanel = MakeCardPanel("Weekly Sales", "Completed sales over the last 7 days");
            salesPanel.Margin = new Padding(0, 0, 0, 12);
            salesPanel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                int left = 28, right = salesPanel.Width - 40, top = 96, bottom = salesPanel.Height - 62;
                if (right - left < 60 || bottom - top < 40) return;

                double max = 1;
                foreach (double v in weeklySales) if (v > max) max = v;

                using (Pen gridPen = new Pen(Color.FromArgb(240, 232, 250), 1))
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        int gy = top + (bottom - top) * i / 4;
                        g.DrawLine(gridPen, left, gy, right, gy);
                    }
                }

                int n = weeklySales.Length;
                float slot = (right - left) / (float)n;
                float bw = slot * 0.46f;

                using (Font f = Theme.Body(8))
                using (Font fv = Theme.BodyBold(7.5f))
                using (SolidBrush mb = new SolidBrush(muted))
                using (SolidBrush vb = new SolidBrush(brown))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    for (int i = 0; i < n; i++)
                    {
                        float h = (float)(weeklySales[i] / max) * (bottom - top);
                        if (h < 6) h = 6;
                        float x = left + slot * i + (slot - bw) / 2f;
                        Rectangle r = Rectangle.Round(new RectangleF(x, bottom - h, bw, h));

                        using (GraphicsPath p = UI.RoundPath(r, 9))
                        using (LinearGradientBrush b = new LinearGradientBrush(r, pink, sage, 90f))
                            g.FillPath(b, p);

                        g.DrawString(weeklySales[i].ToString("0"), fv, vb, new RectangleF(left + slot * i, bottom - h - 18, slot, 16), sf);
                        g.DrawString(weekDays[i], f, mb, new RectangleF(left + slot * i, bottom + 8, slot, 18), sf);
                    }
                }
            };
            lower.Controls.Add(salesPanel, 1, 0);

            // --- Stock Alerts ---
            stockPanel = MakeCardPanel("Stock Alerts", "Materials at or below their reorder level");
            stockPanel.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                int left = 28, right = stockPanel.Width - 44;
                if (right - left < 100) return;

                using (Font f = Theme.Body(9))
                using (Font fp = Theme.BodyBold(8.5f))
                using (SolidBrush tb = new SolidBrush(brown))
                using (StringFormat sr = new StringFormat())
                {
                    sr.Alignment = StringAlignment.Far;
                    for (int i = 0; i < stockNames.Length; i++)
                    {
                        int ry = 92 + i * 46;
                        bool low = stockLevels[i] <= stockReorderLevels[i];
                        g.DrawString(stockNames[i], f, tb, left, ry);
                        g.DrawString("Stock: " + stockLevels[i] + "  |  Reorder: " +
                            stockReorderLevels[i] + (low ? "  LOW" : ""),
                            fp, low ? Brushes.DeepPink : tb,
                            new RectangleF(left, ry, right - left, 20), sr);

                        Rectangle track = new Rectangle(left, ry + 24, right - left, 10);
                        using (GraphicsPath tp = UI.RoundPath(track, 5))
                        using (SolidBrush tr = new SolidBrush(Color.FromArgb(240, 232, 250)))
                            g.FillPath(tr, tp);

                        decimal denominator = Math.Max(1m, stockReorderLevels[i] * 2m);
                        int fw = Math.Max(8, (int)(track.Width *
                            Math.Min(stockLevels[i], denominator) / denominator));
                        Rectangle fill = new Rectangle(left, ry + 24, fw, 10);
                        Color c1 = low ? Color.FromArgb(236, 90, 150) : pink;
                        Color c2 = low ? Color.FromArgb(250, 150, 120) : sage;
                        using (GraphicsPath fp2 = UI.RoundPath(fill, 5))
                        using (LinearGradientBrush fb = new LinearGradientBrush(fill, c1, c2, 0f))
                            g.FillPath(fb, fp2);
                    }
                }
            };
            lower.Controls.Add(stockPanel, 0, 1);

            // --- Top Products ---
            RoundedPanel topPanel = MakeCardPanel("Top Products", "Products with the highest quantity sold");
            topPanel.Margin = new Padding(0, 0, 0, 12);

            string[] topSymbols = { "\u2665", "\u2605", "\u2726", "\u2740" };

            for (int i = 0; i < 4; i++)
            {
                int ty = 90 + i * 56;

                // >>> PICTURES: PRODUCT THUMBNAILS -> Images\product1.png ... product4.png
                ImageBox thumb = new ImageBox();
                thumb.Radius = 12;
                thumb.PlaceholderText = topSymbols[i];
                thumb.PlaceholderColor = i % 2 == 0 ? sage : pink;
                thumb.PlaceholderColor2 = i % 2 == 0 ? pink : violet;
                thumb.PlaceholderFontSize = 12f;
                thumb.Picture = UI.LoadImage("product" + (i + 1) + ".png");
                thumb.Size = new Size(44, 44);
                thumb.Location = new Point(26, ty);
                topPanel.Controls.Add(thumb);

                Label nm = MakeLabel("Loading...", Theme.BodyBold(9), brown, 82, ty + 2, 180, 22);
                Label sub = MakeLabel("Crochet product", Theme.Body(8), muted, 82, ty + 24, 180, 18);
                Label sold = MakeLabel("", Theme.BodyBold(8.5f), sage, 0, ty + 12, 90, 22);
                sold.TextAlign = ContentAlignment.MiddleRight;
                topPanel.Controls.Add(nm);
                topPanel.Controls.Add(sub);
                topPanel.Controls.Add(sold);
                topProductNameLabels.Add(nm);
                topProductSoldLabels.Add(sold);

                topPanel.Resize += (s, e) =>
                {
                    sold.Left = topPanel.Width - sold.Width - 40;
                    int w = Math.Max(90, sold.Left - nm.Left - 6);
                    nm.Width = w;
                    sub.Width = w;
                };
            }
            lower.Controls.Add(topPanel, 1, 1);

            page.Controls.Add(lower, 0, 6);

            // ----- footer -----
            Label footer = new Label();
            footer.Text = "\u2665   KNIWT | CROCHET BUSINESS MANAGEMENT SYSTEM   \u2665";
            footer.Font = Theme.Body(8);
            footer.ForeColor = muted;
            footer.BackColor = Color.Transparent;
            footer.Dock = DockStyle.Fill;
            footer.TextAlign = ContentAlignment.MiddleCenter;
            page.Controls.Add(footer, 0, 7);

            content.Controls.Add(page);

            // ADD PANELS TO FORM
            this.Controls.Add(content);
            this.Controls.Add(sidebar);
            this.Controls.Add(topbar);
        }

        // Loads dashboard totals and the latest five orders from SQL Server.
        private void LoadDashboardData()
        {
            Database db = new Database();

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                SetDashboardValue(con, "Total Customers",
                    "SELECT COUNT(*) FROM Customer");

                SetDashboardValue(con, "Total Products",
                    "SELECT COUNT(*) FROM Product");

                SetDashboardValue(con, "Total Orders",
                    "SELECT COUNT(*) FROM CustomerOrder");

                SetDashboardValue(con, "Total Sales",
                    "SELECT COALESCE(SUM(TotalAmount), 0) FROM CustomerOrder WHERE OrderStatus = 'Completed'",
                    true);

                SetDashboardValue(con, "Material Stock",
                    "SELECT COALESCE(SUM(StockQuantity), 0) FROM Material");

                SetDashboardValue(con, "Expenses",
                    "SELECT COALESCE(SUM(Amount), 0) FROM Expense",
                    true);

                LoadRecentOrders(con);
                LoadWeeklySales(con);
                LoadStockAlerts(con);
                LoadTopProducts(con);
            }
        }


        // Loads completed sales for the last seven days.
        private void LoadWeeklySales(SqlConnection con)
        {
            DateTime startDate = DateTime.Today.AddDays(-6);
            DateTime endDate = DateTime.Today.AddDays(1);

            for (int i = 0; i < 7; i++)
            {
                weeklySales[i] = 0;
                weekDays[i] = startDate.AddDays(i).ToString("ddd");
            }

            string query = @"
                SELECT CAST(OrderDate AS DATE) AS SaleDate,
                       COALESCE(SUM(TotalAmount), 0) AS DailySales
                FROM CustomerOrder
                WHERE OrderStatus = 'Completed'
                  AND OrderDate >= @StartDate
                  AND OrderDate < @EndDate
                GROUP BY CAST(OrderDate AS DATE);";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime saleDate = Convert.ToDateTime(reader["SaleDate"]);
                        int index = (saleDate.Date - startDate.Date).Days;
                        if (index >= 0 && index < 7)
                            weeklySales[index] = Convert.ToDouble(reader["DailySales"]);
                    }
                }
            }

            if (salesPanel != null)
                salesPanel.Invalidate();
        }

        // Loads materials that have reached or fallen below their reorder level.
        private void LoadStockAlerts(SqlConnection con)
        {
            System.Collections.Generic.List<string> names =
    new System.Collections.Generic.List<string>();

            System.Collections.Generic.List<decimal> quantities =
                new System.Collections.Generic.List<decimal>();

            System.Collections.Generic.List<decimal> reorder =
                new System.Collections.Generic.List<decimal>();

            string query = @"
                SELECT TOP 5 MaterialName, StockQuantity, ReorderLevel
                FROM Material
                WHERE StockQuantity <= ReorderLevel
                ORDER BY StockQuantity ASC;";

            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    names.Add(reader["MaterialName"].ToString());
                    quantities.Add(Convert.ToDecimal(reader["StockQuantity"]));
                    reorder.Add(Convert.ToDecimal(reader["ReorderLevel"]));
                }
            }

            stockNames = names.ToArray();
            stockLevels = quantities.ToArray();
            stockReorderLevels = reorder.ToArray();

            if (stockPanel != null)
                stockPanel.Invalidate();
        }

        // Loads the four products with the highest total quantity sold.
        private void LoadTopProducts(SqlConnection con)
        {
            string query = @"
                SELECT TOP 4 p.ProductName,
                       SUM(od.Quantity) AS QuantitySold
                FROM OrderDetail od
                INNER JOIN Product p ON od.ProductID = p.ProductID
                INNER JOIN CustomerOrder co ON od.OrderID = co.OrderID
                WHERE co.OrderStatus <> 'Cancelled'
                GROUP BY p.ProductID, p.ProductName
                ORDER BY SUM(od.Quantity) DESC, p.ProductName;";

            int index = 0;

            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read() && index < topProductNameLabels.Count)
                {
                    topProductNameLabels[index].Text = reader["ProductName"].ToString();
                    topProductSoldLabels[index].Text =
                        Convert.ToInt32(reader["QuantitySold"]).ToString() + " sold";
                    index++;
                }
            }

            while (index < topProductNameLabels.Count)
            {
                topProductNameLabels[index].Text = "No sales recorded";
                topProductSoldLabels[index].Text = "";
                index++;
            }
        }

        private void SetDashboardValue(SqlConnection con, string title, string query, bool currency = false)
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();
                decimal number = (result == null || result == DBNull.Value)
                    ? 0
                    : Convert.ToDecimal(result);

                if (dashboardValues.ContainsKey(title))
                {
                    dashboardValues[title].Text = currency
                        ? "Rs. " + number.ToString("N0")
                        : number.ToString("N0");
                }
            }
        }

        private void LoadRecentOrders(SqlConnection con)
        {
            if (ordersGrid == null) return;

            ordersGrid.Rows.Clear();

            string query = @"
                SELECT TOP 5
                    co.OrderID,
                    c.CustomerName,
                    COALESCE(MAX(p.ProductName), 'Multiple / no items') AS ProductName,
                    co.OrderStatus,
                    co.TotalAmount
                FROM CustomerOrder co
                INNER JOIN Customer c ON co.CustomerID = c.CustomerID
                LEFT JOIN OrderDetail od ON co.OrderID = od.OrderID
                LEFT JOIN Product p ON od.ProductID = p.ProductID
                GROUP BY co.OrderID, c.CustomerName, co.OrderDate, co.OrderStatus, co.TotalAmount
                ORDER BY co.OrderDate DESC, co.OrderID DESC;";

            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    ordersGrid.Rows.Add(
                        "#" + reader["OrderID"].ToString(),
                        reader["CustomerName"].ToString(),
                        reader["ProductName"].ToString(),
                        reader["OrderStatus"].ToString(),
                        Convert.ToDecimal(reader["TotalAmount"]).ToString("N0"));
                }
            }
        }

        private Panel CreateCard(string value, string title, string description, Color accent, string iconFile = null)
        {
            RoundedPanel card = new RoundedPanel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 14, 12);
            card.BackColor = cream;
            card.FillColor = white;
            card.Radius = 22;
            card.Shadow = true;
            card.AccentColor = accent;

            Label number = MakeLabel(value, Theme.Heading(26), brown, 24, 14, 170, 50);
            dashboardValues[title] = number;
            card.Controls.Add(number);

            Label cardTitle = MakeLabel(title, Theme.BodyBold(11), brown, 25, 70, 220, 26);
            card.Controls.Add(cardTitle);

            Label desc = MakeLabel(description, Theme.Body(8.5f), muted, 26, 98, 220, 20);
            card.Controls.Add(desc);

            // icon (top right of the card) - shows a gradient circle until you add your picture
            ImageBox icon = new ImageBox();
            icon.Circle = true;
            icon.PlaceholderText = "\u2665";
            icon.PlaceholderColor = accent;
            icon.PlaceholderColor2 = UI.Lighten(accent, 0.45f);
            if (!string.IsNullOrEmpty(iconFile))
                icon.Picture = UI.LoadImage(iconFile);
            icon.Size = new Size(56, 56);
            icon.Location = new Point(150, 18);
            card.Controls.Add(icon);

            Label link = MakeLabel("View details  \u203A", Theme.BodyBold(8), accent, 0, 0, 110, 20);
            link.TextAlign = ContentAlignment.MiddleRight;
            link.Cursor = Cursors.Hand;
            link.Click += (s, e) => ComingSoon(title);
            card.Controls.Add(link);

            card.Resize += (s, e) =>
            {
                icon.Left = card.Width - icon.Width - 26;
                link.Location = new Point(card.Width - link.Width - 26, card.Height - 42);
                int w = Math.Max(100, icon.Left - 30);
                number.Width = w;
            };

            return card;
        }
    }
}