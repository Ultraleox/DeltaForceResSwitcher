using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DeltaForceResSwitcher
{
    public class ResolutionConfig
    {
        public uint Width { get; set; }
        public uint Height { get; set; }
        public uint RefreshRate { get; set; }
    }

    public class AppConfig
    {
        public bool Configured { get; set; }
        public bool DarkTheme { get; set; }
        public List<string> ProcessNames { get; set; }
        public ResolutionConfig GameResolution { get; set; }
        public ResolutionConfig DesktopResolution { get; set; }
        public int PollIntervalMs { get; set; }
        public double ExitConfirmSeconds { get; set; }
        public bool ShowNotifications { get; set; }
    }

    public class NvModesBackupEntry
    {
        public string SubKeyPath { get; set; }
        public string DriverDesc { get; set; }
        public string[] OriginalModes { get; set; }
    }

    public class ResolutionOption
    {
        public uint Width { get; set; }
        public uint Height { get; set; }
        public List<uint> RefreshRates { get; set; }
        public string Label { get; set; }

        public override string ToString() { return Label; }
    }

    public class PrismTheme
    {
        public bool IsDark;
        public Color WindowBg;
        public Color WindowBorder;
        public Color HeaderDivider;
        public Color CardBg;
        public Color CardBorder;
        public Color CardBorderHover;
        public Color TextPrimary;
        public Color TextSecondary;
        public Color TextMuted;
        public Color InputBg;
        public Color InputHoverBg;
        public Color InputBorder;
        public Color AccentBlue;
        public Color AccentViolet;
        public Color AccentHoverBlue;
        public Color AccentHoverViolet;
        public Color AccentText;
        public Color EmeraldBg;
        public Color EmeraldHoverBg;
        public Color EmeraldBorder;
        public Color EmeraldText;
        public Color ChipBg;
        public Color ChipHoverBg;
        public Color ChipBorder;
        public Color SecondaryBg;
        public Color SecondaryHover;
        public Color SecondaryPress;
        public Color SecondaryBorder;
        public Color SecondaryText;
        public Color ToggleOff;
        public Color ToggleKnob;
        public Color DropdownSelectBg;
        public Color ToastBg;
        public Color ToastText;

        public static PrismTheme Dark()
        {
            return new PrismTheme
            {
                IsDark = true,
                WindowBg = Color.FromArgb(19, 22, 31),
                WindowBorder = Color.FromArgb(46, 53, 70),
                HeaderDivider = Color.FromArgb(35, 41, 56),
                CardBg = Color.FromArgb(26, 30, 42),
                CardBorder = Color.FromArgb(44, 51, 68),
                CardBorderHover = Color.FromArgb(72, 92, 134),
                TextPrimary = Color.FromArgb(242, 245, 252),
                TextSecondary = Color.FromArgb(156, 166, 188),
                TextMuted = Color.FromArgb(112, 122, 144),
                InputBg = Color.FromArgb(32, 37, 51),
                InputHoverBg = Color.FromArgb(39, 45, 62),
                InputBorder = Color.FromArgb(56, 65, 86),
                AccentBlue = Color.FromArgb(88, 124, 255),
                AccentViolet = Color.FromArgb(124, 92, 255),
                AccentHoverBlue = Color.FromArgb(106, 140, 255),
                AccentHoverViolet = Color.FromArgb(142, 112, 255),
                AccentText = Color.White,
                EmeraldBg = Color.FromArgb(22, 49, 45),
                EmeraldHoverBg = Color.FromArgb(28, 63, 57),
                EmeraldBorder = Color.FromArgb(44, 108, 92),
                EmeraldText = Color.FromArgb(92, 224, 178),
                ChipBg = Color.FromArgb(29, 34, 47),
                ChipHoverBg = Color.FromArgb(38, 44, 62),
                ChipBorder = Color.FromArgb(54, 62, 84),
                SecondaryBg = Color.FromArgb(33, 38, 52),
                SecondaryHover = Color.FromArgb(43, 49, 66),
                SecondaryPress = Color.FromArgb(52, 59, 79),
                SecondaryBorder = Color.FromArgb(56, 64, 86),
                SecondaryText = Color.FromArgb(226, 232, 244),
                ToggleOff = Color.FromArgb(58, 65, 84),
                ToggleKnob = Color.White,
                DropdownSelectBg = Color.FromArgb(44, 58, 94),
                ToastBg = Color.FromArgb(236, 241, 250),
                ToastText = Color.FromArgb(19, 22, 31)
            };
        }

        public static PrismTheme Light()
        {
            return new PrismTheme
            {
                IsDark = false,
                WindowBg = Color.FromArgb(244, 246, 251),
                WindowBorder = Color.FromArgb(212, 220, 234),
                HeaderDivider = Color.FromArgb(226, 231, 241),
                CardBg = Color.FromArgb(255, 255, 255),
                CardBorder = Color.FromArgb(222, 228, 239),
                CardBorderHover = Color.FromArgb(164, 184, 230),
                TextPrimary = Color.FromArgb(24, 29, 41),
                TextSecondary = Color.FromArgb(96, 107, 128),
                TextMuted = Color.FromArgb(136, 146, 166),
                InputBg = Color.FromArgb(250, 251, 254),
                InputHoverBg = Color.FromArgb(242, 246, 252),
                InputBorder = Color.FromArgb(205, 214, 228),
                AccentBlue = Color.FromArgb(72, 106, 245),
                AccentViolet = Color.FromArgb(114, 84, 242),
                AccentHoverBlue = Color.FromArgb(58, 92, 232),
                AccentHoverViolet = Color.FromArgb(98, 68, 228),
                AccentText = Color.White,
                EmeraldBg = Color.FromArgb(232, 248, 241),
                EmeraldHoverBg = Color.FromArgb(215, 242, 230),
                EmeraldBorder = Color.FromArgb(148, 216, 188),
                EmeraldText = Color.FromArgb(16, 118, 82),
                ChipBg = Color.FromArgb(255, 255, 255),
                ChipHoverBg = Color.FromArgb(241, 245, 253),
                ChipBorder = Color.FromArgb(214, 221, 235),
                SecondaryBg = Color.FromArgb(255, 255, 255),
                SecondaryHover = Color.FromArgb(240, 244, 251),
                SecondaryPress = Color.FromArgb(228, 235, 247),
                SecondaryBorder = Color.FromArgb(210, 218, 232),
                SecondaryText = Color.FromArgb(34, 41, 56),
                ToggleOff = Color.FromArgb(198, 206, 222),
                ToggleKnob = Color.White,
                DropdownSelectBg = Color.FromArgb(234, 240, 254),
                ToastBg = Color.FromArgb(28, 33, 46),
                ToastText = Color.White
            };
        }

        public static PrismTheme Lerp(PrismTheme a, PrismTheme b, float t)
        {
            if (t <= 0f) return a;
            if (t >= 1f) return b;
            return new PrismTheme
            {
                IsDark = t >= 0.5f,
                WindowBg = Gfx.Lerp(a.WindowBg, b.WindowBg, t),
                WindowBorder = Gfx.Lerp(a.WindowBorder, b.WindowBorder, t),
                HeaderDivider = Gfx.Lerp(a.HeaderDivider, b.HeaderDivider, t),
                CardBg = Gfx.Lerp(a.CardBg, b.CardBg, t),
                CardBorder = Gfx.Lerp(a.CardBorder, b.CardBorder, t),
                CardBorderHover = Gfx.Lerp(a.CardBorderHover, b.CardBorderHover, t),
                TextPrimary = Gfx.Lerp(a.TextPrimary, b.TextPrimary, t),
                TextSecondary = Gfx.Lerp(a.TextSecondary, b.TextSecondary, t),
                TextMuted = Gfx.Lerp(a.TextMuted, b.TextMuted, t),
                InputBg = Gfx.Lerp(a.InputBg, b.InputBg, t),
                InputHoverBg = Gfx.Lerp(a.InputHoverBg, b.InputHoverBg, t),
                InputBorder = Gfx.Lerp(a.InputBorder, b.InputBorder, t),
                AccentBlue = Gfx.Lerp(a.AccentBlue, b.AccentBlue, t),
                AccentViolet = Gfx.Lerp(a.AccentViolet, b.AccentViolet, t),
                AccentHoverBlue = Gfx.Lerp(a.AccentHoverBlue, b.AccentHoverBlue, t),
                AccentHoverViolet = Gfx.Lerp(a.AccentHoverViolet, b.AccentHoverViolet, t),
                AccentText = Gfx.Lerp(a.AccentText, b.AccentText, t),
                EmeraldBg = Gfx.Lerp(a.EmeraldBg, b.EmeraldBg, t),
                EmeraldHoverBg = Gfx.Lerp(a.EmeraldHoverBg, b.EmeraldHoverBg, t),
                EmeraldBorder = Gfx.Lerp(a.EmeraldBorder, b.EmeraldBorder, t),
                EmeraldText = Gfx.Lerp(a.EmeraldText, b.EmeraldText, t),
                ChipBg = Gfx.Lerp(a.ChipBg, b.ChipBg, t),
                ChipHoverBg = Gfx.Lerp(a.ChipHoverBg, b.ChipHoverBg, t),
                ChipBorder = Gfx.Lerp(a.ChipBorder, b.ChipBorder, t),
                SecondaryBg = Gfx.Lerp(a.SecondaryBg, b.SecondaryBg, t),
                SecondaryHover = Gfx.Lerp(a.SecondaryHover, b.SecondaryHover, t),
                SecondaryPress = Gfx.Lerp(a.SecondaryPress, b.SecondaryPress, t),
                SecondaryBorder = Gfx.Lerp(a.SecondaryBorder, b.SecondaryBorder, t),
                SecondaryText = Gfx.Lerp(a.SecondaryText, b.SecondaryText, t),
                ToggleOff = Gfx.Lerp(a.ToggleOff, b.ToggleOff, t),
                ToggleKnob = Gfx.Lerp(a.ToggleKnob, b.ToggleKnob, t),
                DropdownSelectBg = Gfx.Lerp(a.DropdownSelectBg, b.DropdownSelectBg, t),
                ToastBg = Gfx.Lerp(a.ToastBg, b.ToastBg, t),
                ToastText = Gfx.Lerp(a.ToastText, b.ToastText, t)
            };
        }
    }

    public static class Gfx
    {
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint uPeriod);

        [DllImport("winmm.dll")]
        public static extern uint timeEndPeriod(uint uPeriod);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        public static void ApplyWin11Corners(IntPtr handle)
        {
            if (handle == IntPtr.Zero) return;
            try
            {
                int pref = DWMWCP_ROUND;
                DwmSetWindowAttribute(handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
            }
            catch { }
        }

        public static void DragWindow(IntPtr handle)
        {
            ReleaseCapture();
            SendMessage(handle, 0xA1, 0x2, 0);
        }

        public static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0.5f) { path.AddRectangle(r); return path; }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Lerp(Color a, Color b, float t)
        {
            if (t <= 0f) return a;
            if (t >= 1f) return b;
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * t),
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        public static void DrawPrismLogo(Graphics g, float x, float y, float size)
        {
            var bg = new RectangleF(x, y, size, size);
            using (var p = RoundedRect(bg, 7f))
            using (var b = new LinearGradientBrush(bg, Color.FromArgb(46, 58, 108), Color.FromArgb(26, 30, 52), 45f))
            using (var pen = new Pen(Color.FromArgb(95, 118, 198), 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }
            float cx = x + size / 2f;
            float cy = y + size / 2f + 0.5f;
            var top = new PointF(cx, y + 5f);
            var left = new PointF(x + 5.5f, y + size - 5.5f);
            var right = new PointF(x + size - 5.5f, y + size - 5.5f);
            var mid = new PointF(cx, cy + 1.5f);

            using (var b1 = new SolidBrush(Color.FromArgb(215, 128, 180, 255)))
            using (var b2 = new SolidBrush(Color.FromArgb(215, 160, 126, 255)))
            using (var b3 = new SolidBrush(Color.FromArgb(210, 92, 112, 232)))
            using (var edge = new Pen(Color.FromArgb(210, 235, 245, 255), 0.9f))
            {
                g.FillPolygon(b1, new[] { top, left, mid });
                g.FillPolygon(b2, new[] { top, right, mid });
                g.FillPolygon(b3, new[] { left, right, mid });
                g.DrawPolygon(edge, new[] { top, left, right });
                g.DrawLine(edge, top, mid);
            }
        }
    }

    public class PrismHeroCard : Control
    {
        public event EventHandler PreviewClicked;

        private PrismTheme _theme = PrismTheme.Dark();
        private float _themeBlend = 1f; // 1 = dark, 0 = light
        private uint _targetW = 2304, _targetH = 1440, _targetHz = 240;
        private float _dispW = 2304f, _dispH = 1440f;
        private float _targetRatioBar = 0.48f, _dispRatioBar = 0.48f;
        private string _ratioText = "16:10";
        private string _stretchText = "+11.1% 拉宽";

        private RectangleF _previewBtnRect;
        private bool _previewHover;
        private bool _previewPress;
        private float _previewHoverAnim;
        private float _ripple = 1f;
        private PointF _ripplePt;

        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        private struct DustMote { public float X, Y, R, Speed, Phase; }
        private readonly DustMote[] _motes;

        public PrismHeroCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            var rnd = new Random(2304);
            _motes = new DustMote[18];
            for (int i = 0; i < _motes.Length; i++)
            {
                _motes[i] = new DustMote
                {
                    X = 0.42f + (float)rnd.NextDouble() * 0.56f,
                    Y = 0.08f + (float)rnd.NextDouble() * 0.84f,
                    R = 0.7f + (float)rnd.NextDouble() * 1.4f,
                    Speed = 0.3f + (float)rnd.NextDouble() * 0.6f,
                    Phase = (float)(rnd.NextDouble() * Math.PI * 2.0)
                };
            }
            _animTimer = new System.Windows.Forms.Timer { Interval = 24 }; // ~40fps ambient + smooth numbers
            _animTimer.Tick += OnTick;
        }

        public void StartAmbient() { _sw.Start(); _lastSec = 0; _animTimer.Start(); }
        public void StopAmbient() { _animTimer.Stop(); }

        public void ApplyTheme(PrismTheme theme, float darkFactor)
        {
            _theme = theme;
            _themeBlend = darkFactor;
            Invalidate();
        }

        public void SetResolutionInfo(uint gameW, uint gameH, uint hz, uint deskW, uint deskH, bool immediate)
        {
            _targetW = gameW;
            _targetH = gameH;
            _targetHz = hz;

            double gRatio = gameH > 0 ? (double)gameW / gameH : 16.0 / 9.0;
            double dRatio = deskH > 0 ? (double)deskW / deskH : 16.0 / 9.0;
            _ratioText = DisplayHelper.ShortRatio(gameW, gameH);
            double pct = ((dRatio / gRatio) - 1.0) * 100.0;
            if (Math.Abs(pct) < 0.8)
            {
                _stretchText = "原生无拉伸";
                _targetRatioBar = 0.22f;
            }
            else if (pct > 0)
            {
                _stretchText = string.Format("+{0:0.0}% 拉宽", pct);
                // Map 0%..35% stretch nicely onto 0.25..0.95 bar width
                _targetRatioBar = (float)Math.Max(0.25, Math.Min(0.96, 0.25 + (pct / 35.0) * 0.70));
            }
            else
            {
                _stretchText = string.Format("{0:0.0}%", pct);
                _targetRatioBar = 0.18f;
            }

            if (immediate)
            {
                _dispW = _targetW;
                _dispH = _targetH;
                _dispRatioBar = _targetRatioBar;
            }
            Invalidate();
        }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.004, now - _lastSec));
            _lastSec = now;

            float k = 1f - (float)Math.Exp(-14.0 * dt);
            _dispW += (_targetW - _dispW) * k;
            _dispH += (_targetH - _dispH) * k;
            if (Math.Abs(_targetW - _dispW) < 0.6f) _dispW = _targetW;
            if (Math.Abs(_targetH - _dispH) < 0.6f) _dispH = _targetH;

            _dispRatioBar += (_targetRatioBar - _dispRatioBar) * k;
            float targetHov = _previewHover ? 1f : 0f;
            _previewHoverAnim += (targetHov - _previewHoverAnim) * (1f - (float)Math.Exp(-18.0 * dt));
            if (_ripple < 1f) _ripple = Math.Min(1f, _ripple + dt * 3.2f);

            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool hov = _previewBtnRect.Contains(e.Location);
            if (hov != _previewHover)
            {
                _previewHover = hov;
                Cursor = hov ? Cursors.Hand : Cursors.Default;
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _previewHover = false;
            _previewPress = false;
            Cursor = Cursors.Default;
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && _previewBtnRect.Contains(e.Location))
            {
                _previewPress = true;
                _ripplePt = e.Location;
                _ripple = 0f;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_previewPress)
            {
                _previewPress = false;
                if (_previewBtnRect.Contains(e.Location) && PreviewClicked != null)
                    PreviewClicked(this, EventArgs.Empty);
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float t = (float)_sw.Elapsed.TotalSeconds;
            var cardRect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var cardPath = Gfx.RoundedRect(cardRect, 14f))
            {
                var st = g.Save();
                g.SetClip(cardPath);

                // 1. Base obsidian-navy / ice-crystal gradient
                Color bgLeft = Gfx.Lerp(Color.FromArgb(234, 241, 253), Color.FromArgb(14, 18, 30), _themeBlend);
                Color bgRight = Gfx.Lerp(Color.FromArgb(215, 228, 250), Color.FromArgb(25, 34, 58), _themeBlend);
                using (var bgBrush = new LinearGradientBrush(cardRect, bgLeft, bgRight, 18f))
                    g.FillRectangle(bgBrush, cardRect);

                // 2. Soft breathing caustic glow behind prism intersection
                float breath = (float)(Math.Sin(t * 1.1) * 0.5 + 0.5);
                float driftX = (float)(Math.Sin(t * 0.55) * 8.0);
                float driftY = (float)(Math.Cos(t * 0.45) * 5.0);
                float vx = Width * 0.72f + driftX;
                float vy = Height * 0.50f + driftY;

                DrawRadialGlow(g, vx - 35f, vy + 18f, 155f,
                    Color.FromArgb((int)(55 + breath * 26), 94, 128, 255));
                DrawRadialGlow(g, vx + 30f, vy - 14f, 130f,
                    Color.FromArgb((int)(46 + (1f - breath) * 24), 146, 98, 255));
                DrawRadialGlow(g, vx - 8f, vy, 78f,
                    Color.FromArgb((int)(42 + breath * 22), 140, 220, 255));

                // 3. Diagonal Optical Glass Prism Beams & Facets (pure vector)
                DrawOpticalPrismFacets(g, Width, Height, vx, vy, breath);

                // 4. Floating dust specks
                Color moteBase = _themeBlend > 0.5f ? Color.FromArgb(210, 228, 255) : Color.FromArgb(90, 120, 190);
                for (int i = 0; i < _motes.Length; i++)
                {
                    var m = _motes[i];
                    float mx = m.X * Width + (float)Math.Sin(t * m.Speed + m.Phase) * 6f;
                    float my = m.Y * Height + (float)Math.Cos(t * m.Speed * 0.8 + m.Phase) * 4f;
                    int a = (int)((0.25 + 0.55 * (Math.Sin(t * m.Speed * 1.7 + m.Phase) * 0.5 + 0.5)) * (_themeBlend > 0.5f ? 170 : 95));
                    using (var mb = new SolidBrush(Color.FromArgb(a, moteBase)))
                        g.FillEllipse(mb, mx - m.R, my - m.R, m.R * 2f, m.R * 2f);
                }

                // 5. Left vignette for razor-sharp typography legibility
                var vigRect = new RectangleF(0, 0, Width * 0.65f, Height);
                Color vigStart = Color.FromArgb(_themeBlend > 0.5f ? 165 : 130, bgLeft);
                using (var vb = new LinearGradientBrush(vigRect, vigStart, Color.FromArgb(0, bgLeft), 0f))
                    g.FillRectangle(vb, vigRect);

                // 6. Typography & Ratio Light Bar
                Color titleCol = Gfx.Lerp(Color.FromArgb(20, 26, 40), Color.White, _themeBlend);
                Color subCol = Gfx.Lerp(Color.FromArgb(84, 98, 124), Color.FromArgb(172, 184, 210), _themeBlend);
                Color accentCol = Gfx.Lerp(Color.FromArgb(72, 106, 245), Color.FromArgb(132, 168, 255), _themeBlend);

                using (var fSmall = new Font("Microsoft YaHei UI", 8.8f))
                using (var fBig = new Font("Segoe UI", 27f, FontStyle.Bold))
                using (var fMul = new Font("Segoe UI", 19f, FontStyle.Regular))
                using (var fMeta = new Font("Microsoft YaHei UI", 9.2f))
                {
                    TextRenderer.DrawText(g, "游戏目标分辨率", fSmall, new Rectangle(24, 18, 180, 20), subCol, TextFormatFlags.Left);

                    string wStr = ((int)Math.Round(_dispW)).ToString();
                    string hStr = ((int)Math.Round(_dispH)).ToString();
                    Size wSz = TextRenderer.MeasureText(g, wStr, fBig, Size.Empty, TextFormatFlags.NoPadding);
                    Size xSz = TextRenderer.MeasureText(g, " × ", fMul, Size.Empty, TextFormatFlags.NoPadding);

                    int yBig = 40;
                    TextRenderer.DrawText(g, wStr, fBig, new Point(22, yBig), titleCol, TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(g, " × ", fMul, new Point(22 + wSz.Width - 2, yBig + 10), subCol, TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(g, hStr, fBig, new Point(22 + wSz.Width + xSz.Width - 6, yBig), titleCol, TextFormatFlags.NoPadding);

                    string meta = string.Format("{0}   ·   {1} Hz   ·   {2}", _ratioText, _targetHz, _stretchText);
                    TextRenderer.DrawText(g, meta, fMeta, new Rectangle(24, 96, 300, 22), subCol, TextFormatFlags.Left);
                }

                // Glowing Stretch Ratio Progress Bar
                var barTrack = new RectangleF(24, 126, 214, 6);
                Color trackCol = _themeBlend > 0.5f ? Color.FromArgb(65, 255, 255, 255) : Color.FromArgb(40, 30, 50, 90);
                using (var tp = Gfx.RoundedRect(barTrack, 3f))
                using (var tb = new SolidBrush(trackCol))
                    g.FillPath(tb, tp);

                float fillW = Math.Max(14f, barTrack.Width * _dispRatioBar);
                var barFill = new RectangleF(barTrack.X, barTrack.Y, fillW, barTrack.Height);
                var glowFill = new RectangleF(barFill.X - 2, barFill.Y - 2.5f, barFill.Width + 4, barFill.Height + 5);
                using (var gp = Gfx.RoundedRect(glowFill, 5f))
                using (var gb = new SolidBrush(Color.FromArgb(55, 118, 128, 255)))
                    g.FillPath(gb, gp);
                using (var fp = Gfx.RoundedRect(barFill, 3f))
                using (var fb = new LinearGradientBrush(barFill, _theme.AccentBlue, _theme.AccentViolet, 0f))
                    g.FillPath(fb, fp);

                // 7. Bottom-right Frosted Glass Pill Button: "▶ 预览 10 秒"
                _previewBtnRect = new RectangleF(Width - 134, Height - 48, 114, 32);
                using (var bp = Gfx.RoundedRect(_previewBtnRect, 9f))
                {
                    Color btnBg = _themeBlend > 0.5f
                        ? Gfx.Lerp(Color.FromArgb(128, 22, 28, 44), Color.FromArgb(178, 38, 48, 76), _previewHoverAnim)
                        : Gfx.Lerp(Color.FromArgb(180, 255, 255, 255), Color.FromArgb(230, 255, 255, 255), _previewHoverAnim);
                    Color btnBdr = _themeBlend > 0.5f
                        ? Gfx.Lerp(Color.FromArgb(95, 190, 210, 255), Color.FromArgb(180, 150, 190, 255), _previewHoverAnim)
                        : Gfx.Lerp(Color.FromArgb(130, 140, 165, 210), _theme.AccentBlue, _previewHoverAnim);

                    using (var bb = new SolidBrush(btnBg))
                        g.FillPath(bb, bp);

                    if (_ripple < 1f)
                    {
                        var rs = g.Save();
                        g.SetClip(bp);
                        float rad = 110f * (1f - (float)Math.Pow(1f - _ripple, 2.5));
                        int ra = (int)((1f - _ripple) * 70f);
                        using (var rb = new SolidBrush(Color.FromArgb(Math.Max(0, ra), 255, 255, 255)))
                            g.FillEllipse(rb, _ripplePt.X - rad, _ripplePt.Y - rad, rad * 2f, rad * 2f);
                        g.Restore(rs);
                    }

                    using (var bpen = new Pen(btnBdr, 1f))
                        g.DrawPath(bpen, bp);

                    // Play triangle icon + label
                    float tx = _previewBtnRect.X + 15f;
                    float ty = _previewBtnRect.Y + _previewBtnRect.Height / 2f;
                    using (var tb = new SolidBrush(titleCol))
                        g.FillPolygon(tb, new[] { new PointF(tx, ty - 4.5f), new PointF(tx, ty + 4.5f), new PointF(tx + 7f, ty) });

                    using (var fBtn = new Font("Microsoft YaHei UI", 8.8f, FontStyle.Bold))
                        TextRenderer.DrawText(g, "预览 10 秒", fBtn,
                            new Rectangle((int)_previewBtnRect.X + 24, (int)_previewBtnRect.Y, (int)_previewBtnRect.Width - 28, (int)_previewBtnRect.Height),
                            titleCol, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                g.Restore(st);

                // Crisp outer glass border
                Color outerBdr = _themeBlend > 0.5f ? Color.FromArgb(80, 120, 155, 220) : Color.FromArgb(140, 175, 200, 235);
                using (var pen = new Pen(outerBdr, 1f))
                    g.DrawPath(pen, cardPath);
            }
        }

        private void DrawOpticalPrismFacets(Graphics g, float w, float h, float vx, float vy, float breath)
        {
            // Upper-left diagonal glass prism bar
            PointF[] prism1 = {
                new PointF(w * 0.45f, -12f),
                new PointF(w * 0.57f, -12f),
                new PointF(vx + 8f, vy - 10f),
                new PointF(vx - 16f, vy + 14f)
            };
            using (var b = new LinearGradientBrush(new PointF(w * 0.48f, 0), new PointF(vx, vy),
                Color.FromArgb(20, 140, 175, 255), Color.FromArgb((int)(92 + breath * 20), 175, 208, 255)))
                g.FillPolygon(b, prism1);

            // Sharp specular top & bottom bevel edges on prism1
            using (var pHi = new Pen(Color.FromArgb((int)(145 + breath * 45), 220, 238, 255), 1.35f))
            using (var pSoft = new Pen(Color.FromArgb(80, 130, 175, 255), 1f))
            {
                g.DrawLine(pHi, prism1[1], prism1[2]);
                g.DrawLine(pSoft, prism1[0], prism1[3]);
                g.DrawLine(pHi, prism1[2], prism1[3]);
            }

            // Lower-right intersecting crystal prism block
            PointF[] prism2 = {
                new PointF(vx + 4f, vy + 6f),
                new PointF(w + 14f, vy + 52f),
                new PointF(w + 14f, h + 16f),
                new PointF(vx - 26f, h + 16f)
            };
            using (var b = new LinearGradientBrush(new PointF(vx, vy), new PointF(w, h),
                Color.FromArgb((int)(105 + breath * 22), 132, 165, 255), Color.FromArgb(26, 48, 72, 135)))
                g.FillPolygon(b, prism2);

            using (var pHi2 = new Pen(Color.FromArgb((int)(160 + breath * 40), 218, 236, 255), 1.4f))
            using (var pCyan = new Pen(Color.FromArgb(115, 118, 224, 255), 1.1f))
            {
                g.DrawLine(pHi2, prism2[0], prism2[1]);
                g.DrawLine(pCyan, prism2[0], prism2[3]);
            }

            // Reflected caustic light ribbon shooting down-left
            PointF[] beam = {
                new PointF(vx - 6f, vy + 2f),
                new PointF(vx + 10f, vy + 18f),
                new PointF(w * 0.42f, h + 12f),
                new PointF(w * 0.28f, h + 12f)
            };
            using (var bb = new LinearGradientBrush(new PointF(vx, vy), new PointF(w * 0.35f, h),
                Color.FromArgb((int)(78 + breath * 25), 166, 134, 255), Color.FromArgb(0, 92, 130, 255)))
                g.FillPolygon(bb, beam);

            // Crisp starflare highlight right at the prism crystal vertex
            float fl = 14f + breath * 5f;
            using (var pFlare = new Pen(Color.FromArgb((int)(165 + breath * 50), 240, 248, 255), 1.3f))
            {
                g.DrawLine(pFlare, vx - fl, vy, vx + fl, vy);
                g.DrawLine(pFlare, vx, vy - fl * 0.85f, vx, vy + fl * 0.85f);
            }
            DrawRadialGlow(g, vx, vy, 22f, Color.FromArgb((int)(130 + breath * 40), 235, 245, 255));
        }

        private static void DrawRadialGlow(Graphics g, float cx, float cy, float radius, Color centerColor)
        {
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(cx - radius, cy - radius, radius * 2f, radius * 2f);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = centerColor;
                    pgb.SurroundColors = new[] { Color.FromArgb(0, centerColor) };
                    g.FillEllipse(pgb, cx - radius, cy - radius, radius * 2f, radius * 2f);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null) _animTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    public class PresetChip : Control
    {
        private PrismTheme _theme = PrismTheme.Dark();
        private bool _active;
        private bool _installed = true;
        private bool _isEmeraldAction;
        private bool _hover;
        private float _hoverAnim;
        private float _activeAnim;
        private float _ripple = 1f;
        private PointF _ripplePt;

        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public uint ResWidth { get; set; }
        public uint ResHeight { get; set; }

        public bool IsEmeraldAction
        {
            get { return _isEmeraldAction; }
            set { _isEmeraldAction = value; Invalidate(); }
        }

        public bool IsInstalled
        {
            get { return _installed; }
            set { _installed = value; Invalidate(); }
        }

        public bool IsActive
        {
            get { return _active; }
            set
            {
                if (_active != value)
                {
                    _active = value;
                    StartAnim();
                }
            }
        }

        public void SetActiveImmediate(bool active)
        {
            _active = active;
            _activeAnim = active ? 1f : 0f;
            Invalidate();
        }

        public PresetChip()
        {
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnTick;
        }

        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }

        private void StartAnim()
        {
            if (!_animTimer.Enabled) { _sw.Restart(); _lastSec = 0; _animTimer.Start(); }
        }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;
            float k = 1f - (float)Math.Exp(-16.0 * dt);
            float tH = _hover ? 1f : 0f;
            float tA = _active ? 1f : 0f;
            _hoverAnim += (tH - _hoverAnim) * k;
            _activeAnim += (tA - _activeAnim) * k;
            if (_ripple < 1f) _ripple = Math.Min(1f, _ripple + dt * 3.4f);

            if (Math.Abs(tH - _hoverAnim) < 0.005f && Math.Abs(tA - _activeAnim) < 0.005f && _ripple >= 1f)
            {
                _hoverAnim = tH;
                _activeAnim = tA;
                _animTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; StartAnim(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; StartAnim(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { _ripplePt = e.Location; _ripple = 0f; StartAnim(); }
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
            float r = rect.Height / 2f;

            if (_isEmeraldAction)
            {
                Color bg = Gfx.Lerp(_theme.EmeraldBg, _theme.EmeraldHoverBg, _hoverAnim);
                using (var p = Gfx.RoundedRect(rect, r))
                using (var b = new SolidBrush(bg))
                using (var pen = new Pen(_theme.EmeraldBorder, 1f))
                {
                    g.FillPath(b, p);
                    DrawRipple(g, p, _theme.EmeraldText);
                    g.DrawPath(pen, p);
                }
                TextRenderer.DrawText(g, Text, Font, Rectangle.Round(rect), _theme.EmeraldText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            // Soft glow when active
            if (_activeAnim > 0.05f)
            {
                var glow = new RectangleF(0.2f, 0.2f, Width - 0.4f, Height - 0.4f);
                using (var gp = Gfx.RoundedRect(glow, glow.Height / 2f))
                using (var gb = new SolidBrush(Color.FromArgb((int)(65 * _activeAnim), _theme.AccentBlue)))
                    g.FillPath(gb, gp);
            }

            using (var p = Gfx.RoundedRect(rect, r))
            {
                Color baseBg = Gfx.Lerp(_theme.ChipBg, _theme.ChipHoverBg, _hoverAnim);
                if (_activeAnim > 0.02f)
                {
                    Color c1 = Gfx.Lerp(baseBg, _theme.AccentBlue, _activeAnim);
                    Color c2 = Gfx.Lerp(baseBg, _theme.AccentViolet, _activeAnim);
                    using (var gb = new LinearGradientBrush(rect, c1, c2, 0f))
                        g.FillPath(gb, p);
                }
                else
                {
                    using (var sb = new SolidBrush(baseBg))
                        g.FillPath(sb, p);
                }

                DrawRipple(g, p, Color.White);

                Color bdr = Gfx.Lerp(_theme.ChipBorder, _theme.AccentBlue, Math.Max(_activeAnim, _hoverAnim * 0.55f));
                using (var pen = new Pen(bdr, _activeAnim > 0.3f ? 1.2f : 1f))
                {
                    if (!_installed && _activeAnim < 0.1f) pen.DashStyle = DashStyle.Dash;
                    g.DrawPath(pen, p);
                }
            }

            Color textCol = Gfx.Lerp(_installed ? _theme.TextSecondary : _theme.TextMuted, Color.White, _activeAnim);
            if (_hoverAnim > 0.3f && _activeAnim < 0.3f && _installed)
                textCol = Gfx.Lerp(textCol, _theme.TextPrimary, _hoverAnim);

            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(rect), textCol,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void DrawRipple(Graphics g, GraphicsPath clip, Color col)
        {
            if (_ripple >= 1f) return;
            var st = g.Save();
            g.SetClip(clip);
            float rad = Width * 0.85f * (1f - (float)Math.Pow(1f - _ripple, 2.5));
            int a = (int)((1f - _ripple) * 55f);
            using (var b = new SolidBrush(Color.FromArgb(Math.Max(0, a), col)))
                g.FillEllipse(b, _ripplePt.X - rad, _ripplePt.Y - rad, rad * 2f, rad * 2f);
            g.Restore(st);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null) _animTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    public class PrismCardPanel : Panel
    {
        public Color CardBackColor { get; set; }
        public Color BorderColor { get; set; }
        public Color HoverBorderColor { get; set; }
        public int CornerRadius { get; set; }
        public bool DrawFlowNodes { get; set; }
        public Color AccentBlue { get; set; }
        public Color MutedNode { get; set; }
        public bool DrawPrefIcons { get; set; }
        public Color IconColor { get; set; }

        private float _hoverAnim;
        private bool _isHovered;
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public PrismCardPanel()
        {
            CornerRadius = 12;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnTick;
        }

        public void SetHovered(bool hovered)
        {
            if (_isHovered == hovered) return;
            _isHovered = hovered;
            if (!_animTimer.Enabled) { _sw.Restart(); _lastSec = 0; _animTimer.Start(); }
        }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;
            float target = _isHovered ? 1f : 0f;
            _hoverAnim += (target - _hoverAnim) * (1f - (float)Math.Exp(-14.0 * dt));
            if (Math.Abs(target - _hoverAnim) < 0.005f) { _hoverAnim = target; _animTimer.Stop(); }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Color bdr = Gfx.Lerp(BorderColor, HoverBorderColor, _hoverAnim);

            using (var p = Gfx.RoundedRect(rect, CornerRadius))
            using (var b = new SolidBrush(CardBackColor))
            using (var pen = new Pen(bdr, _hoverAnim > 0.2f ? 1.2f : 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }

            if (DrawFlowNodes)
            {
                float cx = 24f;
                float y1 = 31f;
                float y2 = 79f;
                using (var linePen = new Pen(Color.FromArgb(95, MutedNode), 1.4f))
                    g.DrawLine(linePen, cx, y1 + 8f, cx, y2 - 8f);

                // Node 1 (glowing active blue dot)
                using (var halo = new SolidBrush(Color.FromArgb(52, AccentBlue)))
                using (var dot = new SolidBrush(AccentBlue))
                using (var ring = new Pen(Color.FromArgb(140, AccentBlue), 1.2f))
                {
                    g.FillEllipse(halo, cx - 8f, y1 - 8f, 16f, 16f);
                    g.DrawEllipse(ring, cx - 7f, y1 - 7f, 14f, 14f);
                    g.FillEllipse(dot, cx - 3.6f, y1 - 3.6f, 7.2f, 7.2f);
                }

                // Node 2 (muted restore dot)
                using (var halo2 = new SolidBrush(Color.FromArgb(40, MutedNode)))
                using (var dot2 = new SolidBrush(MutedNode))
                {
                    g.FillEllipse(halo2, cx - 7f, y2 - 7f, 14f, 14f);
                    g.FillEllipse(dot2, cx - 3.4f, y2 - 3.4f, 6.8f, 6.8f);
                }
            }

            if (DrawPrefIcons)
            {
                // Power icon on left (x=18, cy=27)
                using (var pen = new Pen(IconColor, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawArc(pen, 18f, 20f, 14f, 14f, -50f, 280f);
                    g.DrawLine(pen, 25f, 18.5f, 25f, 25f);

                    // Bell icon in middle (x=186, cy=27)
                    float bx = 191f;
                    g.DrawArc(pen, bx - 5f, 20f, 10f, 10f, 180f, 180f);
                    g.DrawLine(pen, bx - 5f, 25f, bx - 6.2f, 30.5f);
                    g.DrawLine(pen, bx + 5f, 25f, bx + 6.2f, 30.5f);
                    g.DrawLine(pen, bx - 6.8f, 30.5f, bx + 6.8f, 30.5f);
                    g.DrawArc(pen, bx - 2f, 31f, 4f, 3f, 0f, 180f);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null) _animTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    public class PrismButton : Control
    {
        public bool IsPrimaryGradient { get; set; }
        public bool DrawSaveIcon { get; set; }
        public int CornerRadius { get; set; }

        private PrismTheme _theme = PrismTheme.Dark();
        private bool _hover;
        private bool _pressed;
        private float _hoverAnim;
        private float _pressAnim;
        private float _ripple = 1f;
        private PointF _ripplePt;

        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public PrismButton()
        {
            CornerRadius = 9;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnTick;
        }

        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }

        private void StartAnim() { if (!_animTimer.Enabled) { _sw.Restart(); _lastSec = 0; _animTimer.Start(); } }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;
            float k = 1f - (float)Math.Exp(-18.0 * dt);
            float tH = (_hover && Enabled) ? 1f : 0f;
            float tP = (_pressed && Enabled) ? 1f : 0f;
            _hoverAnim += (tH - _hoverAnim) * k;
            _pressAnim += (tP - _pressAnim) * k;
            if (_ripple < 1f) _ripple = Math.Min(1f, _ripple + dt * 3.1f);
            if (Math.Abs(tH - _hoverAnim) < 0.005f && Math.Abs(tP - _pressAnim) < 0.005f && _ripple >= 1f)
            {
                _hoverAnim = tH; _pressAnim = tP; _animTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; StartAnim(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; StartAnim(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && Enabled) { _pressed = true; _ripplePt = e.Location; _ripple = 0f; StartAnim(); }
            base.OnMouseDown(e);
        }
        protected override void OnMouseUp(MouseEventArgs e) { if (_pressed) { _pressed = false; StartAnim(); } base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
            if (IsPrimaryGradient)
            {
                if (_hoverAnim > 0.05f)
                {
                    var glow = new RectangleF(0f, 0f, Width, Height);
                    using (var gp = Gfx.RoundedRect(glow, CornerRadius + 1))
                    using (var gb = new SolidBrush(Color.FromArgb((int)(55 * _hoverAnim), _theme.AccentBlue)))
                        g.FillPath(gb, gp);
                }
                Color c1 = Gfx.Lerp(_theme.AccentBlue, _theme.AccentHoverBlue, _hoverAnim);
                Color c2 = Gfx.Lerp(_theme.AccentViolet, _theme.AccentHoverViolet, _hoverAnim);
                using (var p = Gfx.RoundedRect(rect, CornerRadius))
                using (var b = new LinearGradientBrush(rect, c1, c2, 0f))
                {
                    g.FillPath(b, p);
                    DrawRipple(g, p, Color.White, 60f);
                }
                if (DrawSaveIcon)
                {
                    float ix = 20f, iy = Height / 2f - 6.5f;
                    using (var pen = new Pen(Color.White, 1.4f))
                    {
                        g.DrawRectangle(pen, ix, iy, 12f, 12f);
                        g.DrawRectangle(pen, ix + 3f, iy, 6f, 4.5f);
                        g.DrawLine(pen, ix + 3f, iy + 8.5f, ix + 9f, iy + 8.5f);
                    }
                    TextRenderer.DrawText(g, Text, Font, new Rectangle(24, 0, Width - 28, Height), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                else
                {
                    TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                return;
            }

            Color bg = Gfx.Lerp(_theme.SecondaryBg, _theme.SecondaryHover, _hoverAnim);
            bg = Gfx.Lerp(bg, _theme.SecondaryPress, _pressAnim);
            using (var p = Gfx.RoundedRect(rect, CornerRadius))
            using (var b = new SolidBrush(bg))
            using (var pen = new Pen(_theme.SecondaryBorder, 1f))
            {
                g.FillPath(b, p);
                DrawRipple(g, p, _theme.AccentBlue, 40f);
                g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), _theme.SecondaryText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void DrawRipple(Graphics g, GraphicsPath clip, Color col, float maxAlpha)
        {
            if (_ripple >= 1f) return;
            var st = g.Save();
            g.SetClip(clip);
            float maxR = (float)Math.Sqrt(Width * Width + Height * Height) * 0.75f;
            float rad = maxR * (1f - (float)Math.Pow(1f - _ripple, 2.5));
            int a = (int)((1f - _ripple) * maxAlpha);
            using (var b = new SolidBrush(Color.FromArgb(Math.Max(0, a), col)))
                g.FillEllipse(b, _ripplePt.X - rad, _ripplePt.Y - rad, rad * 2f, rad * 2f);
            g.Restore(st);
        }

        protected override void Dispose(bool disposing) { if (disposing && _animTimer != null) _animTimer.Dispose(); base.Dispose(disposing); }
    }

    public enum HeaderIconKind { Theme, Minimize, Close }

    public class HeaderIconButton : Control
    {
        public HeaderIconKind Kind { get; set; }
        private PrismTheme _theme = PrismTheme.Dark();
        private bool _hover;
        private float _hoverAnim;
        private float _angle;
        private float _targetAngle;
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public HeaderIconButton()
        {
            Size = new Size(30, 30);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnTick;
        }

        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }
        public void Spin() { _targetAngle += 180f; StartAnim(); }
        private void StartAnim() { if (!_animTimer.Enabled) { _sw.Restart(); _lastSec = 0; _animTimer.Start(); } }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;
            float tH = _hover ? 1f : 0f;
            _hoverAnim += (tH - _hoverAnim) * (1f - (float)Math.Exp(-18.0 * dt));
            _angle += (_targetAngle - _angle) * (1f - (float)Math.Exp(-12.0 * dt));
            if (Math.Abs(tH - _hoverAnim) < 0.005f && Math.Abs(_targetAngle - _angle) < 0.25f)
            {
                _hoverAnim = tH; _angle = _targetAngle; _animTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; StartAnim(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; StartAnim(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_hoverAnim > 0.01f)
            {
                Color hi = Kind == HeaderIconKind.Close
                    ? Color.FromArgb((int)(190 * _hoverAnim), 220, 62, 74)
                    : Color.FromArgb((int)(_theme.IsDark ? 36 * _hoverAnim : 24 * _hoverAnim), _theme.TextPrimary);
                using (var p = Gfx.RoundedRect(new RectangleF(1, 1, Width - 2, Height - 2), 7f))
                using (var b = new SolidBrush(hi))
                    g.FillPath(b, p);
            }

            Color fg = (Kind == HeaderIconKind.Close && _hoverAnim > 0.4f)
                ? Color.White
                : Gfx.Lerp(_theme.TextSecondary, _theme.TextPrimary, _hoverAnim);

            float cx = Width / 2f;
            float cy = Height / 2f;

            if (Kind == HeaderIconKind.Minimize)
            {
                using (var p = new Pen(fg, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(p, cx - 5f, cy, cx + 5f, cy);
            }
            else if (Kind == HeaderIconKind.Close)
            {
                using (var p = new Pen(fg, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(p, cx - 4.5f, cy - 4.5f, cx + 4.5f, cy + 4.5f);
                    g.DrawLine(p, cx + 4.5f, cy - 4.5f, cx - 4.5f, cy + 4.5f);
                }
            }
            else
            {
                var st = g.Save();
                g.TranslateTransform(cx, cy);
                g.RotateTransform(_angle);
                if (_theme.IsDark)
                {
                    using (var p = new Pen(fg, 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    using (var b = new SolidBrush(fg))
                    {
                        g.FillEllipse(b, -3.2f, -3.2f, 6.4f, 6.4f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4.0;
                            g.DrawLine(p, (float)(Math.Cos(a) * 5.0), (float)(Math.Sin(a) * 5.0),
                                (float)(Math.Cos(a) * 7.2), (float)(Math.Sin(a) * 7.2));
                        }
                    }
                }
                else
                {
                    using (var b = new SolidBrush(fg))
                    using (var cut = new SolidBrush(_theme.WindowBg))
                    {
                        g.FillEllipse(b, -6f, -6f, 12f, 12f);
                        g.FillEllipse(cut, -2.2f, -7.2f, 10.5f, 10.5f);
                    }
                }
                g.Restore(st);
            }
        }

        protected override void Dispose(bool disposing) { if (disposing && _animTimer != null) _animTimer.Dispose(); base.Dispose(disposing); }
    }

    public class StatusBadge : Control
    {
        private PrismTheme _theme = PrismTheme.Dark();
        private string _text = "监控中";
        private Color _dotColor = Color.FromArgb(62, 207, 142);
        private readonly System.Windows.Forms.Timer _pulseTimer;
        private readonly Stopwatch _sw = new Stopwatch();

        public StatusBadge()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _pulseTimer = new System.Windows.Forms.Timer { Interval = 33 };
            _pulseTimer.Tick += (s, e) => Invalidate(new Rectangle(0, 0, 24, Height));
        }

        public void StartPulse() { _sw.Start(); _pulseTimer.Start(); }
        public void StopPulse() { _pulseTimer.Stop(); }
        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }
        public void SetStatus(string text, Color dotColor) { _text = text; _dotColor = dotColor; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Color bg = _theme.IsDark ? Color.FromArgb(24, 52, 46) : Color.FromArgb(228, 246, 238);
            Color bdr = _theme.IsDark ? Color.FromArgb(42, 94, 80) : Color.FromArgb(164, 218, 194);
            Color fg = _theme.IsDark ? Color.FromArgb(110, 232, 182) : Color.FromArgb(18, 118, 82);

            using (var p = Gfx.RoundedRect(rect, rect.Height / 2f))
            using (var b = new SolidBrush(bg))
            using (var pen = new Pen(bdr, 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }

            double phase = (Math.Sin(_sw.Elapsed.TotalSeconds * 2.5) + 1.0) * 0.5;
            float cx = 12f, cy = Height / 2f;
            float hr = 3.5f + (float)(phase * 3.0);
            using (var hb = new SolidBrush(Color.FromArgb((int)(70 * (1.0 - phase * 0.65)), _dotColor)))
            using (var db = new SolidBrush(_dotColor))
            {
                g.FillEllipse(hb, cx - hr, cy - hr, hr * 2f, hr * 2f);
                g.FillEllipse(db, cx - 3.2f, cy - 3.2f, 6.4f, 6.4f);
            }

            TextRenderer.DrawText(g, _text, Font, new Rectangle(19, 0, Width - 23, Height), fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void Dispose(bool disposing) { if (disposing && _pulseTimer != null) _pulseTimer.Dispose(); base.Dispose(disposing); }
    }

    public class ModernDropdown : Control
    {
        public event EventHandler SelectedIndexChanged;

        private readonly List<object> _items = new List<object>();
        private int _selectedIndex = -1;
        private PrismTheme _theme = PrismTheme.Dark();
        private bool _hover;
        private bool _isOpen;
        private float _hoverAnim;
        private float _arrowAnim;
        private ToolStripDropDown _popup;

        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public IList<object> Items { get { return _items; } }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set
            {
                if (value < -1 || value >= _items.Count) return;
                if (_selectedIndex != value)
                {
                    _selectedIndex = value;
                    Invalidate();
                    if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
                }
            }
        }

        public object SelectedItem
        {
            get { return (_selectedIndex >= 0 && _selectedIndex < _items.Count) ? _items[_selectedIndex] : null; }
        }

        public ModernDropdown()
        {
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnTick;
        }

        public void ClearItems() { _items.Clear(); _selectedIndex = -1; Invalidate(); }
        public void AddItem(object item) { _items.Add(item); }
        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }
        private void StartAnim() { if (!_animTimer.Enabled) { _sw.Restart(); _lastSec = 0; _animTimer.Start(); } }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;
            float k = 1f - (float)Math.Exp(-18.0 * dt);
            float tH = (_hover || _isOpen) ? 1f : 0f;
            float tA = _isOpen ? 1f : 0f;
            _hoverAnim += (tH - _hoverAnim) * k;
            _arrowAnim += (tA - _arrowAnim) * k;
            if (Math.Abs(tH - _hoverAnim) < 0.005f && Math.Abs(tA - _arrowAnim) < 0.005f)
            {
                _hoverAnim = tH; _arrowAnim = tA; _animTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; StartAnim(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; StartAnim(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && _items.Count > 0)
            {
                if (_isOpen) { if (_popup != null) _popup.Close(); }
                else ShowPopup();
            }
            base.OnMouseDown(e);
        }

        private void ShowPopup()
        {
            int itemH = 30;
            int maxVisible = Math.Min(_items.Count, 10);
            int listH = maxVisible * itemH + 8;
            int popW = Math.Max(Width, 104);

            var listControl = new DropdownPopupList(_items, _selectedIndex, _theme, popW, listH, itemH, Font);
            listControl.ItemPicked += idx =>
            {
                var p = _popup;
                if (p != null && !p.IsDisposed) p.Close();
                SelectedIndex = idx;
            };

            var host = new ToolStripControlHost(listControl) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = new Size(popW, listH) };
            var popup = new ToolStripDropDown { Padding = Padding.Empty, Margin = Padding.Empty, DropShadowEnabled = true, AutoSize = false, Size = new Size(popW, listH), BackColor = _theme.CardBg };
            popup.Items.Add(host);
            popup.Closed += (s, e) =>
            {
                _isOpen = false;
                if (_popup == popup) _popup = null;
                StartAnim();
                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (!popup.IsDisposed) popup.Dispose();
                    }));
                }
            };

            _popup = popup;
            _isOpen = true;
            StartAnim();
            _popup.Show(this, new Point(0, Height + 4));
            listControl.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color bg = Gfx.Lerp(_theme.InputBg, _theme.InputHoverBg, _hoverAnim);
            Color bdr = Gfx.Lerp(_theme.InputBorder, _theme.AccentBlue, _isOpen ? 1f : _hoverAnim * 0.5f);
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

            using (var p = Gfx.RoundedRect(rect, 8f))
            using (var b = new SolidBrush(bg))
            using (var pen = new Pen(bdr, _isOpen ? 1.4f : 1f))
            {
                g.FillPath(b, p);
                g.DrawPath(pen, p);
            }

            string text = SelectedItem != null ? SelectedItem.ToString() : "";
            TextRenderer.DrawText(g, text, Font, new Rectangle(11, 0, Width - 32, Height), _theme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            float cx = Width - 15f, cy = Height / 2f;
            var st = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(_arrowAnim * 180f);
            using (var pen = new Pen(_theme.TextSecondary, 1.55f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pen, new[] { new PointF(-3.8f, -1.8f), new PointF(0f, 2.2f), new PointF(3.8f, -1.8f) });
            g.Restore(st);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { if (_animTimer != null) _animTimer.Dispose(); if (_popup != null) _popup.Dispose(); }
            base.Dispose(disposing);
        }
    }

    internal class DropdownPopupList : Control
    {
        public event Action<int> ItemPicked;
        private readonly List<object> _items;
        private readonly int _selectedIndex;
        private readonly PrismTheme _theme;
        private readonly int _itemHeight;
        private int _hoverIndex = -1;
        private int _scrollOffset;
        private readonly int _maxScroll;

        public DropdownPopupList(List<object> items, int selectedIndex, PrismTheme theme, int width, int height, int itemHeight, Font font)
        {
            _items = items; _selectedIndex = selectedIndex; _theme = theme; _itemHeight = itemHeight;
            Font = font; Size = new Size(width, height); Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true);
            int contentH = _items.Count * _itemHeight + 8;
            _maxScroll = Math.Max(0, contentH - height);
            if (_selectedIndex >= 0) _scrollOffset = Math.Max(0, Math.Min(_maxScroll, _selectedIndex * _itemHeight - height / 2 + _itemHeight / 2));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int idx = (e.Y - 4 + _scrollOffset) / _itemHeight;
            if (idx < 0 || idx >= _items.Count) idx = -1;
            if (idx != _hoverIndex) { _hoverIndex = idx; Invalidate(); }
            base.OnMouseMove(e);
        }
        protected override void OnMouseLeave(EventArgs e) { _hoverIndex = -1; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (_maxScroll > 0)
            {
                int next = Math.Max(0, Math.Min(_maxScroll, _scrollOffset - e.Delta / 120 * _itemHeight * 2));
                if (next != _scrollOffset) { _scrollOffset = next; Invalidate(); }
            }
            base.OnMouseWheel(e);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int idx = (e.Y - 4 + _scrollOffset) / _itemHeight;
                if (idx >= 0 && idx < _items.Count && ItemPicked != null) ItemPicked(idx);
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (var bg = new SolidBrush(_theme.CardBg))
            using (var bdr = new Pen(_theme.CardBorder, 1f))
            {
                g.FillRectangle(bg, 0, 0, Width, Height);
                g.DrawRectangle(bdr, 0, 0, Width - 1, Height - 1);
            }

            int rightPad = _maxScroll > 0 ? 12 : 6;
            for (int i = 0; i < _items.Count; i++)
            {
                int y = 4 + i * _itemHeight - _scrollOffset;
                if (y + _itemHeight < 0 || y > Height) continue;
                bool isSel = i == _selectedIndex, isHov = i == _hoverIndex;
                var ir = new RectangleF(5, y + 1, Width - 5 - rightPad, _itemHeight - 2);
                if (isHov || isSel)
                {
                    Color hi = isHov ? _theme.DropdownSelectBg : Color.FromArgb(_theme.IsDark ? 48 : 30, _theme.AccentBlue);
                    using (var p = Gfx.RoundedRect(ir, 6))
                    using (var b = new SolidBrush(hi)) g.FillPath(b, p);
                }
                if (isSel)
                {
                    using (var bar = new SolidBrush(_theme.AccentBlue))
                        g.FillRectangle(bar, 7, y + 7, 3, _itemHeight - 14);
                }
                TextRenderer.DrawText(g, _items[i].ToString(), Font, new Rectangle(15, y, Width - 20 - rightPad, _itemHeight),
                    isSel ? _theme.AccentBlue : _theme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            if (_maxScroll > 0)
            {
                float trackH = Height - 12f, contentH = _items.Count * _itemHeight + 8f;
                float thumbH = Math.Max(24f, trackH * (Height / contentH));
                float thumbY = 6f + (trackH - thumbH) * ((float)_scrollOffset / _maxScroll);
                using (var tp = Gfx.RoundedRect(new RectangleF(Width - 7f, thumbY, 4f, thumbH), 2f))
                using (var tb = new SolidBrush(Color.FromArgb(120, _theme.TextSecondary)))
                    g.FillPath(tb, tp);
            }
        }
    }

    public class PrismToggle : Control
    {
        public event EventHandler CheckedChanged;
        private bool _checked;
        public bool Checked
        {
            get { return _checked; }
            set { if (_checked != value) { _checked = value; StartAnim(); if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty); } }
        }

        private PrismTheme _theme = PrismTheme.Dark();
        private float _pos;
        private bool _hover;
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public PrismToggle()
        {
            Size = new Size(40, 22);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnTick;
        }

        public void SetCheckedImmediate(bool value) { _checked = value; _pos = value ? 1f : 0f; Invalidate(); }
        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }
        private void StartAnim() { if (!_animTimer.Enabled) { _sw.Restart(); _lastSec = 0; _animTimer.Start(); } }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;
            float target = _checked ? 1f : 0f;
            _pos += (target - _pos) * (1f - (float)Math.Exp(-18.0 * dt));
            if (Math.Abs(target - _pos) < 0.004f) { _pos = target; _animTimer.Stop(); }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
            float r = rect.Height / 2f;

            using (var p = Gfx.RoundedRect(rect, r))
            {
                if (_pos > 0.02f)
                {
                    Color c1 = Gfx.Lerp(_theme.ToggleOff, _theme.AccentBlue, _pos);
                    Color c2 = Gfx.Lerp(_theme.ToggleOff, _theme.AccentViolet, _pos);
                    using (var gb = new LinearGradientBrush(rect, c1, c2, 0f))
                        g.FillPath(gb, p);
                }
                else
                {
                    using (var sb = new SolidBrush(_theme.ToggleOff))
                        g.FillPath(sb, p);
                }
            }

            float ks = _hover ? (rect.Height - 4.5f) : (rect.Height - 5.5f);
            float pad = (rect.Height - ks) / 2f;
            float x = rect.X + pad + _pos * (rect.Width - ks - pad * 2f);
            using (var kb = new SolidBrush(_theme.ToggleKnob))
                g.FillEllipse(kb, x, rect.Y + pad, ks, ks);
        }

        protected override void Dispose(bool disposing) { if (disposing && _animTimer != null) _animTimer.Dispose(); base.Dispose(disposing); }
    }

    public class ToastBanner : Control
    {
        private PrismTheme _theme = PrismTheme.Dark();
        private string _message = "";
        private float _anim;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _holdSeconds = 2.0;

        public ToastBanner()
        {
            Visible = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _timer = new System.Windows.Forms.Timer { Interval = 8 };
            _timer.Tick += OnTick;
        }

        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }

        public void ShowMessage(string msg, double holdSeconds = 2.0)
        {
            _message = msg; _holdSeconds = holdSeconds; _anim = 0f;
            Visible = true; BringToFront(); _sw.Restart(); _timer.Start(); Invalidate();
        }

        private void OnTick(object sender, EventArgs e)
        {
            double elapsed = _sw.Elapsed.TotalSeconds;
            double fadeIn = 0.16, fadeOutStart = fadeIn + _holdSeconds, fadeOutDur = 0.24;
            if (elapsed < fadeIn) _anim = 1f - (float)Math.Pow(1f - (elapsed / fadeIn), 3.0);
            else if (elapsed < fadeOutStart) _anim = 1f;
            else if (elapsed < fadeOutStart + fadeOutDur) _anim = 1f - (float)((elapsed - fadeOutStart) / fadeOutDur);
            else { _anim = 0f; _timer.Stop(); Visible = false; }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_anim <= 0.01f) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float yOff = (1f - _anim) * 10f;
            var rect = new RectangleF(1f, 1f + yOff, Width - 2f, Height - 12f);
            using (var p = Gfx.RoundedRect(rect, rect.Height / 2f))
            using (var b = new SolidBrush(Color.FromArgb((int)Math.Round(_anim * 238f), _theme.ToastBg)))
                g.FillPath(b, p);
            TextRenderer.DrawText(g, _message, Font, Rectangle.Round(rect),
                Color.FromArgb((int)Math.Round(_anim * 255f), _theme.ToastText),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void Dispose(bool disposing) { if (disposing && _timer != null) _timer.Dispose(); base.Dispose(disposing); }
    }

    public static class DisplayHelper
    {
        public const int ENUM_CURRENT_SETTINGS = -1;
        public const uint CDS_UPDATEREGISTRY = 0x00000001;
        public const int DISP_CHANGE_SUCCESSFUL = 0;
        public const uint DM_BITSPERPEL = 0x00040000;
        public const uint DM_PELSWIDTH = 0x00080000;
        public const uint DM_PELSHEIGHT = 0x00100000;
        public const uint DM_DISPLAYFREQUENCY = 0x00400000;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
            public ushort dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
            public uint dmFields;
            public int dmPositionX, dmPositionY;
            public uint dmDisplayOrientation, dmDisplayFixedOutput;
            public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
            public ushort dmLogPixels;
            public uint dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
            public uint dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool EnumDisplaySettingsEx(string lpszDeviceName, int iModeNum, ref DEVMODE lpDevMode, uint dwFlags);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int ChangeDisplaySettingsEx(string lpszDeviceName, ref DEVMODE lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);
        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        public static DEVMODE CreateDevMode() { var dm = new DEVMODE(); dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE)); return dm; }
        public static DEVMODE GetCurrentMode() { var dm = CreateDevMode(); EnumDisplaySettingsEx(null, ENUM_CURRENT_SETTINGS, ref dm, 0); return dm; }

        public static List<DEVMODE> GetAllModes()
        {
            var list = new List<DEVMODE>();
            var dm = CreateDevMode();
            int i = 0;
            while (EnumDisplaySettingsEx(null, i, ref dm, 0)) { list.Add(dm); i++; dm = CreateDevMode(); }
            return list;
        }

        public static bool Is2KOrHigherMonitor(List<ResolutionOption> options) { return options.Any(o => o.Width >= 2560 && o.Height >= 1440); }

        public static List<ResolutionOption> GetGroupedOptions()
        {
            var map = new Dictionary<string, ResolutionOption>();
            foreach (var m in GetAllModes())
            {
                if (m.dmBitsPerPel != 32 || m.dmPelsWidth < 800 || m.dmPelsHeight < 600) continue;
                string key = m.dmPelsWidth + "x" + m.dmPelsHeight;
                ResolutionOption opt;
                if (!map.TryGetValue(key, out opt))
                {
                    opt = new ResolutionOption { Width = m.dmPelsWidth, Height = m.dmPelsHeight, RefreshRates = new List<uint>() };
                    map[key] = opt;
                }
                if (!opt.RefreshRates.Contains(m.dmDisplayFrequency)) opt.RefreshRates.Add(m.dmDisplayFrequency);
            }

            var list = map.Values.OrderByDescending(o => (long)o.Width * o.Height).ThenByDescending(o => o.Width).ToList();
            foreach (var opt in list)
            {
                opt.RefreshRates.Sort((a, b) => b.CompareTo(a));
                opt.Label = string.Format("{0} × {1}  ({2})", opt.Width, opt.Height, ShortRatio(opt.Width, opt.Height));
            }
            return list;
        }

        public static string ShortRatio(uint w, uint h)
        {
            if (h == 0) return "16:9";
            double r = (double)w / h;
            if (Math.Abs(r - 16.0 / 9.0) < 0.02) return "16:9";
            if (Math.Abs(r - 16.0 / 10.0) < 0.02) return "16:10";
            if (Math.Abs(r - 4.0 / 3.0) < 0.02) return "4:3";
            if (Math.Abs(r - 3.0 / 2.0) < 0.02) return "3:2";
            if (Math.Abs(r - 14.0 / 9.0) < 0.02) return "14:9";
            if (Math.Abs(r - 5.0 / 4.0) < 0.02) return "5:4";
            if (Math.Abs(r - 21.0 / 9.0) < 0.05) return "21:9";
            uint g = Gcd(w, h);
            return string.Format("{0}:{1}", w / g, h / g);
        }

        private static uint Gcd(uint a, uint b) { while (b != 0) { uint t = a % b; a = b; b = t; } return a == 0 ? 1 : a; }

        public static int SetResolution(uint width, uint height, uint preferredRefreshRate, out string detail)
        {
            var current = GetCurrentMode();
            if (current.dmPelsWidth == width && current.dmPelsHeight == height && (preferredRefreshRate == 0 || current.dmDisplayFrequency == preferredRefreshRate))
            {
                detail = string.Format("已是目标分辨率 {0}x{1} @ {2}Hz，无需切换", current.dmPelsWidth, current.dmPelsHeight, current.dmDisplayFrequency);
                return DISP_CHANGE_SUCCESSFUL;
            }
            DEVMODE bestMatch = default(DEVMODE);
            bool foundExact = false, foundFallback = false;
            uint bestFallbackHz = 0;
            foreach (var mode in GetAllModes())
            {
                if (mode.dmPelsWidth == width && mode.dmPelsHeight == height && mode.dmBitsPerPel == 32)
                {
                    if (preferredRefreshRate > 0 && mode.dmDisplayFrequency == preferredRefreshRate) { bestMatch = mode; foundExact = true; break; }
                    if (!foundFallback || mode.dmDisplayFrequency > bestFallbackHz) { bestMatch = mode; bestFallbackHz = mode.dmDisplayFrequency; foundFallback = true; }
                }
            }
            if (!foundExact && !foundFallback) { detail = string.Format("未在系统中找到 {0}x{1}，请先点击【+ 写入N卡】", width, height); return -999; }
            bestMatch.dmFields = DM_PELSWIDTH | DM_PELSHEIGHT | DM_DISPLAYFREQUENCY | DM_BITSPERPEL;
            int ret = ChangeDisplaySettingsEx(null, ref bestMatch, IntPtr.Zero, CDS_UPDATEREGISTRY, IntPtr.Zero);
            detail = ret == DISP_CHANGE_SUCCESSFUL
                ? string.Format("成功切换分辨率为 {0}x{1} @ {2}Hz", bestMatch.dmPelsWidth, bestMatch.dmPelsHeight, bestMatch.dmDisplayFrequency)
                : string.Format("切换分辨率 {0}x{1} 失败，错误码: {2}", bestMatch.dmPelsWidth, bestMatch.dmPelsHeight, ret);
            return ret;
        }
    }

    public static class NvidiaModesManager
    {
        private const string DisplayClassKey = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
        public static readonly string[] Presets2K = new[] { "2304x1440", "2240x1440", "2160x1440", "2048x1440" };
        public static readonly string[] Presets1080P = new[] { "1728x1080", "1680x1080", "1620x1080", "1440x1080" };

        private const uint DIGCF_PRESENT = 0x00000002;
        private const uint DIF_PROPERTYCHANGE = 0x00000012;
        private const uint DICS_PROPCHANGE = 0x00000003;
        private const uint DICS_FLAG_GLOBAL = 0x00000001;
        private const uint SPDRP_DEVICEDESC = 0x00000000;
        private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);
        private static readonly Guid GUID_DEVCLASS_DISPLAY = new Guid("{4d36e968-e325-11ce-bfc1-08002be10318}");

        [StructLayout(LayoutKind.Sequential)] private struct SP_DEVINFO_DATA { public uint cbSize; public Guid ClassGuid; public uint DevInst; public IntPtr Reserved; }
        [StructLayout(LayoutKind.Sequential)] private struct SP_CLASSINSTALL_HEADER { public uint cbSize; public uint InstallFunction; }
        [StructLayout(LayoutKind.Sequential)] private struct SP_PROPCHANGE_PARAMS { public SP_CLASSINSTALL_HEADER ClassInstallHeader; public uint StateChange; public uint Scope; public uint HwProfile; }

        [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)] private static extern IntPtr SetupDiGetClassDevs(ref Guid classGuid, string enumerator, IntPtr hwndParent, uint flags);
        [DllImport("setupapi.dll", SetLastError = true)] private static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, ref SP_DEVINFO_DATA deviceInfoData);
        [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)] private static extern bool SetupDiGetDeviceRegistryProperty(IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData, uint property, out uint propertyRegDataType, byte[] propertyBuffer, uint propertyBufferSize, out uint requiredSize);
        [DllImport("setupapi.dll", SetLastError = true)] private static extern bool SetupDiSetClassInstallParams(IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData, ref SP_PROPCHANGE_PARAMS classInstallParams, uint classInstallParamsSize);
        [DllImport("setupapi.dll", SetLastError = true)] private static extern bool SetupDiCallClassInstaller(uint installFunction, IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData);
        [DllImport("setupapi.dll", SetLastError = true)] private static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

        public static string GetBackupPath(string appDir) { return Path.Combine(appDir, "nv_modes_backup.json"); }

        public static bool HasNvidiaAdapter()
        {
            try
            {
                using (var cls = Registry.LocalMachine.OpenSubKey(DisplayClassKey, false))
                {
                    if (cls == null) return false;
                    foreach (string name in cls.GetSubKeyNames())
                    {
                        if (name.Length != 4) continue;
                        try
                        {
                            using (var sub = cls.OpenSubKey(name, false))
                            {
                                string desc = sub != null ? sub.GetValue("DriverDesc") as string : null;
                                if (!string.IsNullOrEmpty(desc) && desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 && sub.GetValue("NV_Modes") != null)
                                    return true;
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
            return false;
        }

        public static int InstallPresetsElevated(string appDir, bool is2K, out string message)
        {
            string[] presets = is2K ? Presets2K : Presets1080P;
            string backupPath = GetBackupPath(appDir);
            var backups = new List<NvModesBackupEntry>();
            int modifiedCount = 0;

            using (var cls = Registry.LocalMachine.OpenSubKey(DisplayClassKey, false))
            {
                if (cls == null) { message = "无法打开系统显示驱动注册表项。"; return 1; }
                foreach (string name in cls.GetSubKeyNames())
                {
                    if (name.Length != 4) continue;
                    string fullSubKey = DisplayClassKey + @"\" + name;
                    try
                    {
                        using (var sub = Registry.LocalMachine.OpenSubKey(fullSubKey, true))
                        {
                            if (sub == null) continue;
                            string desc = sub.GetValue("DriverDesc") as string;
                            if (string.IsNullOrEmpty(desc) || desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) < 0) continue;
                            object rawObj = sub.GetValue("NV_Modes");
                            string[] lines = rawObj as string[];
                            if (lines == null) { string s = rawObj as string; if (!string.IsNullOrEmpty(s)) lines = new[] { s }; }
                            if (lines == null || lines.Length == 0) continue;

                            backups.Add(new NvModesBackupEntry { SubKeyPath = fullSubKey, DriverDesc = desc, OriginalModes = (string[])lines.Clone() });
                            string joined = string.Join(" ", lines);
                            var missing = new List<string>();
                            foreach (string res in presets)
                            {
                                if (joined.IndexOf(res + "x", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    joined.IndexOf(res + "=", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    joined.IndexOf(res + " ", StringComparison.OrdinalIgnoreCase) < 0)
                                    missing.Add(res + "x32,64");
                            }
                            if (missing.Count == 0) { modifiedCount++; continue; }
                            sub.SetValue("NV_Modes", InjectIntoNvModes(lines, string.Join(" ", missing)), RegistryValueKind.MultiString);
                            modifiedCount++;
                        }
                    }
                    catch (Exception ex) { message = "写入 NVIDIA 驱动配置失败：" + ex.Message; return 2; }
                }
            }
            if (modifiedCount == 0) { message = "未检测到可用的 NVIDIA 显卡驱动（NV_Modes）。"; return 3; }
            if (!File.Exists(backupPath) && backups.Count > 0)
                File.WriteAllText(backupPath, new JavaScriptSerializer().Serialize(backups), new UTF8Encoding(false));

            string restartMsg;
            bool restarted = RestartNvidiaAdapters(out restartMsg);
            message = restarted ? "已写入 NVIDIA 拉伸分辨率并刷新驱动！" : "已写入分辨率，请重启电脑后生效（" + restartMsg + "）。";
            return 0;
        }

        public static int RestoreBackupElevated(string appDir, out string message)
        {
            string backupPath = GetBackupPath(appDir);
            if (!File.Exists(backupPath)) { message = "未找到备份文件。"; return 1; }
            try
            {
                var backups = new JavaScriptSerializer().Deserialize<List<NvModesBackupEntry>>(File.ReadAllText(backupPath, Encoding.UTF8));
                foreach (var b in backups)
                {
                    using (var sub = Registry.LocalMachine.OpenSubKey(b.SubKeyPath, true))
                        if (sub != null && b.OriginalModes != null) sub.SetValue("NV_Modes", b.OriginalModes, RegistryValueKind.MultiString);
                }
                File.Delete(backupPath);
                string restartMsg;
                bool restarted = RestartNvidiaAdapters(out restartMsg);
                message = restarted ? "已还原 NVIDIA 默认分辨率表并刷新驱动。" : "已还原默认表，请重启电脑后生效。";
                return 0;
            }
            catch (Exception ex) { message = "还原失败：" + ex.Message; return 3; }
        }

        private static string[] InjectIntoNvModes(string[] lines, string tokens)
        {
            var result = (string[])lines.Clone();
            for (int i = 0; i < result.Length; i++)
            {
                string line = result[i];
                if (string.IsNullOrEmpty(line)) continue;
                int starIdx = line.IndexOf("{*}S", StringComparison.OrdinalIgnoreCase);
                if (starIdx >= 0)
                {
                    int eqIdx = line.IndexOf("=1;", starIdx, StringComparison.OrdinalIgnoreCase);
                    result[i] = eqIdx > starIdx ? line.Insert(eqIdx, " " + tokens) : line.Insert(starIdx + 4, " " + tokens);
                    return result;
                }
            }
            var list = new List<string>(result); list.Add("{*}S " + tokens + "=1;"); return list.ToArray();
        }

        private static bool RestartNvidiaAdapters(out string errorDetail)
        {
            errorDetail = "";
            Guid g = GUID_DEVCLASS_DISPLAY;
            IntPtr hDevInfo = SetupDiGetClassDevs(ref g, null, IntPtr.Zero, DIGCF_PRESENT);
            if (hDevInfo == INVALID_HANDLE_VALUE) { errorDetail = "错误码 " + Marshal.GetLastWin32Error(); return false; }
            bool any = false;
            try
            {
                var devInfo = new SP_DEVINFO_DATA { cbSize = (uint)Marshal.SizeOf(typeof(SP_DEVINFO_DATA)) };
                for (uint i = 0; SetupDiEnumDeviceInfo(hDevInfo, i, ref devInfo); i++)
                {
                    uint rt, rs; byte[] buf = new byte[512];
                    if (!SetupDiGetDeviceRegistryProperty(hDevInfo, ref devInfo, SPDRP_DEVICEDESC, out rt, buf, (uint)buf.Length, out rs)) continue;
                    string desc = Encoding.Unicode.GetString(buf, 0, (int)rs).TrimEnd('\0');
                    if (desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    var pcp = new SP_PROPCHANGE_PARAMS
                    {
                        ClassInstallHeader = new SP_CLASSINSTALL_HEADER { cbSize = (uint)Marshal.SizeOf(typeof(SP_CLASSINSTALL_HEADER)), InstallFunction = DIF_PROPERTYCHANGE },
                        StateChange = DICS_PROPCHANGE, Scope = DICS_FLAG_GLOBAL, HwProfile = 0
                    };
                    if (SetupDiSetClassInstallParams(hDevInfo, ref devInfo, ref pcp, (uint)Marshal.SizeOf(typeof(SP_PROPCHANGE_PARAMS))) &&
                        SetupDiCallClassInstaller(DIF_PROPERTYCHANGE, hDevInfo, ref devInfo)) any = true;
                    else errorDetail = "错误码 " + Marshal.GetLastWin32Error();
                }
            }
            finally { SetupDiDestroyDeviceInfoList(hDevInfo); }
            return any;
        }
    }

    public class SmoothProgressBar : Control
    {
        private PrismTheme _theme = PrismTheme.Dark();
        private float _progress = 1f;
        public float Progress { get { return _progress; } set { _progress = Math.Max(0f, Math.Min(1f, value)); Invalidate(); } }
        public SmoothProgressBar() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true); }
        public void ApplyTheme(PrismTheme theme) { _theme = theme; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var track = new RectangleF(0, 0, Width - 1f, Height - 1f);
            float r = track.Height / 2f;
            using (var tp = Gfx.RoundedRect(track, r))
            using (var tb = new SolidBrush(_theme.ToggleOff)) g.FillPath(tb, tp);
            float fw = track.Width * _progress;
            if (fw > 2f)
            {
                var fill = new RectangleF(0, 0, fw, track.Height);
                using (var fp = Gfx.RoundedRect(fill, r))
                using (var fb = new LinearGradientBrush(fill, _theme.AccentBlue, _theme.AccentViolet, 0f))
                    g.FillPath(fb, fp);
            }
        }
    }

    public class PreviewDialog : Form
    {
        private readonly Label _lblCountdown;
        private readonly SmoothProgressBar _progressBar;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Stopwatch _sw = new Stopwatch();
        private const double TotalSeconds = 10.0;
        private readonly PrismTheme _theme;

        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ClassStyle |= 0x20000; return cp; }
        }

        public PreviewDialog(uint w, uint h, uint hz, PrismTheme theme)
        {
            _theme = theme;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(388, 158);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = theme.WindowBg;
            Opacity = 0.0;

            var lblInfo = new Label
            {
                Text = string.Format("正在预览游戏分辨率：{0} × {1} @ {2}Hz", w, h, hz),
                Font = new Font("Microsoft YaHei UI", 10.2f, FontStyle.Bold),
                ForeColor = theme.TextPrimary,
                BackColor = theme.WindowBg,
                Location = new Point(22, 20),
                Size = new Size(344, 24)
            };

            _lblCountdown = new Label
            {
                Text = "10.0 秒后自动恢复原桌面分辨率",
                ForeColor = theme.TextSecondary,
                BackColor = theme.WindowBg,
                Font = new Font("Microsoft YaHei UI", 8.8f),
                Location = new Point(22, 48),
                Size = new Size(344, 20)
            };

            _progressBar = new SmoothProgressBar { Location = new Point(22, 78), Size = new Size(344, 7), BackColor = theme.WindowBg };
            _progressBar.ApplyTheme(theme);

            var btnRestore = new PrismButton
            {
                Text = "看完了，立即恢复桌面分辨率",
                IsPrimaryGradient = true,
                BackColor = theme.WindowBg,
                Location = new Point(92, 104),
                Size = new Size(204, 36),
                Font = new Font("Microsoft YaHei UI", 9.2f, FontStyle.Bold)
            };
            btnRestore.ApplyTheme(theme);
            btnRestore.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

            Controls.AddRange(new Control[] { lblInfo, _lblCountdown, _progressBar, btnRestore });

            _timer = new System.Windows.Forms.Timer { Interval = 8 };
            _timer.Tick += (s, e) =>
            {
                double elapsed = _sw.Elapsed.TotalSeconds;
                if (Opacity < 1.0) Opacity = Math.Min(1.0, elapsed / 0.16);
                double left = Math.Max(0.0, TotalSeconds - elapsed);
                _progressBar.Progress = (float)(left / TotalSeconds);
                _lblCountdown.Text = string.Format("{0:0.0} 秒后自动恢复原桌面分辨率", left);
                if (left <= 0.0) { _timer.Stop(); DialogResult = DialogResult.Cancel; Close(); }
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(_theme.WindowBorder, 1f))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Gfx.ApplyWin11Corners(Handle);
            Gfx.timeBeginPeriod(1);
            _sw.Start();
            _timer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop(); _timer.Dispose();
            Gfx.timeEndPeriod(1);
            base.OnFormClosed(e);
        }
    }

    public class PrismSettingsForm : Form
    {
        private readonly string _appDir;
        private readonly string _exePath;
        private readonly PrismTheme _lightTheme = PrismTheme.Light();
        private readonly PrismTheme _darkTheme = PrismTheme.Dark();
        private PrismTheme _theme;
        private float _themeAnim;
        private bool _targetDark;

        private readonly Label _lblAppName;
        private readonly StatusBadge _statusBadge;
        private readonly HeaderIconButton _btnTheme;
        private readonly HeaderIconButton _btnMin;
        private readonly HeaderIconButton _btnClose;

        private readonly PrismHeroCard _heroCard;
        private readonly Label _lblPresetTitle;
        private readonly PresetChip[] _presetChips = new PresetChip[4];
        private readonly PresetChip _btnWriteNv;

        private readonly PrismCardPanel _cardFlow;
        private readonly Label _lblStep1;
        private readonly Label _lblStep2;
        private readonly ModernDropdown _cmbGameRes;
        private readonly ModernDropdown _cmbGameHz;
        private readonly ModernDropdown _cmbDeskRes;
        private readonly ModernDropdown _cmbDeskHz;

        private readonly PrismCardPanel _cardPrefs;
        private readonly Label _lblAutoStart;
        private readonly PrismToggle _tglAutoStart;
        private readonly Label _lblNotify;
        private readonly PrismToggle _tglNotify;
        private readonly Label _lnkGuide;

        private readonly Label _lnkRestore;
        private readonly PrismButton _btnCancel;
        private readonly PrismButton _btnSave;
        private readonly ToastBanner _toast;

        private readonly System.Windows.Forms.Timer _openTimer;
        private readonly Stopwatch _openSw = new Stopwatch();
        private int _targetTop;
        private bool _isClosingFade;
        private DialogResult _pendingResult;

        private readonly System.Windows.Forms.Timer _themeTimer;
        private readonly Stopwatch _themeSw = new Stopwatch();
        private double _themeLastSec;

        private List<ResolutionOption> _options;
        private bool _is2KMonitor;
        private bool _isPopulating;

        public ResolutionConfig SelectedGameResolution { get; private set; }
        public ResolutionConfig SelectedDesktopResolution { get; private set; }
        public bool AutoStartEnabled { get; private set; }
        public bool NotificationsEnabled { get; private set; }
        public bool DarkThemeEnabled { get { return _targetDark; } }

        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ClassStyle |= 0x20000; return cp; } // CS_DROPSHADOW
        }

        public PrismSettingsForm(AppConfig cfg, bool isFirstRun, bool currentAutoStart, string appDir, string exePath, string statusText, Color statusDot)
        {
            _appDir = appDir;
            _exePath = exePath;
            _targetDark = cfg == null || cfg.DarkTheme; // Default Dark Optical Prism!
            _themeAnim = _targetDark ? 1f : 0f;
            _theme = _targetDark ? _darkTheme : _lightTheme;

            Text = "三角洲分辨率切换";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 586);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            DoubleBuffered = true;
            Opacity = 0.0;

            // --- Integrated Frameless Header (0..54) ---
            _lblAppName = new Label
            {
                Text = "三角洲分辨率切换",
                Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold),
                Location = new Point(56, 15),
                Size = new Size(146, 24)
            };
            _lblAppName.MouseDown += OnHeaderMouseDown;

            _statusBadge = new StatusBadge
            {
                Location = new Point(206, 15),
                Size = new Size(80, 24),
                Font = new Font("Microsoft YaHei UI", 8.2f, FontStyle.Bold)
            };
            _statusBadge.SetStatus(statusText, statusDot);
            _statusBadge.MouseDown += OnHeaderMouseDown;

            _btnTheme = new HeaderIconButton { Kind = HeaderIconKind.Theme, Location = new Point(442, 12) };
            _btnTheme.Click += (s, e) =>
            {
                _targetDark = !_targetDark;
                _btnTheme.Spin();
                _themeSw.Restart();
                _themeLastSec = 0;
                _themeTimer.Start();
                _toast.ShowMessage(_targetDark ? "已切换为深色棱镜模式" : "已切换为浅色冰晶模式", 1.3);
            };

            _btnMin = new HeaderIconButton { Kind = HeaderIconKind.Minimize, Location = new Point(478, 12) };
            _btnMin.Click += (s, e) => WindowState = FormWindowState.Minimized;

            _btnClose = new HeaderIconButton { Kind = HeaderIconKind.Close, Location = new Point(512, 12) };
            _btnClose.Click += (s, e) => BeginSmoothClose(DialogResult.Cancel);

            // --- Top Optical Prism Hero Card ---
            _heroCard = new PrismHeroCard { Location = new Point(22, 68), Size = new Size(516, 154) };
            _heroCard.PreviewClicked += OnPreviewClick;

            // --- Quick Stretch Preset Chips Row ---
            _lblPresetTitle = new Label
            {
                Text = "热门 2K 拉伸速选",
                Font = new Font("Microsoft YaHei UI", 8.6f),
                Location = new Point(24, 236),
                Size = new Size(200, 18)
            };

            int chipX = 22;
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var chip = new PresetChip
                {
                    Location = new Point(chipX, 260),
                    Size = new Size(98, 32),
                    Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
                };
                chip.Click += (s, e) => OnPresetChipClick(_presetChips[idx]);
                _presetChips[i] = chip;
                chipX += 104;
            }

            _btnWriteNv = new PresetChip
            {
                Text = "+ 写入N卡",
                IsEmeraldAction = true,
                Location = new Point(chipX, 260),
                Size = new Size(100, 32),
                Font = new Font("Microsoft YaHei UI", 8.8f, FontStyle.Bold)
            };
            _btnWriteNv.Click += OnAddPresetsClick;

            // --- Two-Step Launch -> Exit Flow Card ---
            _cardFlow = new PrismCardPanel { Location = new Point(22, 308), Size = new Size(516, 110), DrawFlowNodes = true };

            _lblStep1 = new Label { Text = "启动游戏时", Font = new Font("Microsoft YaHei UI", 9.8f, FontStyle.Bold), Location = new Point(44, 20), Size = new Size(104, 22) };
            _cmbGameRes = new ModernDropdown { Location = new Point(220, 14), Size = new Size(184, 34), Font = new Font("Microsoft YaHei UI", 9.2f) };
            _cmbGameHz = new ModernDropdown { Location = new Point(412, 14), Size = new Size(86, 34), Font = new Font("Microsoft YaHei UI", 9.2f) };

            _lblStep2 = new Label { Text = "退出游戏后", Font = new Font("Microsoft YaHei UI", 9.8f), Location = new Point(44, 68), Size = new Size(104, 22) };
            _cmbDeskRes = new ModernDropdown { Location = new Point(220, 62), Size = new Size(184, 34), Font = new Font("Microsoft YaHei UI", 9.2f) };
            _cmbDeskHz = new ModernDropdown { Location = new Point(412, 62), Size = new Size(86, 34), Font = new Font("Microsoft YaHei UI", 9.2f) };

            _cardFlow.Controls.AddRange(new Control[] { _lblStep1, _cmbGameRes, _cmbGameHz, _lblStep2, _cmbDeskRes, _cmbDeskHz });

            // --- Compact Preferences Bar ---
            _cardPrefs = new PrismCardPanel { Location = new Point(22, 430), Size = new Size(516, 54), DrawPrefIcons = true };

            _lblAutoStart = new Label { Text = "开机自启", Location = new Point(40, 17), Size = new Size(64, 20) };
            _tglAutoStart = new PrismToggle { Location = new Point(108, 16) };
            _tglAutoStart.SetCheckedImmediate(currentAutoStart);

            _lblNotify = new Label { Text = "切换通知", Location = new Point(208, 17), Size = new Size(64, 20) };
            _tglNotify = new PrismToggle { Location = new Point(276, 16) };
            _tglNotify.SetCheckedImmediate(cfg != null ? cfg.ShowNotifications : true);

            _lnkGuide = new Label
            {
                Text = "防黑边指南 ↗",
                Cursor = Cursors.Hand,
                Font = new Font("Microsoft YaHei UI", 8.8f),
                Location = new Point(412, 17),
                Size = new Size(88, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            _lnkGuide.Click += OnHelpClick;

            _cardPrefs.Controls.AddRange(new Control[] { _lblAutoStart, _tglAutoStart, _lblNotify, _tglNotify, _lnkGuide });

            // --- Footer Bar ---
            _lnkRestore = new Label
            {
                Text = "还原默认",
                Cursor = Cursors.Hand,
                Font = new Font("Microsoft YaHei UI", 9f),
                Location = new Point(26, 526),
                Size = new Size(74, 24)
            };
            _lnkRestore.Click += OnRestorePresetsClick;

            _btnCancel = new PrismButton
            {
                Text = isFirstRun ? "暂不运行" : "取消",
                Location = new Point(322, 518),
                Size = new Size(86, 38),
                Font = new Font("Microsoft YaHei UI", 9.5f)
            };
            _btnCancel.Click += (s, e) => BeginSmoothClose(DialogResult.Cancel);

            _btnSave = new PrismButton
            {
                Text = "保存设置",
                IsPrimaryGradient = true,
                DrawSaveIcon = true,
                Location = new Point(416, 518),
                Size = new Size(122, 38),
                Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold)
            };
            _btnSave.Click += OnSaveClick;

            _toast = new ToastBanner { Location = new Point(120, 514), Size = new Size(320, 42), Font = new Font("Microsoft YaHei UI", 8.8f) };

            Controls.AddRange(new Control[]
            {
                _lblAppName, _statusBadge, _btnTheme, _btnMin, _btnClose,
                _heroCard, _lblPresetTitle, _presetChips[0], _presetChips[1], _presetChips[2], _presetChips[3], _btnWriteNv,
                _cardFlow, _cardPrefs, _lnkRestore, _btnCancel, _btnSave, _toast
            });

            WireCardHover(_cardFlow);
            WireCardHover(_cardPrefs);

            _cmbGameRes.SelectedIndexChanged += (s, e) => { FillRefreshRates(_cmbGameRes, _cmbGameHz, 0); if (!_isPopulating) SyncHeroAndChips(false); };
            _cmbGameHz.SelectedIndexChanged += (s, e) => { if (!_isPopulating) SyncHeroAndChips(false); };
            _cmbDeskRes.SelectedIndexChanged += (s, e) => { FillRefreshRates(_cmbDeskRes, _cmbDeskHz, 0); if (!_isPopulating) SyncHeroAndChips(false); };

            _openTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _openTimer.Tick += OnOpenCloseTick;

            _themeTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _themeTimer.Tick += OnThemeCrossfadeTick;

            ApplyThemeAll();
            PopulateResolutions(cfg != null ? cfg.GameResolution : null, cfg != null ? cfg.DesktopResolution : null);
        }

        private void OnHeaderMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) Gfx.DragWindow(Handle);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Y <= 56) Gfx.DragWindow(Handle);
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(_theme.WindowBg);

            // Top-left Prism logo
            Gfx.DrawPrismLogo(g, 22f, 14f, 26f);

            // Subtle header & footer dividers + outer glass frame
            using (var div = new Pen(_theme.HeaderDivider, 1f))
            {
                g.DrawLine(div, 1, 54, Width - 2, 54);
                g.DrawLine(div, 1, 502, Width - 2, 502);
            }
            using (var bdr = new Pen(_theme.WindowBorder, 1f))
                g.DrawRectangle(bdr, 0, 0, Width - 1, Height - 1);
        }

        private void WireCardHover(PrismCardPanel card)
        {
            EventHandler check = (s, e) => { if (!card.IsDisposed) card.SetHovered(card.ClientRectangle.Contains(card.PointToClient(Cursor.Position))); };
            card.MouseEnter += check; card.MouseLeave += check;
            foreach (Control c in card.Controls) { c.MouseEnter += check; c.MouseLeave += check; }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Gfx.ApplyWin11Corners(Handle);
            Gfx.timeBeginPeriod(1);
            _targetTop = Top;
            Top = _targetTop + 14;
            _openSw.Restart();
            _openTimer.Start();
            _statusBadge.StartPulse();
            _heroCard.StartAmbient();
        }

        private void BeginSmoothClose(DialogResult res)
        {
            if (_isClosingFade) return;
            _isClosingFade = true;
            _pendingResult = res;
            _openSw.Restart();
            _openTimer.Start();
        }

        private void OnOpenCloseTick(object sender, EventArgs e)
        {
            if (!_isClosingFade)
            {
                double t = Math.Min(1.0, _openSw.Elapsed.TotalSeconds / 0.20);
                double eased = 1.0 - Math.Pow(1.0 - t, 3.0);
                Opacity = eased;
                Top = _targetTop + (int)Math.Round((1.0 - eased) * 14.0);
                if (t >= 1.0) { Opacity = 1.0; Top = _targetTop; _openTimer.Stop(); }
            }
            else
            {
                double t = Math.Min(1.0, _openSw.Elapsed.TotalSeconds / 0.11);
                Opacity = Math.Max(0.0, 1.0 - t);
                if (t >= 1.0) { _openTimer.Stop(); DialogResult = _pendingResult; Close(); }
            }
        }

        private void OnThemeCrossfadeTick(object sender, EventArgs e)
        {
            double now = _themeSw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _themeLastSec));
            _themeLastSec = now;
            float target = _targetDark ? 1f : 0f;
            _themeAnim += (target - _themeAnim) * (1f - (float)Math.Exp(-14.0 * dt));
            if (Math.Abs(target - _themeAnim) < 0.006f) { _themeAnim = target; _themeTimer.Stop(); }
            _theme = PrismTheme.Lerp(_lightTheme, _darkTheme, _themeAnim);
            ApplyThemeAll();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _statusBadge.StopPulse();
            _heroCard.StopAmbient();
            if (_openTimer != null) { _openTimer.Stop(); _openTimer.Dispose(); }
            if (_themeTimer != null) { _themeTimer.Stop(); _themeTimer.Dispose(); }
            Gfx.timeEndPeriod(1);
            base.OnFormClosed(e);
        }

        private void ApplyThemeAll()
        {
            BackColor = _theme.WindowBg;
            _lblAppName.ForeColor = _theme.TextPrimary; _lblAppName.BackColor = _theme.WindowBg;
            _statusBadge.BackColor = _theme.WindowBg; _statusBadge.ApplyTheme(_theme);
            foreach (var b in new[] { _btnTheme, _btnMin, _btnClose }) { b.BackColor = _theme.WindowBg; b.ApplyTheme(_theme); }

            _heroCard.BackColor = _theme.WindowBg;
            _heroCard.ApplyTheme(_theme, _themeAnim);

            _lblPresetTitle.ForeColor = _theme.TextSecondary; _lblPresetTitle.BackColor = _theme.WindowBg;
            foreach (var c in _presetChips) { c.BackColor = _theme.WindowBg; c.ApplyTheme(_theme); }
            _btnWriteNv.BackColor = _theme.WindowBg; _btnWriteNv.ApplyTheme(_theme);

            foreach (var card in new[] { _cardFlow, _cardPrefs })
            {
                card.CardBackColor = _theme.CardBg;
                card.BorderColor = _theme.CardBorder;
                card.HoverBorderColor = _theme.CardBorderHover;
                card.AccentBlue = _theme.AccentBlue;
                card.MutedNode = _theme.TextMuted;
                card.IconColor = _theme.TextSecondary;
                card.Invalidate();
            }

            _lblStep1.ForeColor = _theme.TextPrimary; _lblStep1.BackColor = _theme.CardBg;
            _lblStep2.ForeColor = _theme.TextSecondary; _lblStep2.BackColor = _theme.CardBg;
            foreach (var cmb in new[] { _cmbGameRes, _cmbGameHz, _cmbDeskRes, _cmbDeskHz }) { cmb.BackColor = _theme.CardBg; cmb.ApplyTheme(_theme); }

            _lblAutoStart.ForeColor = _theme.TextPrimary; _lblAutoStart.BackColor = _theme.CardBg;
            _lblNotify.ForeColor = _theme.TextPrimary; _lblNotify.BackColor = _theme.CardBg;
            _tglAutoStart.BackColor = _theme.CardBg; _tglAutoStart.ApplyTheme(_theme);
            _tglNotify.BackColor = _theme.CardBg; _tglNotify.ApplyTheme(_theme);
            _lnkGuide.ForeColor = _theme.AccentBlue; _lnkGuide.BackColor = _theme.CardBg;

            bool hasBackup = File.Exists(NvidiaModesManager.GetBackupPath(_appDir));
            _lnkRestore.ForeColor = hasBackup ? _theme.TextSecondary : _theme.TextMuted;
            _lnkRestore.BackColor = _theme.WindowBg;

            _btnCancel.BackColor = _theme.WindowBg; _btnCancel.ApplyTheme(_theme);
            _btnSave.BackColor = _theme.WindowBg; _btnSave.ApplyTheme(_theme);
            _toast.BackColor = _theme.WindowBg; _toast.ApplyTheme(_theme);
            Invalidate();
        }

        private void PopulateResolutions(ResolutionConfig preferGame, ResolutionConfig preferDesktop)
        {
            _isPopulating = true;
            try
            {
                _options = DisplayHelper.GetGroupedOptions();
                _is2KMonitor = DisplayHelper.Is2KOrHigherMonitor(_options);
                var cur = DisplayHelper.GetCurrentMode();

                _lblPresetTitle.Text = _is2KMonitor ? "热门 2K 拉伸速选" : "热门 1080p 拉伸速选";
                string[] presets = _is2KMonitor ? NvidiaModesManager.Presets2K : NvidiaModesManager.Presets1080P;
                for (int i = 0; i < 4; i++)
                {
                    var parts = presets[i].Split('x');
                    uint pw = uint.Parse(parts[0]), ph = uint.Parse(parts[1]);
                    _presetChips[i].ResWidth = pw;
                    _presetChips[i].ResHeight = ph;
                    _presetChips[i].Text = pw + "×" + ph;
                    _presetChips[i].IsInstalled = _options.Any(o => o.Width == pw && o.Height == ph);
                }

                _cmbGameRes.ClearItems(); _cmbDeskRes.ClearItems();
                foreach (var opt in _options) { _cmbGameRes.AddItem(opt); _cmbDeskRes.AddItem(opt); }

                uint deskW = (preferDesktop != null && preferDesktop.Width > 0) ? preferDesktop.Width : cur.dmPelsWidth;
                uint deskH = (preferDesktop != null && preferDesktop.Height > 0) ? preferDesktop.Height : cur.dmPelsHeight;
                uint deskHz = (preferDesktop != null && preferDesktop.RefreshRate > 0) ? preferDesktop.RefreshRate : cur.dmDisplayFrequency;
                SelectRes(_cmbDeskRes, _cmbDeskHz, deskW, deskH, deskHz);

                if (preferGame != null && preferGame.Width > 0)
                    SelectRes(_cmbGameRes, _cmbGameHz, preferGame.Width, preferGame.Height, preferGame.RefreshRate);
                else
                {
                    var def = _options.FirstOrDefault(o => o.Width == (_is2KMonitor ? 2304u : 1728u) && o.Height == (_is2KMonitor ? 1440u : 1080u));
                    if (def != null) SelectRes(_cmbGameRes, _cmbGameHz, def.Width, def.Height, def.RefreshRates[0]);
                    else SelectRes(_cmbGameRes, _cmbGameHz, cur.dmPelsWidth, cur.dmPelsHeight, cur.dmDisplayFrequency);
                }
            }
            finally { _isPopulating = false; }
            SyncHeroAndChips(true);
        }

        private void SyncHeroAndChips(bool immediate)
        {
            var g = GetSelected(_cmbGameRes, _cmbGameHz);
            var d = GetSelected(_cmbDeskRes, _cmbDeskHz);
            if (g != null && d != null)
            {
                _heroCard.SetResolutionInfo(g.Width, g.Height, g.RefreshRate, d.Width, d.Height, immediate);
                for (int i = 0; i < 4; i++)
                {
                    bool act = _presetChips[i].ResWidth == g.Width && _presetChips[i].ResHeight == g.Height;
                    if (immediate) _presetChips[i].SetActiveImmediate(act);
                    else _presetChips[i].IsActive = act;
                }
            }
        }

        private void OnPresetChipClick(PresetChip chip)
        {
            if (!chip.IsInstalled)
            {
                _toast.ShowMessage("系统暂未添加 " + chip.Text + "，点击右侧【+ 写入N卡】即可一键添加", 2.4);
                return;
            }
            _isPopulating = true;
            SelectRes(_cmbGameRes, _cmbGameHz, chip.ResWidth, chip.ResHeight, 0);
            _isPopulating = false;
            SyncHeroAndChips(false);
        }

        private void SelectRes(ModernDropdown cmbRes, ModernDropdown cmbHz, uint w, uint h, uint hz)
        {
            int idx = _options.FindIndex(o => o.Width == w && o.Height == h);
            if (idx < 0 && _options.Count > 0) idx = 0;
            if (idx >= 0) { cmbRes.SelectedIndex = idx; FillRefreshRates(cmbRes, cmbHz, hz); }
        }

        private void FillRefreshRates(ModernDropdown cmbRes, ModernDropdown cmbHz, uint preferHz)
        {
            cmbHz.ClearItems();
            var opt = cmbRes.SelectedItem as ResolutionOption;
            if (opt == null) return;
            foreach (uint rate in opt.RefreshRates) cmbHz.AddItem(rate + " Hz");
            if (cmbHz.Items.Count > 0)
            {
                int idx = preferHz > 0 ? opt.RefreshRates.IndexOf(preferHz) : 0;
                cmbHz.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private static ResolutionConfig GetSelected(ModernDropdown cmbRes, ModernDropdown cmbHz)
        {
            var opt = cmbRes.SelectedItem as ResolutionOption;
            if (opt == null) return null;
            uint hz = opt.RefreshRates.Count > 0 ? opt.RefreshRates[0] : 0;
            if (cmbHz.SelectedIndex >= 0 && cmbHz.SelectedIndex < opt.RefreshRates.Count) hz = opt.RefreshRates[cmbHz.SelectedIndex];
            return new ResolutionConfig { Width = opt.Width, Height = opt.Height, RefreshRate = hz };
        }

        private void OnAddPresetsClick(object sender, EventArgs e)
        {
            if (_presetChips.All(c => c.IsInstalled))
            {
                _toast.ShowMessage("已支持全部预设拉伸分辨率，直接点选胶囊即可", 2.2);
                return;
            }
            if (!NvidiaModesManager.HasNvidiaAdapter()) { _toast.ShowMessage("未检测到 NVIDIA 显卡驱动", 2.2); return; }

            if (MessageBox.Show("即将把常用拉伸分辨率一键写入 NVIDIA 驱动，期间会弹出管理员确认并刷新显卡约 2 秒（自动备份，可随时还原）。是否继续？",
                "写入 NVIDIA 拉伸分辨率", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (RunElevated(_is2KMonitor ? "--install-nv-2k" : "--install-nv-1080"))
            {
                Thread.Sleep(1200);
                PopulateResolutions(new ResolutionConfig { Width = _is2KMonitor ? 2304u : 1728u, Height = _is2KMonitor ? 1440u : 1080u }, GetSelected(_cmbDeskRes, _cmbDeskHz));
                ApplyThemeAll();
                _toast.ShowMessage("已成功写入并刷新分辨率列表", 2.2);
            }
        }

        private void OnRestorePresetsClick(object sender, EventArgs e)
        {
            if (!File.Exists(NvidiaModesManager.GetBackupPath(_appDir))) { _toast.ShowMessage("当前没有可还原的驱动备份", 2.0); return; }
            if (MessageBox.Show("即将还原一键写入前的 NVIDIA 原始分辨率列表，是否继续？", "还原默认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (RunElevated("--restore-nv"))
            {
                Thread.Sleep(1200);
                PopulateResolutions(GetSelected(_cmbGameRes, _cmbGameHz), GetSelected(_cmbDeskRes, _cmbDeskHz));
                ApplyThemeAll();
                _toast.ShowMessage("已还原默认分辨率表", 2.2);
            }
        }

        private bool RunElevated(string arg)
        {
            try
            {
                var psi = new ProcessStartInfo { FileName = _exePath, Arguments = arg, WorkingDirectory = _appDir, UseShellExecute = true, Verb = "runas" };
                using (var p = Process.Start(psi)) { if (p != null) { p.WaitForExit(); return p.ExitCode == 0; } }
            }
            catch (Win32Exception ex) { _toast.ShowMessage(ex.NativeErrorCode == 1223 ? "已取消管理员授权" : "授权失败", 2.0); }
            catch (Exception ex) { _toast.ShowMessage("执行失败：" + ex.Message, 2.2); }
            return false;
        }

        private void OnPreviewClick(object sender, EventArgs e)
        {
            var target = GetSelected(_cmbGameRes, _cmbGameHz);
            if (target == null) return;
            var before = DisplayHelper.GetCurrentMode();
            string detail;
            if (DisplayHelper.SetResolution(target.Width, target.Height, target.RefreshRate, out detail) != 0) { _toast.ShowMessage(detail, 2.4); return; }
            using (var dlg = new PreviewDialog(target.Width, target.Height, target.RefreshRate, _theme)) dlg.ShowDialog(this);
            string r; DisplayHelper.SetResolution(before.dmPelsWidth, before.dmPelsHeight, before.dmDisplayFrequency, out r);
            _toast.ShowMessage("已恢复原桌面分辨率", 1.8);
        }

        private void OnHelpClick(object sender, EventArgs e)
        {
            string msg = "若切拉伸分辨率后左右有黑边，请在 NVIDIA 控制面板设置一次：\n\n" +
                "1. 打开【NVIDIA 控制面板】→【调整桌面尺寸和位置】\n" +
                "2. 缩放模式选【全屏】，执行缩放选【GPU】并勾选覆盖游戏设置\n" +
                "3. 点击右下角【应用】即可！\n\n是否现在为你打开 NVIDIA 控制面板？";
            if (MessageBox.Show(msg, "全屏拉伸防黑边指南", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                try { Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = @"shell:AppsFolder\NVIDIACorp.NVIDIAControlPanel_56jybvy8sckqj!NVIDIACorp.NVIDIAControlPanel", UseShellExecute = true }); }
                catch { try { Process.Start("nvcplui.exe"); } catch { _toast.ShowMessage("请在桌面右键打开 NVIDIA 控制面板", 2.2); } }
            }
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            SelectedGameResolution = GetSelected(_cmbGameRes, _cmbGameHz);
            SelectedDesktopResolution = GetSelected(_cmbDeskRes, _cmbDeskHz);
            if (SelectedGameResolution == null || SelectedDesktopResolution == null) { _toast.ShowMessage("请先选择有效的分辨率", 2.0); return; }
            AutoStartEnabled = _tglAutoStart.Checked;
            NotificationsEnabled = _tglNotify.Checked;
            BeginSmoothClose(DialogResult.OK);
        }
    }

    public class PrismTrayContext : ApplicationContext
    {
        private readonly string _appDir, _exePath, _configPath, _logPath, _startupShortcutPath;
        private AppConfig _config;
        private NotifyIcon _notifyIcon;
        private ToolStripMenuItem _menuStatus, _menuToGame, _menuToDesktop, _menuAutoMonitor, _menuAutoStart;
        private System.Windows.Forms.Timer _timer;
        private PrismSettingsForm _openForm;
        private Icon _iconIdle, _iconGame, _iconPaused;

        private bool _monitoringEnabled = true;
        private bool _isInGameMode = false;
        private bool _hasSeenGameWindow = false;
        private DateTime? _windowClosedAt = null;
        private DateTime? _gameExitDetectedAt = null;
        private readonly HashSet<int> _shuttingDownPids = new HashSet<int>();
        public bool Initialized { get; private set; }

        public PrismTrayContext()
        {
            _exePath = Assembly.GetExecutingAssembly().Location;
            _appDir = Path.GetDirectoryName(_exePath);
            _configPath = Path.Combine(_appDir, "config.json");
            _logPath = Path.Combine(_appDir, "switcher.log");

            string startupDir = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            if (string.IsNullOrWhiteSpace(startupDir))
            {
                string ad = Environment.GetEnvironmentVariable("APPDATA");
                if (!string.IsNullOrWhiteSpace(ad)) startupDir = Path.Combine(ad, @"Microsoft\Windows\Start Menu\Programs\Startup");
            }
            _startupShortcutPath = string.IsNullOrWhiteSpace(startupDir) ? "" : Path.Combine(startupDir, "DeltaForceResSwitcher.lnk");

            bool needFirstSetup = !TryLoadConfig(out _config);
            if (needFirstSetup)
            {
                _config = CreateDefaultConfig();
                bool hasWin;
                bool runningNow = GetGameProcessState(out hasWin).Count > 0;
                using (var form = new PrismSettingsForm(_config, true, IsAutoStartEnabled(), _appDir, _exePath,
                    runningNow ? "运行中" : "监控中", Color.FromArgb(62, 207, 142)))
                {
                    if (form.ShowDialog() != DialogResult.OK) return;
                    ApplySettingsFromForm(form);
                }
            }

            _iconIdle = CreateTrayIcon(Color.FromArgb(88, 124, 255));
            _iconGame = CreateTrayIcon(Color.FromArgb(52, 199, 132));
            _iconPaused = CreateTrayIcon(Color.FromArgb(120, 128, 144));

            InitTray();
            WriteLog("========== 三角洲分辨率切换已启动 ==========");

            bool initHasWin;
            if (GetGameProcessState(out initHasWin).Count > 0)
            {
                _isInGameMode = true;
                _hasSeenGameWindow = initHasWin;
                ApplyResolution(_config.GameResolution, "启动时检测");
            }
            UpdateUiState();

            _timer = new System.Windows.Forms.Timer { Interval = Math.Max(200, _config.PollIntervalMs) };
            _timer.Tick += OnTimerTick;
            _timer.Start();

            ShowTip("三角洲分辨率切换", string.Format("已在后台监控，双击托盘图标可随时打开棱镜界面（{0}×{1}）。",
                _config.GameResolution.Width, _config.GameResolution.Height), ToolTipIcon.Info);
            Initialized = true;
        }

        private static AppConfig CreateDefaultConfig()
        {
            var cur = DisplayHelper.GetCurrentMode();
            return new AppConfig
            {
                Configured = false, DarkTheme = true,
                ProcessNames = new List<string> { "DeltaForceClient-Win64-Shipping" },
                GameResolution = new ResolutionConfig { Width = 0, Height = 0, RefreshRate = 0 },
                DesktopResolution = new ResolutionConfig { Width = cur.dmPelsWidth, Height = cur.dmPelsHeight, RefreshRate = cur.dmDisplayFrequency },
                PollIntervalMs = 500, ExitConfirmSeconds = 0, ShowNotifications = true
            };
        }

        private bool TryLoadConfig(out AppConfig cfg)
        {
            cfg = null;
            if (!File.Exists(_configPath)) return false;
            try
            {
                var p = new JavaScriptSerializer().Deserialize<AppConfig>(File.ReadAllText(_configPath, Encoding.UTF8));
                if (p == null || p.GameResolution == null || p.DesktopResolution == null || p.GameResolution.Width == 0 || p.DesktopResolution.Width == 0) return false;
                if (p.ProcessNames == null || p.ProcessNames.Count == 0) p.ProcessNames = new List<string> { "DeltaForceClient-Win64-Shipping" };
                if (p.PollIntervalMs < 200) p.PollIntervalMs = 500;
                if (p.ExitConfirmSeconds < 0) p.ExitConfirmSeconds = 0;
                p.Configured = true; cfg = p; return true;
            }
            catch { return false; }
        }

        private void SaveConfig()
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"Configured\": true,");
            sb.AppendLine("  \"DarkTheme\": " + (_config.DarkTheme ? "true" : "false") + ",");
            sb.AppendLine("  \"ProcessNames\": [");
            for (int i = 0; i < _config.ProcessNames.Count; i++)
                sb.AppendLine("    \"" + _config.ProcessNames[i] + "\"" + (i < _config.ProcessNames.Count - 1 ? "," : ""));
            sb.AppendLine("  ],");
            sb.AppendLine("  \"GameResolution\": { \"Width\": " + _config.GameResolution.Width + ", \"Height\": " + _config.GameResolution.Height + ", \"RefreshRate\": " + _config.GameResolution.RefreshRate + " },");
            sb.AppendLine("  \"DesktopResolution\": { \"Width\": " + _config.DesktopResolution.Width + ", \"Height\": " + _config.DesktopResolution.Height + ", \"RefreshRate\": " + _config.DesktopResolution.RefreshRate + " },");
            sb.AppendLine("  \"PollIntervalMs\": " + _config.PollIntervalMs + ",");
            sb.AppendLine("  \"ExitConfirmSeconds\": " + _config.ExitConfirmSeconds + ",");
            sb.AppendLine("  \"ShowNotifications\": " + (_config.ShowNotifications ? "true" : "false"));
            sb.AppendLine("}");
            File.WriteAllText(_configPath, sb.ToString(), new UTF8Encoding(false));
        }

        private void ApplySettingsFromForm(PrismSettingsForm form)
        {
            _config.Configured = true;
            _config.DarkTheme = form.DarkThemeEnabled;
            _config.GameResolution = form.SelectedGameResolution;
            _config.DesktopResolution = form.SelectedDesktopResolution;
            _config.ShowNotifications = form.NotificationsEnabled;
            SaveConfig();
            try { SetAutoStart(form.AutoStartEnabled); } catch { }
        }

        private void OpenSettingsWindow()
        {
            if (_openForm != null && !_openForm.IsDisposed) { _openForm.Activate(); return; }
            string st = !_monitoringEnabled ? "已暂停" : (_isInGameMode ? "运行中" : "监控中");
            Color dc = !_monitoringEnabled ? Color.FromArgb(140, 148, 164) : (_isInGameMode ? Color.FromArgb(62, 207, 142) : Color.FromArgb(62, 207, 142));
            using (var form = new PrismSettingsForm(_config, false, IsAutoStartEnabled(), _appDir, _exePath, st, dc))
            {
                _openForm = form;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    ApplySettingsFromForm(form);
                    UpdateMenuLabels();
                    _menuAutoStart.Checked = IsAutoStartEnabled();
                    if (_isInGameMode && _monitoringEnabled) ApplyResolution(_config.GameResolution, "设置更新-游戏运行中");
                    UpdateUiState();
                    ShowTip("设置已保存", string.Format("下次启动三角洲将自动切换为 {0}×{1} @ {2}Hz。",
                        _config.GameResolution.Width, _config.GameResolution.Height, _config.GameResolution.RefreshRate), ToolTipIcon.Info);
                }
                _openForm = null;
            }
        }

        private bool IsAutoStartEnabled() { return !string.IsNullOrEmpty(_startupShortcutPath) && File.Exists(_startupShortcutPath); }

        private void InitTray()
        {
            var menu = new ContextMenuStrip();
            _menuStatus = new ToolStripMenuItem("状态：监控中") { Enabled = false };
            var mSet = new ToolStripMenuItem("打开设置界面...");
            mSet.Font = new Font(mSet.Font, FontStyle.Bold);
            mSet.Click += (s, e) => OpenSettingsWindow();

            _menuToGame = new ToolStripMenuItem(); _menuToDesktop = new ToolStripMenuItem();
            UpdateMenuLabels();
            _menuToGame.Click += (s, e) => { ApplyResolution(_config.GameResolution, "手动切换-游戏"); UpdateUiState(); };
            _menuToDesktop.Click += (s, e) => { ApplyResolution(_config.DesktopResolution, "手动切换-桌面"); UpdateUiState(); };

            _menuAutoMonitor = new ToolStripMenuItem("启用自动监控") { Checked = true };
            _menuAutoMonitor.Click += (s, e) => { _monitoringEnabled = !_monitoringEnabled; _menuAutoMonitor.Checked = _monitoringEnabled; UpdateUiState(); };

            _menuAutoStart = new ToolStripMenuItem("开机自动启动") { Checked = IsAutoStartEnabled() };
            _menuAutoStart.Click += (s, e) => { bool en = !_menuAutoStart.Checked; try { SetAutoStart(en); _menuAutoStart.Checked = en; } catch { } };

            var mLog = new ToolStripMenuItem("查看运行日志");
            mLog.Click += (s, e) => { if (!File.Exists(_logPath)) File.WriteAllText(_logPath, "", Encoding.UTF8); Process.Start("notepad.exe", "\"" + _logPath + "\""); };

            var mExit = new ToolStripMenuItem("退出程序");
            mExit.Click += (s, e) => ExitThread();

            menu.Items.AddRange(new ToolStripItem[]
            {
                _menuStatus, new ToolStripSeparator(), mSet, new ToolStripSeparator(),
                _menuToGame, _menuToDesktop, new ToolStripSeparator(),
                _menuAutoMonitor, _menuAutoStart, new ToolStripSeparator(),
                mLog, new ToolStripSeparator(), mExit
            });

            _notifyIcon = new NotifyIcon { Icon = _iconIdle, Text = "三角洲分辨率切换", ContextMenuStrip = menu, Visible = true };
            _notifyIcon.DoubleClick += (s, e) => OpenSettingsWindow();
        }

        private void UpdateMenuLabels()
        {
            _menuToGame.Text = string.Format("立即切换游戏分辨率 ({0}×{1} @ {2}Hz)", _config.GameResolution.Width, _config.GameResolution.Height, _config.GameResolution.RefreshRate);
            _menuToDesktop.Text = string.Format("立即恢复桌面分辨率 ({0}×{1} @ {2}Hz)", _config.DesktopResolution.Width, _config.DesktopResolution.Height, _config.DesktopResolution.RefreshRate);
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (!_monitoringEnabled) return;
            bool hasWin;
            var currentPids = GetGameProcessState(out hasWin);
            if (_shuttingDownPids.Count > 0) _shuttingDownPids.RemoveWhere(pid => !currentPids.Contains(pid));

            var activePids = new HashSet<int>();
            foreach (int pid in currentPids) if (!_shuttingDownPids.Contains(pid)) activePids.Add(pid);

            if (activePids.Count > 0)
            {
                _gameExitDetectedAt = null;
                if (!_isInGameMode)
                {
                    _isInGameMode = true; _hasSeenGameWindow = hasWin; _windowClosedAt = null;
                    WriteLog("检测到三角洲行动已启动，切换游戏分辨率");
                    ApplyResolution(_config.GameResolution, "游戏启动");
                    UpdateUiState();
                }
                else if (hasWin) { _hasSeenGameWindow = true; _windowClosedAt = null; }
                else if (_hasSeenGameWindow)
                {
                    if (_windowClosedAt == null) _windowClosedAt = DateTime.UtcNow;
                    else if ((DateTime.UtcNow - _windowClosedAt.Value).TotalSeconds >= 0.8)
                    {
                        foreach (int pid in activePids) _shuttingDownPids.Add(pid);
                        _isInGameMode = false; _hasSeenGameWindow = false; _windowClosedAt = null;
                        WriteLog("检测到三角洲窗口已关闭，立即恢复桌面分辨率");
                        ApplyResolution(_config.DesktopResolution, "游戏窗口关闭");
                        UpdateUiState();
                    }
                }
            }
            else if (_isInGameMode)
            {
                _windowClosedAt = null;
                if (_config.ExitConfirmSeconds <= 0.0 ||
                    (_gameExitDetectedAt != null && (DateTime.UtcNow - _gameExitDetectedAt.Value).TotalSeconds >= _config.ExitConfirmSeconds))
                {
                    _isInGameMode = false; _hasSeenGameWindow = false; _gameExitDetectedAt = null;
                    WriteLog("检测到三角洲行动已退出，立即恢复桌面分辨率");
                    ApplyResolution(_config.DesktopResolution, "游戏退出");
                    UpdateUiState();
                }
                else if (_gameExitDetectedAt == null) _gameExitDetectedAt = DateTime.UtcNow;
            }
        }

        private HashSet<int> GetGameProcessState(out bool anyHasMainWindow)
        {
            anyHasMainWindow = false;
            var pids = new HashSet<int>();
            foreach (string raw in _config.ProcessNames)
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;
                string name = raw.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? raw.Substring(0, raw.Length - 4) : raw;
                foreach (var p in Process.GetProcessesByName(name))
                {
                    try { pids.Add(p.Id); if (!anyHasMainWindow && p.MainWindowHandle != IntPtr.Zero) anyHasMainWindow = true; }
                    catch { }
                    finally { p.Dispose(); }
                }
            }
            return pids;
        }

        private void ApplyResolution(ResolutionConfig target, string reason)
        {
            string detail;
            int ret = DisplayHelper.SetResolution(target.Width, target.Height, target.RefreshRate, out detail);
            WriteLog("[" + reason + "] " + detail);
            ShowTip(ret == 0 ? "三角洲分辨率切换" : "分辨率切换失败", detail, ret == 0 ? ToolTipIcon.Info : ToolTipIcon.Warning);
        }

        private void UpdateUiState()
        {
            var cur = DisplayHelper.GetCurrentMode();
            string res = string.Format("{0}×{1}@{2}Hz", cur.dmPelsWidth, cur.dmPelsHeight, cur.dmDisplayFrequency);
            _notifyIcon.Icon = !_monitoringEnabled ? _iconPaused : (_isInGameMode ? _iconGame : _iconIdle);
            string tip = !_monitoringEnabled ? "三角洲分辨率切换 · 已暂停 (" + res + ")" : (_isInGameMode ? "三角洲分辨率切换 · 游戏中 (" + res + ")" : "三角洲分辨率切换 · 监控中 (" + res + ")");
            _notifyIcon.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
            _menuStatus.Text = "状态：" + tip;
        }

        private void ShowTip(string title, string text, ToolTipIcon icon)
        {
            if (_config != null && _config.ShowNotifications && _notifyIcon != null) _notifyIcon.ShowBalloonTip(2500, title, text, icon);
        }

        private void SetAutoStart(bool enable)
        {
            if (string.IsNullOrEmpty(_startupShortcutPath)) return;
            if (enable)
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object sh = Activator.CreateInstance(t);
                try
                {
                    object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { _startupShortcutPath });
                    Type st = sc.GetType();
                    st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { _exePath });
                    st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { _appDir });
                    st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
                    Marshal.FinalReleaseComObject(sc);
                }
                finally { Marshal.FinalReleaseComObject(sh); }
            }
            else if (File.Exists(_startupShortcutPath)) File.Delete(_startupShortcutPath);
        }

        private void WriteLog(string msg)
        {
            try { File.AppendAllText(_logPath, string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}{2}", DateTime.Now, msg, Environment.NewLine), Encoding.UTF8); }
            catch { }
        }

        private static Icon CreateTrayIcon(Color accent)
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var b = new LinearGradientBrush(new Rectangle(2, 2, 28, 28), accent, Color.FromArgb(124, 92, 255), 45f))
                    g.FillEllipse(b, 2, 2, 28, 28);
                using (var p = new Pen(Color.White, 2f))
                    g.DrawPolygon(p, new[] { new PointF(16, 7), new PointF(8, 23), new PointF(24, 23) });
                IntPtr h = bmp.GetHicon();
                try { return (Icon)Icon.FromHandle(h).Clone(); } finally { DisplayHelper.DestroyIcon(h); }
            }
        }

        protected override void ExitThreadCore()
        {
            if (_timer != null) { _timer.Stop(); _timer.Dispose(); }
            if (_notifyIcon != null) { _notifyIcon.Visible = false; _notifyIcon.Dispose(); }
            if (_iconIdle != null) _iconIdle.Dispose();
            if (_iconGame != null) _iconGame.Dispose();
            if (_iconPaused != null) _iconPaused.Dispose();
            base.ExitThreadCore();
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            DisplayHelper.SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string exePath = Assembly.GetExecutingAssembly().Location;
            string appDir = Path.GetDirectoryName(exePath);

            if (args != null && args.Length > 0)
            {
                string cmd = args[0].ToLowerInvariant();
                if (cmd == "--install-nv-2k" || cmd == "--install-nv-1080")
                {
                    string msg;
                    int code = NvidiaModesManager.InstallPresetsElevated(appDir, cmd == "--install-nv-2k", out msg);
                    MessageBox.Show(msg, code == 0 ? "写入完成" : "写入失败", MessageBoxButtons.OK, code == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    return code;
                }
                if (cmd == "--restore-nv")
                {
                    string msg;
                    int code = NvidiaModesManager.RestoreBackupElevated(appDir, out msg);
                    MessageBox.Show(msg, code == 0 ? "还原完成" : "还原失败", MessageBoxButtons.OK, code == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    return code;
                }
            }

            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\DeltaForceResSwitcher_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show("三角洲分辨率切换已在后台运行。\n请双击右下角托盘图标打开设置窗口。",
                        "三角洲分辨率切换", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return 0;
                }

                try
                {
                    var ctx = new PrismTrayContext();
                    if (ctx.Initialized) Application.Run(ctx);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("启动失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 1;
                }
            }
            return 0;
        }
    }
}
