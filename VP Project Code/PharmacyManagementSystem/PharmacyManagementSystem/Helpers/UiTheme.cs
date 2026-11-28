using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PharmacyManagementSystem.Helpers
{
    public enum ButtonVariant
    {
        PrimaryGold,
        SecondaryDark,
        Success,
        Info,
        Warning,
        Danger,
        NavIdle,
        NavActive
    }

    public static class UiTheme
    {
        // Obsidian & Gold Palette
        public static readonly Color BgCanvas = Color.FromArgb(13, 14, 18);          // #0D0E12
        public static readonly Color BgSidebar = Color.FromArgb(17, 19, 24);         // #111318
        public static readonly Color BgTopBar = Color.FromArgb(17, 19, 24);          // #111318
        public static readonly Color BgCard = Color.FromArgb(22, 24, 30);            // #16181E
        public static readonly Color BgCardElevated = Color.FromArgb(30, 34, 43);    // #1E222B
        public static readonly Color BgInput = Color.FromArgb(18, 20, 26);           // #12141A

        public static readonly Color BorderSubtle = Color.FromArgb(39, 43, 53);      // #272B35
        public static readonly Color BorderGold = Color.FromArgb(170, 245, 197, 24);

        public static readonly Color AccentGold = Color.FromArgb(245, 197, 24);      // #F5C518
        public static readonly Color AccentGoldHover = Color.FromArgb(250, 212, 60); // #FAD43C
        public static readonly Color AccentGoldDeep = Color.FromArgb(217, 155, 6);   // #D99B06
        public static readonly Color AccentGoldMuted = Color.FromArgb(212, 167, 28); // #D4A71C

        public static readonly Color TextPrimary = Color.FromArgb(243, 244, 246);    // #F3F4F6
        public static readonly Color TextSecondary = Color.FromArgb(156, 163, 175);  // #9CA3AF
        public static readonly Color TextOnGold = Color.FromArgb(17, 18, 22);        // #111216

        // Semantic Accents
        public static readonly Color AccentGreen = Color.FromArgb(22, 163, 74);      // #16A34A
        public static readonly Color AccentGreenBright = Color.FromArgb(74, 222, 128);
        public static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);       // #2563EB
        public static readonly Color AccentSky = Color.FromArgb(56, 189, 248);       // #38BDF8
        public static readonly Color AccentAmber = Color.FromArgb(245, 158, 11);     // #F59E0B
        public static readonly Color AccentRed = Color.FromArgb(200, 38, 48);        // #C82630
        public static readonly Color AccentRedBright = Color.FromArgb(248, 113, 113);

        // Legacy color aliases kept for compatibility
        public static readonly Color PrimaryTeal = AccentGold;
        public static readonly Color DarkSidebar = BgSidebar;
        public static readonly Color SidebarHover = BgCardElevated;
        public static readonly Color PageBackground = BgCanvas;

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static void ConfigureHighQualityGraphics(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static void ApplyFormChrome(Form form)
        {
            if (form == null) return;
            form.BackColor = BgCanvas;
            form.ForeColor = TextPrimary;
            EnableDoubleBuffering(form);

            EventHandler applyDwm = (s, e) =>
            {
                try
                {
                    if (!form.IsHandleCreated) return;
                    int darkMode = 1;
                    DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));
                    DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref darkMode, sizeof(int));

                    int cornerPref = DWMWCP_ROUND;
                    DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref cornerPref, sizeof(int));
                }
                catch
                {
                    // Ignore on Windows versions without DWM attributes
                }
            };

            if (form.IsHandleCreated)
            {
                applyDwm(form, EventArgs.Empty);
            }
            else
            {
                form.HandleCreated += applyDwm;
            }
        }

        public static void EnableDoubleBuffering(Control control)
        {
            if (control == null) return;
            try
            {
                typeof(Control).InvokeMember(
                    "DoubleBuffered",
                    BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                    null,
                    control,
                    new object[] { true });
            }
            catch
            {
                // Ignore if reflection is restricted
            }
        }

        public static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(new Rectangle(0, 0, 1, 1));
                return path;
            }

            int maxRadius = Math.Min(bounds.Width, bounds.Height) / 2;
            int r = Math.Max(1, Math.Min(radius, maxRadius));
            int d = r * 2;

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static GraphicsPath CreateRoundedRectPathF(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(new RectangleF(0, 0, 1, 1));
                return path;
            }

            float maxRadius = Math.Min(bounds.Width, bounds.Height) / 2f;
            float r = Math.Max(1f, Math.Min(radius, maxRadius));
            float d = r * 2f;

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void ApplyRoundedRegion(Control control, int radius, int topInset = 0, int bottomInset = 0, int rightInset = 0)
        {
            if (control == null || control.Width <= 4 || control.Height <= 4) return;

            int w = Math.Max(4, control.Width - rightInset);
            int h = Math.Max(4, control.Height - topInset - bottomInset);
            Rectangle rect = new Rectangle(0, topInset, w, h);
            using (GraphicsPath path = CreateRoundedRectPath(rect, radius))
            {
                Region oldRegion = control.Region;
                control.Region = new Region(path);
                if (oldRegion != null) oldRegion.Dispose();
            }
        }

        /// <summary>
        /// Renders a crisp, HD vector Rx+ squircle logo emblem directly on a Panel or Label.
        /// </summary>
        public static void StyleRxLogoControl(Control logoControl, int cornerRadius = 16)
        {
            if (logoControl == null) return;
            logoControl.Text = string.Empty;
            logoControl.BackColor = Color.Transparent;
            EnableDoubleBuffering(logoControl);

            logoControl.Paint += (s, e) =>
            {
                ConfigureHighQualityGraphics(e.Graphics);
                Color parentBg = logoControl.Parent != null ? logoControl.Parent.BackColor : BgSidebar;
                e.Graphics.Clear(parentBg);

                float pad = 1.5f;
                RectangleF badgeRect = new RectangleF(pad, pad, logoControl.Width - (pad * 2f) - 1f, logoControl.Height - (pad * 2f) - 1f);
                if (badgeRect.Width <= 8 || badgeRect.Height <= 8) return;

                using (GraphicsPath badgePath = CreateRoundedRectPathF(badgeRect, cornerRadius))
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    badgeRect,
                    Color.FromArgb(253, 224, 71),
                    AccentGoldDeep,
                    LinearGradientMode.ForwardDiagonal))
                using (Pen rimPen = new Pen(Color.FromArgb(180, 254, 240, 138), 1.25f))
                {
                    e.Graphics.FillPath(grad, badgePath);
                    e.Graphics.DrawPath(rimPen, badgePath);

                    // Subtle inner top highlight for depth
                    RectangleF innerRect = new RectangleF(badgeRect.X + 1.5f, badgeRect.Y + 1.5f, badgeRect.Width - 3f, badgeRect.Height - 3f);
                    using (GraphicsPath innerPath = CreateRoundedRectPathF(innerRect, Math.Max(2f, cornerRadius - 1.5f)))
                    using (Pen innerPen = new Pen(Color.FromArgb(60, 255, 255, 255), 1f))
                    {
                        e.Graphics.DrawPath(innerPen, innerPath);
                    }
                }

                float w = badgeRect.Width;
                float h = badgeRect.Height;
                float ox = badgeRect.X;
                float oy = badgeRect.Y;

                // Draw bold vector "Rx" monogram + crisp medical "+" cross
                float rxSize = Math.Max(10f, h * 0.38f);
                using (Font rxFont = new Font("Segoe UI", rxSize, FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush inkBrush = new SolidBrush(TextOnGold))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
                {
                    RectangleF rxArea = new RectangleF(ox + w * 0.14f, oy + h * 0.04f, w * 0.62f, h * 0.92f);
                    e.Graphics.DrawString("Rx", rxFont, inkBrush, rxArea, sf);
                }

                // Crisp geometric medical cross (+) at top-right of monogram
                float crossSize = Math.Max(6f, w * 0.22f);
                float arm = Math.Max(2f, crossSize * 0.34f);
                float cx = ox + w * 0.74f;
                float cy = oy + h * 0.34f;
                using (SolidBrush crossBrush = new SolidBrush(TextOnGold))
                {
                    e.Graphics.FillRectangle(crossBrush, cx - (arm / 2f), cy - (crossSize / 2f), arm, crossSize);
                    e.Graphics.FillRectangle(crossBrush, cx - (crossSize / 2f), cy - (arm / 2f), crossSize, arm);
                }
            };
        }

        public static void StyleCardPanel(Panel panel, int radius = 12, Color? leftAccentColor = null, Color? fillColor = null, Color? borderColor = null)
        {
            if (panel == null) return;
            Color bg = fillColor ?? BgCard;
            Color border = borderColor ?? BorderSubtle;

            panel.BackColor = bg;
            panel.BorderStyle = BorderStyle.None;
            EnableDoubleBuffering(panel);

            int topInset = panel.Dock == DockStyle.Bottom ? 6 : 0;
            int bottomInset = panel.Dock == DockStyle.Top ? 6 : 0;

            panel.SizeChanged += (s, e) => panel.Invalidate();

            panel.Paint += (s, e) =>
            {
                ConfigureHighQualityGraphics(e.Graphics);
                Color parentBg = panel.Parent != null ? panel.Parent.BackColor : BgCanvas;
                e.Graphics.Clear(parentBg);

                RectangleF rect = new RectangleF(0.5f, topInset + 0.5f, panel.Width - 2f, Math.Max(4f, panel.Height - topInset - bottomInset - 2f));
                if (rect.Width <= 2 || rect.Height <= 2) return;

                using (GraphicsPath path = CreateRoundedRectPathF(rect, radius))
                using (SolidBrush bgBrush = new SolidBrush(bg))
                using (Pen borderPen = new Pen(border, 1f))
                {
                    e.Graphics.FillPath(bgBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }

                DrawInputFocusBorders(panel, e.Graphics);
            };

            AttachInputFocusRepaint(panel);
        }

        public static void StyleRoundedBadge(Label label, int radius = 10, Color? fillColor = null, Color? textColor = null)
        {
            if (label == null) return;
            Color bg = fillColor ?? AccentGold;
            Color fg = textColor ?? TextOnGold;

            label.BackColor = bg;
            label.ForeColor = fg;
            label.BorderStyle = BorderStyle.None;
            EnableDoubleBuffering(label);

            ApplyRoundedRegion(label, radius);
            label.SizeChanged += (s, e) => ApplyRoundedRegion(label, radius);
        }

        public static void StyleGroupBox(GroupBox grp, int radius = 12, Color? leftAccentColor = null)
        {
            if (grp == null) return;
            grp.BackColor = BgCard;
            grp.ForeColor = TextPrimary;
            EnableDoubleBuffering(grp);

            grp.Paint += (s, e) =>
            {
                ConfigureHighQualityGraphics(e.Graphics);
                Color parentBg = grp.Parent != null ? grp.Parent.BackColor : BgCanvas;
                e.Graphics.Clear(parentBg);

                float rightMargin = grp.Dock == DockStyle.Left ? 8f : 2f;
                float bottomMargin = grp.Dock == DockStyle.Top ? 14f : 10.5f;
                RectangleF boxRect = new RectangleF(0.5f, 9f, grp.Width - rightMargin, grp.Height - bottomMargin);
                if (boxRect.Width <= 4 || boxRect.Height <= 4) return;

                using (GraphicsPath path = CreateRoundedRectPathF(boxRect, radius))
                using (SolidBrush cardBrush = new SolidBrush(BgCard))
                using (Pen borderPen = new Pen(BorderSubtle, 1f))
                {
                    e.Graphics.FillPath(cardBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }

                if (!string.IsNullOrWhiteSpace(grp.Text))
                {
                    SizeF textSize = e.Graphics.MeasureString(grp.Text, grp.Font);
                    using (SolidBrush gapBrush = new SolidBrush(BgCard))
                    using (SolidBrush textBrush = new SolidBrush(TextPrimary))
                    {
                        e.Graphics.FillRectangle(gapBrush, 14f, 1f, textSize.Width + 6f, textSize.Height);
                        e.Graphics.DrawString(grp.Text, grp.Font, textBrush, 16f, 0f);
                    }
                }

                DrawInputFocusBorders(grp, e.Graphics);
            };

            AttachInputFocusRepaint(grp);
        }

        private static void AttachInputFocusRepaint(Control container)
        {
            foreach (Control child in container.Controls)
            {
                if (child is TextBox || child is ComboBox || child is NumericUpDown || child is DateTimePicker)
                {
                    child.Enter += (s, e) => container.Invalidate();
                    child.Leave += (s, e) => container.Invalidate();
                }
            }
        }

        private static void DrawInputFocusBorders(Control container, Graphics g)
        {
            foreach (Control child in container.Controls)
            {
                if (!child.Visible) continue;
                if (child is TextBox || child is ComboBox || child is NumericUpDown || child is DateTimePicker)
                {
                    Rectangle r = child.Bounds;
                    RectangleF frame = new RectangleF(r.X - 1.5f, r.Y - 1.5f, r.Width + 2f, r.Height + 2f);
                    Color ringColor = child.Focused ? AccentGold : BorderSubtle;
                    float width = child.Focused ? 1.4f : 1f;

                    using (GraphicsPath path = CreateRoundedRectPathF(frame, 6f))
                    using (Pen pen = new Pen(ringColor, width))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        public static void StyleButton(Button btn, ButtonVariant variant, int radius = 10)
        {
            if (btn == null) return;
            btn.Tag = variant;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.UseMnemonic = false;
            btn.Cursor = Cursors.Hand;
            EnableDoubleBuffering(btn);

            ApplyButtonPalette(btn, variant, false);

            if (btn.AccessibleRole != AccessibleRole.PushButton)
            {
                btn.AccessibleRole = AccessibleRole.PushButton;
                btn.SizeChanged += (s, e) => btn.Invalidate();
                btn.MouseEnter += (s, e) =>
                {
                    ButtonVariant current = btn.Tag is ButtonVariant v ? v : variant;
                    ApplyButtonPalette(btn, current, true);
                    btn.Invalidate();
                };
                btn.MouseLeave += (s, e) =>
                {
                    ButtonVariant current = btn.Tag is ButtonVariant v ? v : variant;
                    ApplyButtonPalette(btn, current, false);
                    btn.Invalidate();
                };
                btn.Paint += (s, e) =>
                {
                    ButtonVariant current = btn.Tag is ButtonVariant v ? v : variant;
                    bool nav = current == ButtonVariant.NavIdle || current == ButtonVariant.NavActive;
                    int inset = nav ? 3 : 0;
                    Color parentBg = btn.Parent != null ? btn.Parent.BackColor : BgCanvas;

                    ConfigureHighQualityGraphics(e.Graphics);
                    e.Graphics.Clear(parentBg);

                    RectangleF pillRect = new RectangleF(0.5f, inset + 0.5f, btn.Width - 2f, Math.Max(4f, btn.Height - (inset * 2) - 2f));
                    if (pillRect.Width <= 2 || pillRect.Height <= 2) return;

                    using (GraphicsPath path = CreateRoundedRectPathF(pillRect, radius))
                    using (SolidBrush fill = new SolidBrush(btn.BackColor))
                    {
                        e.Graphics.FillPath(fill, path);

                        if (current == ButtonVariant.SecondaryDark)
                        {
                            using (Pen pen = new Pen(BorderSubtle, 1f))
                            {
                                e.Graphics.DrawPath(pen, path);
                            }
                        }
                    }

                    Rectangle textRect = new Rectangle(
                        btn.Padding.Left + 4,
                        inset,
                        Math.Max(10, btn.Width - btn.Padding.Left - btn.Padding.Right - 8),
                        Math.Max(10, btn.Height - (inset * 2)));

                    TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
                    if (btn.TextAlign == ContentAlignment.MiddleLeft || btn.TextAlign == ContentAlignment.TopLeft || btn.TextAlign == ContentAlignment.BottomLeft)
                        flags |= TextFormatFlags.Left;
                    else if (btn.TextAlign == ContentAlignment.MiddleRight)
                        flags |= TextFormatFlags.Right;
                    else
                        flags |= TextFormatFlags.HorizontalCenter;

                    TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, textRect, btn.ForeColor, flags);
                };
            }
        }

        public static void SetNavButtonActive(Button btn, bool active)
        {
            if (btn == null) return;
            ButtonVariant variant = active ? ButtonVariant.NavActive : ButtonVariant.NavIdle;
            btn.Tag = variant;
            btn.Font = new Font("Segoe UI", 9.75F, active ? FontStyle.Bold : FontStyle.Regular);
            ApplyButtonPalette(btn, variant, false);
            btn.Invalidate();
        }

        private static void ApplyButtonPalette(Button btn, ButtonVariant variant, bool hovered)
        {
            switch (variant)
            {
                case ButtonVariant.PrimaryGold:
                    btn.BackColor = hovered ? AccentGoldHover : AccentGold;
                    btn.ForeColor = TextOnGold;
                    break;
                case ButtonVariant.SecondaryDark:
                    btn.BackColor = hovered ? Color.FromArgb(40, 45, 57) : BgCardElevated;
                    btn.ForeColor = TextPrimary;
                    break;
                case ButtonVariant.Success:
                    btn.BackColor = hovered ? Color.FromArgb(34, 197, 94) : AccentGreen;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonVariant.Info:
                    btn.BackColor = hovered ? Color.FromArgb(59, 130, 246) : AccentBlue;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonVariant.Warning:
                    btn.BackColor = hovered ? Color.FromArgb(245, 158, 11) : AccentAmber;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonVariant.Danger:
                    btn.BackColor = hovered ? Color.FromArgb(220, 48, 58) : AccentRed;
                    btn.ForeColor = Color.White;
                    break;
                case ButtonVariant.NavIdle:
                    btn.BackColor = hovered ? BgCardElevated : BgSidebar;
                    btn.ForeColor = hovered ? TextPrimary : Color.FromArgb(209, 213, 219);
                    break;
                case ButtonVariant.NavActive:
                    btn.BackColor = hovered ? AccentGoldHover : AccentGold;
                    btn.ForeColor = TextOnGold;
                    break;
            }
        }

        public static void StyleTabControl(TabControl tab)
        {
            if (tab == null) return;
            tab.BackColor = BgCanvas;
            tab.Padding = new Point(16, 6);
            tab.SizeMode = TabSizeMode.Normal;

            try
            {
                MethodInfo setStyle = typeof(Control).GetMethod("SetStyle", BindingFlags.Instance | BindingFlags.NonPublic);
                if (setStyle != null)
                {
                    setStyle.Invoke(tab, new object[]
                    {
                        ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw,
                        true
                    });
                }
            }
            catch
            {
                // Fallback if reflection is restricted
            }

            foreach (TabPage page in tab.TabPages)
            {
                page.BackColor = BgCanvas;
                page.ForeColor = TextPrimary;
            }

            tab.Paint += (s, e) =>
            {
                ConfigureHighQualityGraphics(e.Graphics);
                e.Graphics.Clear(BgCanvas);

                int headerBottom = tab.TabPages.Count > 0 ? tab.GetTabRect(0).Bottom : 28;
                using (Pen linePen = new Pen(BorderSubtle, 1f))
                {
                    e.Graphics.DrawLine(linePen, 0, headerBottom, tab.Width, headerBottom);
                }

                RectangleF pageBorder = new RectangleF(1f, headerBottom + 1f, Math.Max(4f, tab.Width - 3f), Math.Max(4f, tab.Height - headerBottom - 3f));
                using (GraphicsPath borderPath = CreateRoundedRectPathF(pageBorder, 10f))
                using (Pen borderPen = new Pen(BorderSubtle, 1f))
                {
                    e.Graphics.DrawPath(borderPen, borderPath);
                }

                for (int i = 0; i < tab.TabPages.Count; i++)
                {
                    Rectangle r = tab.GetTabRect(i);
                    Rectangle pill = new Rectangle(r.X + 2, r.Y + 2, Math.Max(10, r.Width - 4), Math.Max(10, r.Height - 4));
                    bool selected = (i == tab.SelectedIndex);

                    using (GraphicsPath pillPath = CreateRoundedRectPath(pill, 8))
                    using (SolidBrush fill = new SolidBrush(selected ? AccentGold : BgCard))
                    using (Pen pen = new Pen(selected ? AccentGold : BorderSubtle, 1f))
                    {
                        e.Graphics.FillPath(fill, pillPath);
                        e.Graphics.DrawPath(pen, pillPath);
                    }

                    TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                    Font font = selected ? new Font(tab.Font, FontStyle.Bold) : tab.Font;
                    Color textColor = selected ? TextOnGold : TextSecondary;
                    TextRenderer.DrawText(e.Graphics, tab.TabPages[i].Text, font, pill, textColor, flags);
                    if (selected) font.Dispose();
                }
            };
        }

        public static void StyleInputsInContainer(Control root)
        {
            if (root == null) return;
            foreach (Control ctrl in root.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    tb.BackColor = BgInput;
                    tb.ForeColor = TextPrimary;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cb)
                {
                    cb.BackColor = BgInput;
                    cb.ForeColor = TextPrimary;
                    cb.FlatStyle = FlatStyle.Flat;
                    if (cb.DropDownStyle == ComboBoxStyle.DropDownList && cb.DrawMode == DrawMode.Normal)
                    {
                        cb.DrawMode = DrawMode.OwnerDrawFixed;
                        cb.ItemHeight = 20;
                        cb.DrawItem += (s, e) =>
                        {
                            if (e.Index < 0) return;
                            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                            Color itemBg = selected ? Color.FromArgb(66, 55, 18) : BgInput;
                            Color itemFg = selected ? AccentGold : TextPrimary;
                            using (SolidBrush bgBrush = new SolidBrush(itemBg))
                            {
                                e.Graphics.FillRectangle(bgBrush, e.Bounds);
                            }
                            string text = cb.GetItemText(cb.Items[e.Index]);
                            TextRenderer.DrawText(e.Graphics, text, cb.Font, e.Bounds, itemFg,
                                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                        };
                    }
                }
                else if (ctrl is NumericUpDown nud)
                {
                    nud.BackColor = BgInput;
                    nud.ForeColor = TextPrimary;
                    nud.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = BgCard;
                    dtp.CalendarForeColor = TextPrimary;
                    dtp.CalendarTitleBackColor = BgCardElevated;
                    dtp.CalendarTitleForeColor = AccentGold;
                }
                else if (ctrl is CheckBox chk)
                {
                    chk.ForeColor = TextSecondary;
                    chk.BackColor = Color.Transparent;
                }
                else if (ctrl is Label lbl)
                {
                    lbl.UseMnemonic = false;
                    if (lbl.ForeColor == SystemColors.ControlText ||
                        (lbl.ForeColor.R < 90 && lbl.ForeColor.G < 90 && lbl.ForeColor.B < 95 && lbl.BackColor != AccentGold))
                    {
                        lbl.ForeColor = TextPrimary;
                    }
                    else if (lbl.ForeColor == Color.DimGray || lbl.ForeColor == Color.Gray)
                    {
                        lbl.ForeColor = TextSecondary;
                    }
                }

                if (ctrl.HasChildren && !(ctrl is DataGridView))
                {
                    StyleInputsInContainer(ctrl);
                }
            }
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            if (grid == null) return;

            EnableDoubleBuffering(grid);
            grid.BackgroundColor = BgCard;
            grid.GridColor = Color.FromArgb(35, 39, 50);
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = BgCardElevated;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = AccentGold;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = BgCardElevated;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = AccentGold;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.ColumnHeadersHeight = 38;

            grid.DefaultCellStyle.BackColor = BgCard;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 55, 18);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(254, 240, 138);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(19, 21, 27);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(66, 55, 18);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(254, 240, 138);

            grid.RowTemplate.Height = 31;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ApplyRoundedRegion(grid, 10);
            grid.SizeChanged += (s, e) => ApplyRoundedRegion(grid, 10);
        }
    }
}
