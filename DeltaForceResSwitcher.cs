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
using System.Security.Principal;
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

        public override string ToString()
        {
            return Label;
        }
    }

    public class UiTheme
    {
        public bool IsDark;
        public Color WindowBg;
        public Color CardBg;
        public Color CardBorder;
        public Color TextPrimary;
        public Color TextSecondary;
        public Color InputBg;
        public Color InputBorder;
        public Color Accent;
        public Color AccentHover;
        public Color AccentPress;
        public Color AccentText;
        public Color SuccessBg;
        public Color SuccessHover;
        public Color SuccessPress;
        public Color SuccessBorder;
        public Color SuccessText;
        public Color SecondaryBg;
        public Color SecondaryHover;
        public Color SecondaryPress;
        public Color SecondaryBorder;
        public Color SecondaryText;
        public Color ToggleOff;
        public Color ToggleKnob;
        public Color PreviewTrackBg;
        public Color PreviewNativeBorder;
        public Color DropdownSelectBg;

        public static UiTheme Light()
        {
            return new UiTheme
            {
                IsDark = false,
                WindowBg = Color.FromArgb(243, 245, 248),
                CardBg = Color.FromArgb(255, 255, 255),
                CardBorder = Color.FromArgb(226, 230, 236),
                TextPrimary = Color.FromArgb(26, 29, 33),
                TextSecondary = Color.FromArgb(102, 112, 128),
                InputBg = Color.FromArgb(255, 255, 255),
                InputBorder = Color.FromArgb(208, 215, 224),
                Accent = Color.FromArgb(0, 103, 192),
                AccentHover = Color.FromArgb(0, 90, 168),
                AccentPress = Color.FromArgb(0, 76, 142),
                AccentText = Color.White,
                SuccessBg = Color.FromArgb(234, 246, 237),
                SuccessHover = Color.FromArgb(219, 239, 224),
                SuccessPress = Color.FromArgb(201, 230, 208),
                SuccessBorder = Color.FromArgb(165, 214, 177),
                SuccessText = Color.FromArgb(24, 96, 42),
                SecondaryBg = Color.FromArgb(248, 249, 251),
                SecondaryHover = Color.FromArgb(237, 241, 246),
                SecondaryPress = Color.FromArgb(225, 231, 239),
                SecondaryBorder = Color.FromArgb(213, 219, 227),
                SecondaryText = Color.FromArgb(35, 40, 48),
                ToggleOff = Color.FromArgb(199, 207, 218),
                ToggleKnob = Color.White,
                PreviewTrackBg = Color.FromArgb(241, 244, 249),
                PreviewNativeBorder = Color.FromArgb(182, 192, 206),
                DropdownSelectBg = Color.FromArgb(232, 243, 254)
            };
        }

        public static UiTheme Dark()
        {
            return new UiTheme
            {
                IsDark = true,
                WindowBg = Color.FromArgb(24, 26, 31),
                CardBg = Color.FromArgb(34, 37, 44),
                CardBorder = Color.FromArgb(51, 56, 67),
                TextPrimary = Color.FromArgb(240, 242, 245),
                TextSecondary = Color.FromArgb(152, 162, 179),
                InputBg = Color.FromArgb(42, 46, 55),
                InputBorder = Color.FromArgb(66, 73, 87),
                Accent = Color.FromArgb(76, 194, 255),
                AccentHover = Color.FromArgb(100, 205, 255),
                AccentPress = Color.FromArgb(52, 177, 240),
                AccentText = Color.FromArgb(16, 20, 26),
                SuccessBg = Color.FromArgb(27, 48, 36),
                SuccessHover = Color.FromArgb(35, 62, 46),
                SuccessPress = Color.FromArgb(42, 74, 55),
                SuccessBorder = Color.FromArgb(52, 98, 69),
                SuccessText = Color.FromArgb(134, 217, 152),
                SecondaryBg = Color.FromArgb(43, 47, 56),
                SecondaryHover = Color.FromArgb(54, 59, 71),
                SecondaryPress = Color.FromArgb(64, 70, 84),
                SecondaryBorder = Color.FromArgb(68, 75, 89),
                SecondaryText = Color.FromArgb(228, 231, 236),
                ToggleOff = Color.FromArgb(70, 76, 90),
                ToggleKnob = Color.White,
                PreviewTrackBg = Color.FromArgb(28, 31, 38),
                PreviewNativeBorder = Color.FromArgb(88, 96, 114),
                DropdownSelectBg = Color.FromArgb(45, 76, 102)
            };
        }
    }

    public static class UiEffects
    {
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint uPeriod);

        [DllImport("winmm.dll")]
        public static extern uint timeEndPeriod(uint uPeriod);

        public static void ApplyWindowChrome(IntPtr handle, bool isDark)
        {
            if (handle == IntPtr.Zero) return;
            try
            {
                int darkVal = isDark ? 1 : 0;
                if (DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkVal, sizeof(int)) != 0)
                {
                    DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref darkVal, sizeof(int));
                }
                int corner = DWMWCP_ROUND;
                DwmSetWindowAttribute(handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));
            }
            catch { }
        }

        public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color LerpColor(Color a, Color b, float t)
        {
            if (t <= 0f) return a;
            if (t >= 1f) return b;
            int r = (int)Math.Round(a.R + (b.R - a.R) * t);
            int g = (int)Math.Round(a.G + (b.G - a.G) * t);
            int bl = (int)Math.Round(a.B + (b.B - a.B) * t);
            int al = (int)Math.Round(a.A + (b.A - a.A) * t);
            return Color.FromArgb(al, r, g, bl);
        }
    }

    public class RoundedCardPanel : Panel
    {
        public Color CardBackColor { get; set; }
        public Color BorderColor { get; set; }
        public int CornerRadius { get; set; }

        public RoundedCardPanel()
        {
            CornerRadius = 10;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = UiEffects.CreateRoundedRect(rect, CornerRadius))
            using (var brush = new SolidBrush(CardBackColor))
            using (var pen = new Pen(BorderColor, 1f))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    public enum ButtonVariant { Primary, Success, Secondary }

    public class SmoothButton : Control
    {
        public ButtonVariant Variant { get; set; }
        public int CornerRadius { get; set; }
        public DialogResult DialogResult { get; set; }

        private UiTheme _theme = UiTheme.Light();
        private bool _hover;
        private bool _pressed;
        private float _hoverAnim;
        private float _pressAnim;
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public SmoothButton()
        {
            Variant = ButtonVariant.Secondary;
            CornerRadius = 7;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnAnimTick;
        }

        public void ApplyTheme(UiTheme theme)
        {
            _theme = theme;
            Invalidate();
        }

        private void StartAnim()
        {
            if (!_animTimer.Enabled)
            {
                _sw.Restart();
                _lastSec = 0;
                _animTimer.Start();
            }
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;

            float targetH = (_hover && Enabled) ? 1f : 0f;
            float targetP = (_pressed && Enabled) ? 1f : 0f;
            float factor = 1f - (float)Math.Exp(-18.0 * dt);

            _hoverAnim += (targetH - _hoverAnim) * factor;
            _pressAnim += (targetP - _pressAnim) * factor;

            if (Math.Abs(targetH - _hoverAnim) < 0.005f && Math.Abs(targetP - _pressAnim) < 0.005f)
            {
                _hoverAnim = targetH;
                _pressAnim = targetP;
                _animTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; StartAnim(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; StartAnim(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && Enabled) { _pressed = true; StartAnim(); }
            base.OnMouseDown(e);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_pressed)
            {
                _pressed = false;
                StartAnim();
            }
            base.OnMouseUp(e);
        }
        protected override void OnEnabledChanged(EventArgs e)
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color bgBase, bgHover, bgPress, border, text;
            if (Variant == ButtonVariant.Primary)
            {
                bgBase = _theme.Accent; bgHover = _theme.AccentHover; bgPress = _theme.AccentPress;
                border = Color.Transparent; text = _theme.AccentText;
            }
            else if (Variant == ButtonVariant.Success)
            {
                bgBase = _theme.SuccessBg; bgHover = _theme.SuccessHover; bgPress = _theme.SuccessPress;
                border = _theme.SuccessBorder; text = _theme.SuccessText;
            }
            else
            {
                bgBase = _theme.SecondaryBg; bgHover = _theme.SecondaryHover; bgPress = _theme.SecondaryPress;
                border = _theme.SecondaryBorder; text = _theme.SecondaryText;
            }

            Color bg = UiEffects.LerpColor(bgBase, bgHover, _hoverAnim);
            bg = UiEffects.LerpColor(bg, bgPress, _pressAnim);
            if (!Enabled)
            {
                bg = _theme.IsDark ? Color.FromArgb(38, 41, 49) : Color.FromArgb(242, 244, 247);
                border = _theme.IsDark ? Color.FromArgb(55, 60, 70) : Color.FromArgb(224, 228, 234);
                text = _theme.IsDark ? Color.FromArgb(100, 108, 122) : Color.FromArgb(165, 173, 185);
            }

            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = UiEffects.CreateRoundedRect(rect, CornerRadius))
            using (var brush = new SolidBrush(bg))
            {
                e.Graphics.FillPath(brush, path);
                if (border != Color.Transparent)
                {
                    using (var pen = new Pen(border, 1f))
                        e.Graphics.DrawPath(pen, path);
                }
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(0, 0, Width, Height), text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null) _animTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    public class ModernToggleSwitch : Control
    {
        public event EventHandler CheckedChanged;

        private bool _checked;
        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    StartAnim();
                    if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
                }
            }
        }

        private UiTheme _theme = UiTheme.Light();
        private float _pos;
        private bool _hover;
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public ModernToggleSwitch()
        {
            Size = new Size(42, 22);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnAnimTick;
        }

        public void SetCheckedImmediate(bool value)
        {
            _checked = value;
            _pos = value ? 1f : 0f;
            Invalidate();
        }

        public void ApplyTheme(UiTheme theme)
        {
            _theme = theme;
            Invalidate();
        }

        private void StartAnim()
        {
            if (!_animTimer.Enabled)
            {
                _sw.Restart();
                _lastSec = 0;
                _animTimer.Start();
            }
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;

            float target = _checked ? 1f : 0f;
            float factor = 1f - (float)Math.Exp(-18.0 * dt);
            _pos += (target - _pos) * factor;
            if (Math.Abs(target - _pos) < 0.004f)
            {
                _pos = target;
                _animTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var trackRect = new RectangleF(1f, 1f, Width - 2f, Height - 2f);
            float radius = trackRect.Height / 2f;

            Color trackColor = UiEffects.LerpColor(_theme.ToggleOff, _theme.Accent, _pos);
            using (var path = UiEffects.CreateRoundedRect(trackRect, radius))
            using (var brush = new SolidBrush(trackColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            float knobSize = _hover ? (trackRect.Height - 5f) : (trackRect.Height - 6f);
            float pad = (trackRect.Height - knobSize) / 2f;
            float x = trackRect.X + pad + _pos * (trackRect.Width - knobSize - pad * 2f);
            float y = trackRect.Y + pad;

            using (var knobBrush = new SolidBrush(_theme.ToggleKnob))
            {
                e.Graphics.FillEllipse(knobBrush, x, y, knobSize, knobSize);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null) _animTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    public class StretchPreviewBar : Control
    {
        private UiTheme _theme = UiTheme.Light();
        private float _targetRatio = 16f / 9f;
        private float _currentRatio = 16f / 9f;
        private float _nativeRatio = 16f / 9f;
        private string _resTitle = "2560 × 1440";
        private string _stretchDesc = "原始比例（无拉伸）";

        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly Stopwatch _sw = new Stopwatch();
        private double _lastSec;

        public StretchPreviewBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            _animTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _animTimer.Tick += OnAnimTick;
        }

        public void ApplyTheme(UiTheme theme)
        {
            _theme = theme;
            Invalidate();
        }

        public void UpdatePreview(uint gameW, uint gameH, uint deskW, uint deskH, bool immediate)
        {
            if (gameW == 0 || gameH == 0) return;
            _nativeRatio = (deskW > 0 && deskH > 0) ? ((float)deskW / deskH) : (16f / 9f);
            _targetRatio = (float)gameW / gameH;
            _resTitle = string.Format("{0} × {1}", gameW, gameH);

            double stretchPct = ((_nativeRatio / _targetRatio) - 1.0) * 100.0;
            if (Math.Abs(stretchPct) < 1.0)
                _stretchDesc = "原生比例 · 无横向拉伸";
            else if (stretchPct > 0)
                _stretchDesc = string.Format("全屏横向拉宽约 +{0:0}%（人物更宽）", stretchPct);
            else
                _stretchDesc = string.Format("超宽比例 ({0:0}%)", stretchPct);

            if (immediate)
            {
                _currentRatio = _targetRatio;
                Invalidate();
            }
            else if (!_animTimer.Enabled)
            {
                _sw.Restart();
                _lastSec = 0;
                _animTimer.Start();
            }
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.05, Math.Max(0.001, now - _lastSec));
            _lastSec = now;

            float factor = 1f - (float)Math.Exp(-14.0 * dt);
            _currentRatio += (_targetRatio - _currentRatio) * factor;
            if (Math.Abs(_targetRatio - _currentRatio) < 0.0015f)
            {
                _currentRatio = _targetRatio;
                _animTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var bgRect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var bgPath = UiEffects.CreateRoundedRect(bgRect, 8))
            using (var bgBrush = new SolidBrush(_theme.PreviewTrackBg))
            using (var bgPen = new Pen(_theme.CardBorder, 1f))
            {
                e.Graphics.FillPath(bgBrush, bgPath);
                e.Graphics.DrawPath(bgPen, bgPath);
            }

            // Mini monitor diagram on left
            float boxH = Height - 18f;
            float maxBoxW = Math.Min(92f, boxH * _nativeRatio);
            float centerX = 16f + maxBoxW / 2f;
            float topY = (Height - boxH) / 2f;

            // Native outer screen outline
            var nativeRect = new RectangleF(centerX - maxBoxW / 2f, topY, maxBoxW, boxH);
            using (var nPath = UiEffects.CreateRoundedRect(nativeRect, 4))
            using (var nPen = new Pen(_theme.PreviewNativeBorder, 1.2f) { DashStyle = DashStyle.Dash })
            {
                e.Graphics.DrawPath(nPen, nPath);
            }

            // Inner ratio box (animates smoothly)
            float ratioScale = Math.Max(0.55f, Math.Min(1.0f, _currentRatio / _nativeRatio));
            float innerW = maxBoxW * ratioScale;
            var innerRect = new RectangleF(centerX - innerW / 2f, topY + 2.5f, innerW, boxH - 5f);
            Color fillCol = Color.FromArgb(_theme.IsDark ? 60 : 38, _theme.Accent);
            using (var iPath = UiEffects.CreateRoundedRect(innerRect, 3))
            using (var iBrush = new SolidBrush(fillCol))
            using (var iPen = new Pen(_theme.Accent, 1.6f))
            {
                e.Graphics.FillPath(iBrush, iPath);
                e.Graphics.DrawPath(iPen, iPath);
            }

            // Right text summary
            int textX = (int)(nativeRect.Right + 16);
            int textW = Width - textX - 12;
            using (var titleFont = new Font("Microsoft YaHei UI", 9.2f, FontStyle.Bold))
            using (var subFont = new Font("Microsoft YaHei UI", 8.5f))
            {
                TextRenderer.DrawText(e.Graphics, "画面拉伸示意图 · " + _resTitle, titleFont,
                    new Rectangle(textX, 7, textW, 20), _theme.TextPrimary, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, _stretchDesc, subFont,
                    new Rectangle(textX, 27, textW, 18), _theme.TextSecondary, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null) _animTimer.Dispose();
            base.Dispose(disposing);
        }
    }

    public class ThemedComboBox : ComboBox
    {
        private UiTheme _theme = UiTheme.Light();

        public ThemedComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = 24;
            FlatStyle = FlatStyle.Flat;
        }

        public void ApplyTheme(UiTheme theme)
        {
            _theme = theme;
            BackColor = theme.InputBg;
            ForeColor = theme.TextPrimary;
            Invalidate();
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool isEditBox = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;

            Color bg = (selected && !isEditBox) ? _theme.DropdownSelectBg : _theme.InputBg;
            Color fg = _theme.TextPrimary;

            using (var b = new SolidBrush(bg))
                e.Graphics.FillRectangle(b, e.Bounds);

            string text = GetItemText(Items[e.Index]);
            var textRect = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, text, Font, textRect, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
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
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public ushort dmSpecVersion;
            public ushort dmDriverVersion;
            public ushort dmSize;
            public ushort dmDriverExtra;
            public uint dmFields;

            public int dmPositionX;
            public int dmPositionY;
            public uint dmDisplayOrientation;
            public uint dmDisplayFixedOutput;

            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;

            public ushort dmLogPixels;
            public uint dmBitsPerPel;
            public uint dmPelsWidth;
            public uint dmPelsHeight;
            public uint dmDisplayFlags;
            public uint dmDisplayFrequency;

            public uint dmICMMethod;
            public uint dmICMIntent;
            public uint dmMediaType;
            public uint dmDitherType;
            public uint dmReserved1;
            public uint dmReserved2;
            public uint dmPanningWidth;
            public uint dmPanningHeight;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool EnumDisplaySettingsEx(string lpszDeviceName, int iModeNum, ref DEVMODE lpDevMode, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int ChangeDisplaySettingsEx(string lpszDeviceName, ref DEVMODE lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        public static DEVMODE CreateDevMode()
        {
            DEVMODE dm = new DEVMODE();
            dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODE));
            return dm;
        }

        public static DEVMODE GetCurrentMode()
        {
            DEVMODE dm = CreateDevMode();
            EnumDisplaySettingsEx(null, ENUM_CURRENT_SETTINGS, ref dm, 0);
            return dm;
        }

        public static List<DEVMODE> GetAllModes()
        {
            var list = new List<DEVMODE>();
            DEVMODE dm = CreateDevMode();
            int i = 0;
            while (EnumDisplaySettingsEx(null, i, ref dm, 0))
            {
                list.Add(dm);
                i++;
                dm = CreateDevMode();
            }
            return list;
        }

        public static bool Is2KOrHigherMonitor(List<ResolutionOption> options)
        {
            return options.Any(o => o.Width >= 2560 && o.Height >= 1440);
        }

        public static List<ResolutionOption> GetGroupedOptions()
        {
            var current = GetCurrentMode();
            var map = new Dictionary<string, ResolutionOption>();

            foreach (var m in GetAllModes())
            {
                if (m.dmBitsPerPel != 32 || m.dmPelsWidth < 800 || m.dmPelsHeight < 600)
                    continue;

                string key = m.dmPelsWidth + "x" + m.dmPelsHeight;
                ResolutionOption opt;
                if (!map.TryGetValue(key, out opt))
                {
                    opt = new ResolutionOption
                    {
                        Width = m.dmPelsWidth,
                        Height = m.dmPelsHeight,
                        RefreshRates = new List<uint>()
                    };
                    map[key] = opt;
                }
                if (!opt.RefreshRates.Contains(m.dmDisplayFrequency))
                {
                    opt.RefreshRates.Add(m.dmDisplayFrequency);
                }
            }

            var list = map.Values
                .OrderByDescending(o => (long)o.Width * o.Height)
                .ThenByDescending(o => o.Width)
                .ToList();

            bool is2K = Is2KOrHigherMonitor(list);

            foreach (var opt in list)
            {
                opt.RefreshRates.Sort((a, b) => b.CompareTo(a));
                string ratio = DescribeAspectRatio(opt.Width, opt.Height);
                string tag = "";
                if (opt.Width == current.dmPelsWidth && opt.Height == current.dmPelsHeight)
                    tag = " [当前桌面]";
                else if (IsPopularStretched(opt.Width, opt.Height, is2K))
                    tag = " [热门拉伸]";

                opt.Label = string.Format("{0} × {1}  ({2}){3}", opt.Width, opt.Height, ratio, tag);
            }

            return list;
        }

        private static bool IsPopularStretched(uint w, uint h, bool is2K)
        {
            if (is2K && h == 1440 && (w == 2304 || w == 2240 || w == 2160 || w == 2048 || w == 1920))
                return true;
            if (!is2K && h == 1080 && (w == 1728 || w == 1680 || w == 1620 || w == 1440))
                return true;
            return false;
        }

        private static string DescribeAspectRatio(uint w, uint h)
        {
            double r = (double)w / h;
            if (Math.Abs(r - 16.0 / 9.0) < 0.02) return "16:9";
            if (Math.Abs(r - 16.0 / 10.0) < 0.02) return "16:10 拉伸";
            if (Math.Abs(r - 4.0 / 3.0) < 0.02) return "4:3 拉伸";
            if (Math.Abs(r - 3.0 / 2.0) < 0.02) return "3:2 拉伸";
            if (Math.Abs(r - 14.0 / 9.0) < 0.02) return "14:9 拉伸";
            if (Math.Abs(r - 5.0 / 4.0) < 0.02) return "5:4 拉伸";
            if (Math.Abs(r - 21.0 / 9.0) < 0.05) return "21:9 带鱼屏";
            if (Math.Abs(r - 32.0 / 9.0) < 0.05) return "32:9 超宽屏";
            uint g = Gcd(w, h);
            return string.Format("{0}:{1}", w / g, h / g);
        }

        private static uint Gcd(uint a, uint b)
        {
            while (b != 0)
            {
                uint t = a % b;
                a = b;
                b = t;
            }
            return a == 0 ? 1 : a;
        }

        public static int SetResolution(uint width, uint height, uint preferredRefreshRate, out string detail)
        {
            DEVMODE current = GetCurrentMode();
            if (current.dmPelsWidth == width &&
                current.dmPelsHeight == height &&
                (preferredRefreshRate == 0 || current.dmDisplayFrequency == preferredRefreshRate))
            {
                detail = string.Format("已是目标分辨率 {0}x{1} @ {2}Hz，无需切换",
                    current.dmPelsWidth, current.dmPelsHeight, current.dmDisplayFrequency);
                return DISP_CHANGE_SUCCESSFUL;
            }

            DEVMODE bestMatch = default(DEVMODE);
            bool foundExact = false;
            bool foundFallback = false;
            uint bestFallbackHz = 0;

            foreach (var mode in GetAllModes())
            {
                if (mode.dmPelsWidth == width && mode.dmPelsHeight == height && mode.dmBitsPerPel == 32)
                {
                    if (preferredRefreshRate > 0 && mode.dmDisplayFrequency == preferredRefreshRate)
                    {
                        bestMatch = mode;
                        foundExact = true;
                        break;
                    }
                    if (!foundFallback || mode.dmDisplayFrequency > bestFallbackHz)
                    {
                        bestMatch = mode;
                        bestFallbackHz = mode.dmDisplayFrequency;
                        foundFallback = true;
                    }
                }
            }

            if (!foundExact && !foundFallback)
            {
                detail = string.Format("未在系统显示模式中找到 {0}x{1}，请先点击【一键写入 N卡 拉伸分辨率】或在显卡控制面板中创建", width, height);
                return -999;
            }

            bestMatch.dmFields = DM_PELSWIDTH | DM_PELSHEIGHT | DM_DISPLAYFREQUENCY | DM_BITSPERPEL;
            int ret = ChangeDisplaySettingsEx(null, ref bestMatch, IntPtr.Zero, CDS_UPDATEREGISTRY, IntPtr.Zero);
            if (ret == DISP_CHANGE_SUCCESSFUL)
            {
                detail = string.Format("成功切换分辨率为 {0}x{1} @ {2}Hz",
                    bestMatch.dmPelsWidth, bestMatch.dmPelsHeight, bestMatch.dmDisplayFrequency);
            }
            else
            {
                detail = string.Format("切换分辨率 {0}x{1} @ {2}Hz 失败，错误码: {3}",
                    bestMatch.dmPelsWidth, bestMatch.dmPelsHeight, bestMatch.dmDisplayFrequency, ret);
            }
            return ret;
        }
    }

    public static class NvidiaModesManager
    {
        private const string DisplayClassKey = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";

        public static readonly string[] Presets2K = new[] { "2048x1440", "2160x1440", "2240x1440", "2304x1440" };
        public static readonly string[] Presets1080P = new[] { "1440x1080", "1620x1080", "1680x1080", "1728x1080" };

        private const uint DIGCF_PRESENT = 0x00000002;
        private const uint DIF_PROPERTYCHANGE = 0x00000012;
        private const uint DICS_PROPCHANGE = 0x00000003;
        private const uint DICS_FLAG_GLOBAL = 0x00000001;
        private const uint SPDRP_DEVICEDESC = 0x00000000;
        private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);
        private static readonly Guid GUID_DEVCLASS_DISPLAY = new Guid("{4d36e968-e325-11ce-bfc1-08002be10318}");

        [StructLayout(LayoutKind.Sequential)]
        private struct SP_DEVINFO_DATA
        {
            public uint cbSize;
            public Guid ClassGuid;
            public uint DevInst;
            public IntPtr Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SP_CLASSINSTALL_HEADER
        {
            public uint cbSize;
            public uint InstallFunction;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SP_PROPCHANGE_PARAMS
        {
            public SP_CLASSINSTALL_HEADER ClassInstallHeader;
            public uint StateChange;
            public uint Scope;
            public uint HwProfile;
        }

        [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr SetupDiGetClassDevs(ref Guid classGuid, string enumerator, IntPtr hwndParent, uint flags);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, ref SP_DEVINFO_DATA deviceInfoData);

        [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool SetupDiGetDeviceRegistryProperty(
            IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData, uint property,
            out uint propertyRegDataType, byte[] propertyBuffer, uint propertyBufferSize, out uint requiredSize);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiSetClassInstallParams(
            IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData, ref SP_PROPCHANGE_PARAMS classInstallParams, uint classInstallParamsSize);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiCallClassInstaller(uint installFunction, IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

        public static string GetBackupPath(string appDir)
        {
            return Path.Combine(appDir, "nv_modes_backup.json");
        }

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
                                if (sub == null) continue;
                                string desc = sub.GetValue("DriverDesc") as string;
                                if (!string.IsNullOrEmpty(desc) &&
                                    desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 &&
                                    sub.GetValue("NV_Modes") != null)
                                {
                                    return true;
                                }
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
                if (cls == null)
                {
                    message = "无法打开系统显示驱动注册表项。";
                    return 1;
                }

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
                            if (string.IsNullOrEmpty(desc) || desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) < 0)
                                continue;

                            object rawObj = sub.GetValue("NV_Modes");
                            string[] lines = rawObj as string[];
                            if (lines == null)
                            {
                                string single = rawObj as string;
                                if (!string.IsNullOrEmpty(single)) lines = new[] { single };
                            }
                            if (lines == null || lines.Length == 0) continue;

                            backups.Add(new NvModesBackupEntry
                            {
                                SubKeyPath = fullSubKey,
                                DriverDesc = desc,
                                OriginalModes = (string[])lines.Clone()
                            });

                            string joined = string.Join(" ", lines);
                            var missingTokens = new List<string>();
                            foreach (string res in presets)
                            {
                                if (joined.IndexOf(res + "x", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    joined.IndexOf(res + "=", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    joined.IndexOf(res + " ", StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    missingTokens.Add(res + "x32,64");
                                }
                            }

                            if (missingTokens.Count == 0)
                            {
                                modifiedCount++;
                                continue;
                            }

                            string insertStr = string.Join(" ", missingTokens);
                            string[] updated = InjectIntoNvModes(lines, insertStr);
                            sub.SetValue("NV_Modes", updated, RegistryValueKind.MultiString);
                            modifiedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        message = "写入 NVIDIA 驱动配置失败：" + ex.Message;
                        return 2;
                    }
                }
            }

            if (modifiedCount == 0)
            {
                message = "未在系统中检测到可用的 NVIDIA 显卡驱动（NV_Modes）。";
                return 3;
            }

            if (!File.Exists(backupPath) && backups.Count > 0)
            {
                var serializer = new JavaScriptSerializer();
                File.WriteAllText(backupPath, serializer.Serialize(backups), new UTF8Encoding(false));
            }

            string restartMsg;
            bool restarted = RestartNvidiaAdapters(out restartMsg);
            if (restarted)
            {
                message = "已成功写入 NVIDIA 显卡拉伸分辨率并刷新了显卡驱动！\n" +
                          "如果游戏内左右有黑边，请在 NVIDIA 控制面板 →【调整桌面尺寸和位置】中勾选【全屏】并选择【在 GPU 上执行缩放】。";
                return 0;
            }
            else
            {
                message = "已成功写入 NVIDIA 显卡拉伸分辨率，但自动刷新显卡驱动未完成（" + restartMsg + "）。\n" +
                          "请重启电脑一次，重启后即可在列表中直接选择这些分辨率。";
                return 0;
            }
        }

        public static int RestoreBackupElevated(string appDir, out string message)
        {
            string backupPath = GetBackupPath(appDir);
            if (!File.Exists(backupPath))
            {
                message = "未找到备份文件（可能尚未使用过一键写入功能）。";
                return 1;
            }

            try
            {
                var serializer = new JavaScriptSerializer();
                var backups = serializer.Deserialize<List<NvModesBackupEntry>>(File.ReadAllText(backupPath, Encoding.UTF8));
                if (backups == null || backups.Count == 0)
                {
                    message = "备份文件内容为空。";
                    return 2;
                }

                foreach (var b in backups)
                {
                    using (var sub = Registry.LocalMachine.OpenSubKey(b.SubKeyPath, true))
                    {
                        if (sub != null && b.OriginalModes != null)
                        {
                            sub.SetValue("NV_Modes", b.OriginalModes, RegistryValueKind.MultiString);
                        }
                    }
                }

                File.Delete(backupPath);
                string restartMsg;
                bool restarted = RestartNvidiaAdapters(out restartMsg);
                message = restarted
                    ? "已还原 NVIDIA 默认分辨率表并刷新了显卡驱动。"
                    : "已还原 NVIDIA 默认分辨率表，请重启电脑后完全生效。";
                return 0;
            }
            catch (Exception ex)
            {
                message = "还原失败：" + ex.Message;
                return 3;
            }
        }

        private static string[] InjectIntoNvModes(string[] lines, string tokensToInsert)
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
                    if (eqIdx > starIdx)
                    {
                        result[i] = line.Insert(eqIdx, " " + tokensToInsert);
                        return result;
                    }
                    result[i] = line.Insert(starIdx + 4, " " + tokensToInsert);
                    return result;
                }
            }

            var list = new List<string>(result);
            list.Add("{*}S " + tokensToInsert + "=1;");
            return list.ToArray();
        }

        private static bool RestartNvidiaAdapters(out string errorDetail)
        {
            errorDetail = "";
            Guid classGuid = GUID_DEVCLASS_DISPLAY;
            IntPtr hDevInfo = SetupDiGetClassDevs(ref classGuid, null, IntPtr.Zero, DIGCF_PRESENT);
            if (hDevInfo == INVALID_HANDLE_VALUE)
            {
                errorDetail = "错误码 " + Marshal.GetLastWin32Error();
                return false;
            }

            bool anyRestarted = false;
            try
            {
                var devInfo = new SP_DEVINFO_DATA();
                devInfo.cbSize = (uint)Marshal.SizeOf(typeof(SP_DEVINFO_DATA));

                for (uint i = 0; SetupDiEnumDeviceInfo(hDevInfo, i, ref devInfo); i++)
                {
                    string desc = GetDeviceDescription(hDevInfo, ref devInfo);
                    if (string.IsNullOrEmpty(desc) || desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    var pcp = new SP_PROPCHANGE_PARAMS();
                    pcp.ClassInstallHeader.cbSize = (uint)Marshal.SizeOf(typeof(SP_CLASSINSTALL_HEADER));
                    pcp.ClassInstallHeader.InstallFunction = DIF_PROPERTYCHANGE;
                    pcp.StateChange = DICS_PROPCHANGE;
                    pcp.Scope = DICS_FLAG_GLOBAL;
                    pcp.HwProfile = 0;

                    if (SetupDiSetClassInstallParams(hDevInfo, ref devInfo, ref pcp, (uint)Marshal.SizeOf(typeof(SP_PROPCHANGE_PARAMS))) &&
                        SetupDiCallClassInstaller(DIF_PROPERTYCHANGE, hDevInfo, ref devInfo))
                    {
                        anyRestarted = true;
                    }
                    else
                    {
                        errorDetail = "设备刷新返回错误码 " + Marshal.GetLastWin32Error();
                    }
                }
            }
            finally
            {
                SetupDiDestroyDeviceInfoList(hDevInfo);
            }

            return anyRestarted;
        }

        private static string GetDeviceDescription(IntPtr hDevInfo, ref SP_DEVINFO_DATA devInfo)
        {
            uint regType, reqSize;
            byte[] buf = new byte[512];
            if (SetupDiGetDeviceRegistryProperty(hDevInfo, ref devInfo, SPDRP_DEVICEDESC, out regType, buf, (uint)buf.Length, out reqSize))
            {
                return Encoding.Unicode.GetString(buf, 0, (int)reqSize).TrimEnd('\0');
            }
            return "";
        }
    }

    public class SmoothProgressBar : Control
    {
        private UiTheme _theme = UiTheme.Light();
        private float _progress = 1f;

        public float Progress
        {
            get { return _progress; }
            set { _progress = Math.Max(0f, Math.Min(1f, value)); Invalidate(); }
        }

        public SmoothProgressBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void ApplyTheme(UiTheme theme)
        {
            _theme = theme;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var track = new RectangleF(0, 0, Width - 1f, Height - 1f);
            float r = track.Height / 2f;
            using (var tPath = UiEffects.CreateRoundedRect(track, r))
            using (var tBrush = new SolidBrush(_theme.ToggleOff))
                e.Graphics.FillPath(tBrush, tPath);

            float fillW = track.Width * _progress;
            if (fillW > 2f)
            {
                var fill = new RectangleF(0, 0, fillW, track.Height);
                using (var fPath = UiEffects.CreateRoundedRect(fill, r))
                using (var fBrush = new SolidBrush(_theme.Accent))
                    e.Graphics.FillPath(fBrush, fPath);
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
        private readonly UiTheme _theme;

        public PreviewDialog(uint w, uint h, uint hz, UiTheme theme)
        {
            _theme = theme;
            Text = "分辨率预览中（防黑屏保护）";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(400, 172);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = theme.WindowBg;
            Opacity = 0.0;

            var card = new RoundedCardPanel
            {
                Location = new Point(16, 14),
                Size = new Size(368, 144),
                CardBackColor = theme.CardBg,
                BorderColor = theme.CardBorder
            };

            var lblInfo = new Label
            {
                Text = string.Format("正在预览游戏分辨率：{0} × {1} @ {2}Hz", w, h, hz),
                Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold),
                ForeColor = theme.TextPrimary,
                BackColor = theme.CardBg,
                Location = new Point(18, 16),
                Size = new Size(332, 24)
            };

            _lblCountdown = new Label
            {
                Text = "10.0 秒后自动恢复原桌面分辨率",
                ForeColor = theme.TextSecondary,
                BackColor = theme.CardBg,
                Font = new Font("Microsoft YaHei UI", 8.8f),
                Location = new Point(18, 44),
                Size = new Size(332, 20)
            };

            _progressBar = new SmoothProgressBar
            {
                Location = new Point(18, 72),
                Size = new Size(332, 7),
                BackColor = theme.CardBg
            };
            _progressBar.ApplyTheme(theme);

            var btnRestore = new SmoothButton
            {
                Text = "看完了，立即恢复桌面分辨率",
                Variant = ButtonVariant.Primary,
                BackColor = theme.CardBg,
                Location = new Point(84, 96),
                Size = new Size(200, 34),
                Font = new Font("Microsoft YaHei UI", 9.2f, FontStyle.Bold)
            };
            btnRestore.ApplyTheme(theme);
            btnRestore.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };

            card.Controls.AddRange(new Control[] { lblInfo, _lblCountdown, _progressBar, btnRestore });
            Controls.Add(card);

            _timer = new System.Windows.Forms.Timer { Interval = 8 };
            _timer.Tick += (s, e) =>
            {
                double elapsed = _sw.Elapsed.TotalSeconds;
                if (Opacity < 1.0)
                {
                    Opacity = Math.Min(1.0, elapsed / 0.16);
                }
                double left = Math.Max(0.0, TotalSeconds - elapsed);
                _progressBar.Progress = (float)(left / TotalSeconds);
                _lblCountdown.Text = string.Format("{0:0.0} 秒后自动恢复原桌面分辨率", left);
                if (left <= 0.0)
                {
                    _timer.Stop();
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UiEffects.ApplyWindowChrome(Handle, _theme.IsDark);
            UiEffects.timeBeginPeriod(1);
            _sw.Start();
            _timer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            UiEffects.timeEndPeriod(1);
            base.OnFormClosed(e);
        }
    }

    public class SettingsForm : Form
    {
        private readonly string _appDir;
        private readonly string _exePath;
        private UiTheme _theme;

        private readonly Label _lblTitle;
        private readonly Label _lblSub;
        private readonly SmoothButton _btnThemeToggle;

        private readonly RoundedCardPanel _cardGame;
        private readonly Label _lblGameHeader;
        private readonly Label _lblGameRes;
        private readonly Label _lblGameHz;
        private readonly ThemedComboBox _cmbGameRes;
        private readonly ThemedComboBox _cmbGameHz;
        private readonly StretchPreviewBar _stretchPreview;
        private readonly SmoothButton _btnAddPresets;
        private readonly SmoothButton _btnRestorePresets;
        private readonly SmoothButton _btnPreview;
        private readonly SmoothButton _btnRefresh;
        private readonly SmoothButton _btnHelp;

        private readonly RoundedCardPanel _cardDesktop;
        private readonly Label _lblDeskHeader;
        private readonly Label _lblDeskRes;
        private readonly Label _lblDeskHz;
        private readonly ThemedComboBox _cmbDesktopRes;
        private readonly ThemedComboBox _cmbDesktopHz;

        private readonly RoundedCardPanel _cardOptions;
        private readonly Label _lblAutoStart;
        private readonly ModernToggleSwitch _tglAutoStart;
        private readonly Label _lblNotify;
        private readonly ModernToggleSwitch _tglNotify;

        private readonly SmoothButton _btnSave;
        private readonly SmoothButton _btnCancel;

        private readonly System.Windows.Forms.Timer _fadeTimer;
        private readonly Stopwatch _fadeSw = new Stopwatch();

        private List<ResolutionOption> _options;
        private bool _is2KMonitor;
        private bool _isPopulating;

        public ResolutionConfig SelectedGameResolution { get; private set; }
        public ResolutionConfig SelectedDesktopResolution { get; private set; }
        public bool AutoStartEnabled { get; private set; }
        public bool NotificationsEnabled { get; private set; }
        public bool DarkThemeEnabled { get { return _theme.IsDark; } }

        public SettingsForm(AppConfig currentConfig, bool isFirstRun, bool currentAutoStart, string appDir, string exePath)
        {
            _appDir = appDir;
            _exePath = exePath;
            _theme = (currentConfig != null && currentConfig.DarkTheme) ? UiTheme.Dark() : UiTheme.Light();

            Text = isFirstRun ? "三角洲自动切分辨率 · 首次配置" : "三角洲自动切分辨率 · 设置";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 562);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            DoubleBuffered = true;
            Opacity = 0.0;

            // Header
            _lblTitle = new Label
            {
                Text = isFirstRun ? "欢迎使用三角洲自动切分辨率" : "分辨率自动切换设置",
                Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold),
                Location = new Point(22, 16),
                Size = new Size(380, 28)
            };

            _btnThemeToggle = new SmoothButton
            {
                Text = _theme.IsDark ? "浅色模式" : "深色模式",
                Variant = ButtonVariant.Secondary,
                CornerRadius = 14,
                Location = new Point(454, 16),
                Size = new Size(84, 28),
                Font = new Font("Microsoft YaHei UI", 8.8f)
            };
            _btnThemeToggle.Click += (s, e) =>
            {
                _theme = _theme.IsDark ? UiTheme.Light() : UiTheme.Dark();
                ApplyThemeAll();
            };

            _lblSub = new Label
            {
                Text = "保存后程序将常驻右下角托盘，启动三角洲自动切分辨率、关闭自动恢复，随时双击托盘可修改。",
                Font = new Font("Microsoft YaHei UI", 8.6f),
                Location = new Point(22, 48),
                Size = new Size(516, 20)
            };

            // Card 1: Game resolution
            _cardGame = new RoundedCardPanel { Location = new Point(22, 78), Size = new Size(516, 232) };

            _lblGameHeader = new Label
            {
                Text = "游戏分辨率（启动《三角洲行动》时自动切换）",
                Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold),
                Location = new Point(16, 14),
                Size = new Size(480, 22)
            };

            _lblGameRes = new Label { Text = "分辨率", Location = new Point(16, 48), Size = new Size(52, 24) };
            _cmbGameRes = new ThemedComboBox { Location = new Point(70, 42), Size = new Size(288, 30) };
            _lblGameHz = new Label { Text = "刷新率", Location = new Point(368, 48), Size = new Size(50, 24) };
            _cmbGameHz = new ThemedComboBox { Location = new Point(420, 42), Size = new Size(80, 30) };

            _stretchPreview = new StretchPreviewBar
            {
                Location = new Point(16, 82),
                Size = new Size(484, 52)
            };

            _btnAddPresets = new SmoothButton
            {
                Text = "一键写入 N卡 2K 拉伸分辨率 (2304/2240/2160/2048×1440)",
                Variant = ButtonVariant.Success,
                Location = new Point(16, 146),
                Size = new Size(388, 33),
                Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold)
            };
            _btnAddPresets.Click += OnAddPresetsClick;

            _btnRestorePresets = new SmoothButton
            {
                Text = "还原默认",
                Variant = ButtonVariant.Secondary,
                Location = new Point(412, 146),
                Size = new Size(88, 33),
                Font = new Font("Microsoft YaHei UI", 9f)
            };
            _btnRestorePresets.Click += OnRestorePresetsClick;

            _btnPreview = new SmoothButton
            {
                Text = "预览效果 (10秒防黑屏)",
                Variant = ButtonVariant.Secondary,
                Location = new Point(16, 187),
                Size = new Size(192, 32),
                Font = new Font("Microsoft YaHei UI", 9f)
            };
            _btnPreview.Click += OnPreviewClick;

            _btnRefresh = new SmoothButton
            {
                Text = "刷新列表",
                Variant = ButtonVariant.Secondary,
                Location = new Point(216, 187),
                Size = new Size(92, 32),
                Font = new Font("Microsoft YaHei UI", 9f)
            };
            _btnRefresh.Click += (s, e) => PopulateResolutions(GetSelectedRes(_cmbGameRes, _cmbGameHz), GetSelectedRes(_cmbDesktopRes, _cmbDesktopHz));

            _btnHelp = new SmoothButton
            {
                Text = "全屏防黑边设置说明",
                Variant = ButtonVariant.Secondary,
                Location = new Point(316, 187),
                Size = new Size(184, 32),
                Font = new Font("Microsoft YaHei UI", 9f)
            };
            _btnHelp.Click += OnHelpClick;

            _cardGame.Controls.AddRange(new Control[]
            {
                _lblGameHeader, _lblGameRes, _cmbGameRes, _lblGameHz, _cmbGameHz,
                _stretchPreview, _btnAddPresets, _btnRestorePresets, _btnPreview, _btnRefresh, _btnHelp
            });

            // Card 2: Desktop resolution
            _cardDesktop = new RoundedCardPanel { Location = new Point(22, 322), Size = new Size(516, 84) };

            _lblDeskHeader = new Label
            {
                Text = "桌面分辨率（关闭游戏后自动恢复）",
                Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold),
                Location = new Point(16, 13),
                Size = new Size(480, 22)
            };
            _lblDeskRes = new Label { Text = "分辨率", Location = new Point(16, 47), Size = new Size(52, 24) };
            _cmbDesktopRes = new ThemedComboBox { Location = new Point(70, 41), Size = new Size(288, 30) };
            _lblDeskHz = new Label { Text = "刷新率", Location = new Point(368, 47), Size = new Size(50, 24) };
            _cmbDesktopHz = new ThemedComboBox { Location = new Point(420, 41), Size = new Size(80, 30) };

            _cardDesktop.Controls.AddRange(new Control[] { _lblDeskHeader, _lblDeskRes, _cmbDesktopRes, _lblDeskHz, _cmbDesktopHz });

            // Card 3: Modern Toggle Options
            _cardOptions = new RoundedCardPanel { Location = new Point(22, 418), Size = new Size(516, 82) };

            _lblAutoStart = new Label
            {
                Text = "开机自动启动（推荐，以后不用手动打开）",
                Location = new Point(16, 14),
                Size = new Size(420, 22)
            };
            _tglAutoStart = new ModernToggleSwitch { Location = new Point(458, 12) };
            _tglAutoStart.SetCheckedImmediate(isFirstRun ? true : currentAutoStart);

            _lblNotify = new Label
            {
                Text = "自动切换分辨率时在右下角显示通知",
                Location = new Point(16, 48),
                Size = new Size(420, 22)
            };
            _tglNotify = new ModernToggleSwitch { Location = new Point(458, 46) };
            _tglNotify.SetCheckedImmediate(currentConfig != null ? currentConfig.ShowNotifications : true);

            _cardOptions.Controls.AddRange(new Control[] { _lblAutoStart, _tglAutoStart, _lblNotify, _tglNotify });

            // Bottom action buttons
            _btnSave = new SmoothButton
            {
                Text = isFirstRun ? "保存并开始后台监控" : "保存设置",
                Variant = ButtonVariant.Primary,
                Location = new Point(276, 512),
                Size = new Size(164, 36),
                Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold)
            };
            _btnSave.Click += OnSaveClick;

            _btnCancel = new SmoothButton
            {
                Text = isFirstRun ? "暂不运行" : "取消",
                Variant = ButtonVariant.Secondary,
                Location = new Point(448, 512),
                Size = new Size(90, 36),
                Font = new Font("Microsoft YaHei UI", 9.5f)
            };
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { _lblTitle, _btnThemeToggle, _lblSub, _cardGame, _cardDesktop, _cardOptions, _btnSave, _btnCancel });

            _cmbGameRes.SelectedIndexChanged += (s, e) =>
            {
                FillRefreshRates(_cmbGameRes, _cmbGameHz, 0);
                if (!_isPopulating) RefreshStretchPreview(false);
            };
            _cmbDesktopRes.SelectedIndexChanged += (s, e) =>
            {
                FillRefreshRates(_cmbDesktopRes, _cmbDesktopHz, 0);
                if (!_isPopulating) RefreshStretchPreview(false);
            };

            _fadeTimer = new System.Windows.Forms.Timer { Interval = 8 };
            _fadeTimer.Tick += (s, e) =>
            {
                double t = Math.Min(1.0, _fadeSw.Elapsed.TotalSeconds / 0.18);
                // Cubic ease-out
                double eased = 1.0 - Math.Pow(1.0 - t, 3.0);
                Opacity = eased;
                if (t >= 1.0)
                {
                    Opacity = 1.0;
                    _fadeTimer.Stop();
                }
            };

            ApplyThemeAll();

            ResolutionConfig initGame = currentConfig != null ? currentConfig.GameResolution : null;
            ResolutionConfig initDesk = currentConfig != null ? currentConfig.DesktopResolution : null;
            PopulateResolutions(initGame, initDesk);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UiEffects.ApplyWindowChrome(Handle, _theme.IsDark);
            UiEffects.timeBeginPeriod(1);
            _fadeSw.Restart();
            _fadeTimer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_fadeTimer != null) { _fadeTimer.Stop(); _fadeTimer.Dispose(); }
            UiEffects.timeEndPeriod(1);
            base.OnFormClosed(e);
        }

        private void ApplyThemeAll()
        {
            BackColor = _theme.WindowBg;
            _lblTitle.ForeColor = _theme.TextPrimary;
            _lblTitle.BackColor = _theme.WindowBg;
            _lblSub.ForeColor = _theme.TextSecondary;
            _lblSub.BackColor = _theme.WindowBg;
            _btnThemeToggle.Text = _theme.IsDark ? "浅色模式" : "深色模式";
            _btnThemeToggle.BackColor = _theme.WindowBg;
            _btnThemeToggle.ApplyTheme(_theme);

            foreach (var card in new[] { _cardGame, _cardDesktop, _cardOptions })
            {
                card.CardBackColor = _theme.CardBg;
                card.BorderColor = _theme.CardBorder;
                card.Invalidate();
            }

            foreach (var lbl in new[] { _lblGameHeader, _lblDeskHeader, _lblAutoStart, _lblNotify })
            {
                lbl.ForeColor = _theme.TextPrimary;
                lbl.BackColor = _theme.CardBg;
            }
            foreach (var lbl in new[] { _lblGameRes, _lblGameHz, _lblDeskRes, _lblDeskHz })
            {
                lbl.ForeColor = _theme.TextSecondary;
                lbl.BackColor = _theme.CardBg;
            }

            foreach (var cmb in new[] { _cmbGameRes, _cmbGameHz, _cmbDesktopRes, _cmbDesktopHz })
                cmb.ApplyTheme(_theme);

            foreach (var btn in new[] { _btnAddPresets, _btnRestorePresets, _btnPreview, _btnRefresh, _btnHelp })
            {
                btn.BackColor = _theme.CardBg;
                btn.ApplyTheme(_theme);
            }
            foreach (var btn in new[] { _btnSave, _btnCancel })
            {
                btn.BackColor = _theme.WindowBg;
                btn.ApplyTheme(_theme);
            }

            _tglAutoStart.BackColor = _theme.CardBg;
            _tglAutoStart.ApplyTheme(_theme);
            _tglNotify.BackColor = _theme.CardBg;
            _tglNotify.ApplyTheme(_theme);
            _stretchPreview.BackColor = _theme.CardBg;
            _stretchPreview.ApplyTheme(_theme);

            if (IsHandleCreated)
                UiEffects.ApplyWindowChrome(Handle, _theme.IsDark);
            Invalidate(true);
        }

        private void RefreshStretchPreview(bool immediate)
        {
            var g = GetSelectedRes(_cmbGameRes, _cmbGameHz);
            var d = GetSelectedRes(_cmbDesktopRes, _cmbDesktopHz);
            if (g != null && d != null)
            {
                _stretchPreview.UpdatePreview(g.Width, g.Height, d.Width, d.Height, immediate);
            }
        }

        private void PopulateResolutions(ResolutionConfig preferGame, ResolutionConfig preferDesktop)
        {
            _isPopulating = true;
            try
            {
                _options = DisplayHelper.GetGroupedOptions();
                _is2KMonitor = DisplayHelper.Is2KOrHigherMonitor(_options);
                var cur = DisplayHelper.GetCurrentMode();

                _btnAddPresets.Text = _is2KMonitor
                    ? "一键写入 N卡 2K 拉伸分辨率 (2304/2240/2160/2048×1440)"
                    : "一键写入 N卡 1080p 拉伸分辨率 (1728/1680/1620/1440×1080)";
                _btnRestorePresets.Enabled = File.Exists(NvidiaModesManager.GetBackupPath(_appDir));

                _cmbGameRes.Items.Clear();
                _cmbDesktopRes.Items.Clear();
                foreach (var opt in _options)
                {
                    _cmbGameRes.Items.Add(opt);
                    _cmbDesktopRes.Items.Add(opt);
                }

                uint deskW = (preferDesktop != null && preferDesktop.Width > 0) ? preferDesktop.Width : cur.dmPelsWidth;
                uint deskH = (preferDesktop != null && preferDesktop.Height > 0) ? preferDesktop.Height : cur.dmPelsHeight;
                uint deskHz = (preferDesktop != null && preferDesktop.RefreshRate > 0) ? preferDesktop.RefreshRate : cur.dmDisplayFrequency;
                SelectResolution(_cmbDesktopRes, _cmbDesktopHz, deskW, deskH, deskHz);

                if (preferGame != null && preferGame.Width > 0)
                {
                    SelectResolution(_cmbGameRes, _cmbGameHz, preferGame.Width, preferGame.Height, preferGame.RefreshRate);
                }
                else
                {
                    var popular = _options.FirstOrDefault(o => o.Width == 2304 && o.Height == 1440)
                                  ?? _options.FirstOrDefault(o => o.Label.Contains("热门拉伸"));
                    if (popular != null)
                        SelectResolution(_cmbGameRes, _cmbGameHz, popular.Width, popular.Height, popular.RefreshRates[0]);
                    else
                        SelectResolution(_cmbGameRes, _cmbGameHz, cur.dmPelsWidth, cur.dmPelsHeight, cur.dmDisplayFrequency);
                }
            }
            finally
            {
                _isPopulating = false;
            }
            RefreshStretchPreview(true);
        }

        private void SelectResolution(ComboBox cmbRes, ComboBox cmbHz, uint w, uint h, uint hz)
        {
            int idx = _options.FindIndex(o => o.Width == w && o.Height == h);
            if (idx < 0 && _options.Count > 0) idx = 0;
            if (idx >= 0)
            {
                cmbRes.SelectedIndex = idx;
                FillRefreshRates(cmbRes, cmbHz, hz);
            }
        }

        private void FillRefreshRates(ComboBox cmbRes, ComboBox cmbHz, uint preferHz)
        {
            cmbHz.Items.Clear();
            var opt = cmbRes.SelectedItem as ResolutionOption;
            if (opt == null) return;
            foreach (uint rate in opt.RefreshRates)
            {
                cmbHz.Items.Add(rate + "Hz");
            }
            if (cmbHz.Items.Count > 0)
            {
                int idx = preferHz > 0 ? opt.RefreshRates.IndexOf(preferHz) : 0;
                cmbHz.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private static ResolutionConfig GetSelectedRes(ComboBox cmbRes, ComboBox cmbHz)
        {
            var opt = cmbRes.SelectedItem as ResolutionOption;
            if (opt == null) return null;
            uint hz = opt.RefreshRates.Count > 0 ? opt.RefreshRates[0] : 0;
            if (cmbHz.SelectedIndex >= 0 && cmbHz.SelectedIndex < opt.RefreshRates.Count)
                hz = opt.RefreshRates[cmbHz.SelectedIndex];
            return new ResolutionConfig { Width = opt.Width, Height = opt.Height, RefreshRate = hz };
        }

        private void OnAddPresetsClick(object sender, EventArgs e)
        {
            string[] presets = _is2KMonitor ? NvidiaModesManager.Presets2K : NvidiaModesManager.Presets1080P;
            bool allPresent = true;
            foreach (string p in presets)
            {
                var parts = p.Split('x');
                uint pw = uint.Parse(parts[0]);
                uint ph = uint.Parse(parts[1]);
                if (!_options.Any(o => o.Width == pw && o.Height == ph))
                {
                    allPresent = false;
                    break;
                }
            }

            if (allPresent)
            {
                MessageBox.Show(
                    "你的电脑目前已经支持全部预设拉伸分辨率（" + string.Join("、", presets) + "），直接在上方下拉框选择即可！",
                    "无需重复写入",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (!NvidiaModesManager.HasNvidiaAdapter())
            {
                MessageBox.Show(
                    "未检测到 NVIDIA 显卡驱动，本一键写入功能仅适用于 NVIDIA 显卡。\n如果你使用 AMD 或 Intel 显卡，请在对应显卡控制面板中添加自定义分辨率后点【刷新列表】。",
                    "未检测到 N 卡",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string listText = _is2KMonitor
                ? "  • 2304 × 1440  (16:10 轻度拉伸)\n  • 2240 × 1440  (14:9 拉伸)\n  • 2160 × 1440  (3:2 中度拉伸)\n  • 2048 × 1440  (偏方拉伸)"
                : "  • 1728 × 1080  (16:10 轻度拉伸)\n  • 1680 × 1080  (拉伸)\n  • 1620 × 1080  (3:2 中度拉伸)\n  • 1440 × 1080  (4:3 重度拉伸)";

            var confirm = MessageBox.Show(
                "即将把以下常用三角洲拉伸分辨率写入你的 NVIDIA 显卡驱动：\n\n" + listText + "\n\n" +
                "注意事项：\n" +
                "1. 接下来会弹出管理员权限确认窗口，请点【是】\n" +
                "2. 写入完成后屏幕会黑屏刷新 2 秒左右（重启显卡驱动，属正常现象）\n" +
                "3. 写入前会自动备份原始配置，随时可点【还原默认】恢复原样\n\n" +
                "是否立即写入？",
                "一键写入 NVIDIA 拉伸分辨率",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            string modeArg = _is2KMonitor ? "--install-nv-2k" : "--install-nv-1080";
            if (RunElevatedHelper(modeArg))
            {
                Thread.Sleep(1200);
                var preferGame = _is2KMonitor
                    ? new ResolutionConfig { Width = 2304, Height = 1440, RefreshRate = 0 }
                    : new ResolutionConfig { Width = 1728, Height = 1080, RefreshRate = 0 };
                PopulateResolutions(preferGame, GetSelectedRes(_cmbDesktopRes, _cmbDesktopHz));
            }
        }

        private void OnRestorePresetsClick(object sender, EventArgs e)
        {
            if (!File.Exists(NvidiaModesManager.GetBackupPath(_appDir)))
            {
                MessageBox.Show("当前没有可还原的备份。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                "即将还原一键写入前的 NVIDIA 原始分辨率列表，期间会弹出管理员确认并刷新显卡驱动（黑屏约 2 秒）。\n\n是否继续？",
                "还原默认分辨率列表",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            if (RunElevatedHelper("--restore-nv"))
            {
                Thread.Sleep(1200);
                PopulateResolutions(GetSelectedRes(_cmbGameRes, _cmbGameHz), GetSelectedRes(_cmbDesktopRes, _cmbDesktopHz));
            }
        }

        private bool RunElevatedHelper(string arg)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = _exePath,
                    Arguments = arg,
                    WorkingDirectory = _appDir,
                    UseShellExecute = true,
                    Verb = "runas"
                };
                using (var proc = Process.Start(psi))
                {
                    if (proc != null)
                    {
                        proc.WaitForExit();
                        return proc.ExitCode == 0;
                    }
                }
            }
            catch (Win32Exception ex)
            {
                if (ex.NativeErrorCode == 1223)
                    MessageBox.Show("你取消了管理员权限授权，未进行修改。", "已取消", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("无法启动管理员权限进程：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("执行失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private void OnPreviewClick(object sender, EventArgs e)
        {
            var target = GetSelectedRes(_cmbGameRes, _cmbGameHz);
            if (target == null) return;

            var before = DisplayHelper.GetCurrentMode();
            string detail;
            int ret = DisplayHelper.SetResolution(target.Width, target.Height, target.RefreshRate, out detail);
            if (ret != 0)
            {
                MessageBox.Show(detail, "预览失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new PreviewDialog(target.Width, target.Height, target.RefreshRate, _theme))
            {
                dlg.ShowDialog(this);
            }

            string restoreDetail;
            DisplayHelper.SetResolution(before.dmPelsWidth, before.dmPelsHeight, before.dmDisplayFrequency, out restoreDetail);
        }

        private void OnHelpClick(object sender, EventArgs e)
        {
            string msg =
                "如果你切换拉伸分辨率后发现屏幕【左右两边有黑边】，只需在 NVIDIA 控制面板设置一次：\n\n" +
                "1. 打开【NVIDIA 控制面板】\n" +
                "2. 左侧点击【显示】→【调整桌面尺寸和位置】\n" +
                "3. 缩放模式选择【全屏】\n" +
                "4. 对以下项目执行缩放选择【GPU】（并建议勾选“覆盖由游戏和程序设置的缩放模式”）\n" +
                "5. 点击右下角【应用】即可！\n\n" +
                "（注：游戏内画面设置建议使用“无边框窗口”或“全屏”）\n\n" +
                "是否现在为你打开 NVIDIA 控制面板？";

            var dr = MessageBox.Show(msg, "全屏拉伸防黑边设置说明", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dr == DialogResult.Yes)
            {
                TryOpenNvidiaControlPanel();
            }
        }

        private static void TryOpenNvidiaControlPanel()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = @"shell:AppsFolder\NVIDIACorp.NVIDIAControlPanel_56jybvy8sckqj!NVIDIACorp.NVIDIAControlPanel",
                    UseShellExecute = true
                });
            }
            catch
            {
                try { Process.Start("nvcplui.exe"); }
                catch
                {
                    MessageBox.Show("未自动找到 NVIDIA 控制面板，请直接在桌面空白处右键打开。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            SelectedGameResolution = GetSelectedRes(_cmbGameRes, _cmbGameHz);
            SelectedDesktopResolution = GetSelectedRes(_cmbDesktopRes, _cmbDesktopHz);
            if (SelectedGameResolution == null || SelectedDesktopResolution == null)
            {
                MessageBox.Show("请先选择有效的游戏分辨率和桌面分辨率。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AutoStartEnabled = _tglAutoStart.Checked;
            NotificationsEnabled = _tglNotify.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class TrayAppContext : ApplicationContext
    {
        private readonly string _appDir;
        private readonly string _exePath;
        private readonly string _configPath;
        private readonly string _logPath;
        private readonly string _startupShortcutPath;

        private AppConfig _config;
        private NotifyIcon _notifyIcon;
        private ToolStripMenuItem _menuStatus;
        private ToolStripMenuItem _menuToGame;
        private ToolStripMenuItem _menuToDesktop;
        private ToolStripMenuItem _menuAutoMonitor;
        private ToolStripMenuItem _menuAutoStart;
        private System.Windows.Forms.Timer _timer;
        private SettingsForm _openSettingsForm;

        private Icon _iconIdle;
        private Icon _iconGame;
        private Icon _iconPaused;

        private bool _monitoringEnabled = true;
        private bool _isInGameMode = false;
        private bool _hasSeenGameWindow = false;
        private DateTime? _windowClosedAt = null;
        private DateTime? _gameExitDetectedAt = null;
        private HashSet<int> _shuttingDownPids = new HashSet<int>();
        private bool _initialized = false;

        public bool Initialized { get { return _initialized; } }

        public TrayAppContext()
        {
            _exePath = Assembly.GetExecutingAssembly().Location;
            _appDir = Path.GetDirectoryName(_exePath);
            _configPath = Path.Combine(_appDir, "config.json");
            _logPath = Path.Combine(_appDir, "switcher.log");

            string startupDir = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            if (string.IsNullOrWhiteSpace(startupDir))
            {
                string appData = Environment.GetEnvironmentVariable("APPDATA");
                if (!string.IsNullOrWhiteSpace(appData))
                    startupDir = Path.Combine(appData, @"Microsoft\Windows\Start Menu\Programs\Startup");
            }
            _startupShortcutPath = string.IsNullOrWhiteSpace(startupDir)
                ? string.Empty
                : Path.Combine(startupDir, "DeltaForceResSwitcher.lnk");

            bool needFirstSetup = !TryLoadConfig(out _config);
            if (needFirstSetup)
            {
                _config = CreateDefaultConfig();
                using (var form = new SettingsForm(_config, true, IsAutoStartEnabled(), _appDir, _exePath))
                {
                    if (form.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                    ApplySettingsFromForm(form);
                }
            }

            _iconIdle = CreateStatusIcon(Color.FromArgb(0, 103, 192));
            _iconGame = CreateStatusIcon(Color.FromArgb(46, 160, 67));
            _iconPaused = CreateStatusIcon(Color.FromArgb(120, 128, 140));

            InitTray();

            WriteLog("========== 三角洲自动切分辨率工具已启动 ==========");
            WriteLog("监控进程: " + string.Join(", ", _config.ProcessNames));
            WriteLog(string.Format("游戏分辨率: {0}x{1} @ {2}Hz | 桌面分辨率: {3}x{4} @ {5}Hz",
                _config.GameResolution.Width, _config.GameResolution.Height, _config.GameResolution.RefreshRate,
                _config.DesktopResolution.Width, _config.DesktopResolution.Height, _config.DesktopResolution.RefreshRate));

            bool hasWindow;
            var initPids = GetGameProcessState(out hasWindow);
            if (initPids.Count > 0)
            {
                _isInGameMode = true;
                _hasSeenGameWindow = hasWindow;
                WriteLog("启动时检测到三角洲行动已在运行，立即应用游戏分辨率");
                ApplyResolution(_config.GameResolution, "启动时检测");
            }

            UpdateUiState();

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = Math.Max(200, _config.PollIntervalMs);
            _timer.Tick += OnTimerTick;
            _timer.Start();

            ShowTip("三角洲自动切分辨率",
                string.Format("已在后台监控，启动三角洲将自动切换为 {0}×{1}。双击托盘图标可随时修改。",
                    _config.GameResolution.Width, _config.GameResolution.Height),
                ToolTipIcon.Info);

            _initialized = true;
        }

        private static AppConfig CreateDefaultConfig()
        {
            var cur = DisplayHelper.GetCurrentMode();
            return new AppConfig
            {
                Configured = false,
                DarkTheme = false,
                ProcessNames = new List<string> { "DeltaForceClient-Win64-Shipping" },
                GameResolution = new ResolutionConfig { Width = 0, Height = 0, RefreshRate = 0 },
                DesktopResolution = new ResolutionConfig
                {
                    Width = cur.dmPelsWidth,
                    Height = cur.dmPelsHeight,
                    RefreshRate = cur.dmDisplayFrequency
                },
                PollIntervalMs = 500,
                ExitConfirmSeconds = 0,
                ShowNotifications = true
            };
        }

        private bool TryLoadConfig(out AppConfig cfg)
        {
            cfg = null;
            if (!File.Exists(_configPath)) return false;
            try
            {
                string json = File.ReadAllText(_configPath, Encoding.UTF8);
                var serializer = new JavaScriptSerializer();
                var parsed = serializer.Deserialize<AppConfig>(json);
                if (parsed == null || parsed.GameResolution == null || parsed.DesktopResolution == null)
                    return false;
                if (parsed.GameResolution.Width == 0 || parsed.DesktopResolution.Width == 0)
                    return false;
                if (parsed.ProcessNames == null || parsed.ProcessNames.Count == 0)
                    parsed.ProcessNames = new List<string> { "DeltaForceClient-Win64-Shipping" };
                if (parsed.PollIntervalMs < 200) parsed.PollIntervalMs = 500;
                if (parsed.ExitConfirmSeconds < 0) parsed.ExitConfirmSeconds = 0;
                parsed.Configured = true;
                cfg = parsed;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void SaveConfig()
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"Configured\": true,");
            sb.AppendLine("  \"DarkTheme\": " + (_config.DarkTheme ? "true" : "false") + ",");
            sb.AppendLine("  \"ProcessNames\": [");
            for (int i = 0; i < _config.ProcessNames.Count; i++)
            {
                string comma = i < _config.ProcessNames.Count - 1 ? "," : "";
                sb.AppendLine("    \"" + _config.ProcessNames[i].Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"" + comma);
            }
            sb.AppendLine("  ],");
            sb.AppendLine("  \"GameResolution\": {");
            sb.AppendLine("    \"Width\": " + _config.GameResolution.Width + ",");
            sb.AppendLine("    \"Height\": " + _config.GameResolution.Height + ",");
            sb.AppendLine("    \"RefreshRate\": " + _config.GameResolution.RefreshRate);
            sb.AppendLine("  },");
            sb.AppendLine("  \"DesktopResolution\": {");
            sb.AppendLine("    \"Width\": " + _config.DesktopResolution.Width + ",");
            sb.AppendLine("    \"Height\": " + _config.DesktopResolution.Height + ",");
            sb.AppendLine("    \"RefreshRate\": " + _config.DesktopResolution.RefreshRate);
            sb.AppendLine("  },");
            sb.AppendLine("  \"PollIntervalMs\": " + _config.PollIntervalMs + ",");
            sb.AppendLine("  \"ExitConfirmSeconds\": " + _config.ExitConfirmSeconds + ",");
            sb.AppendLine("  \"ShowNotifications\": " + (_config.ShowNotifications ? "true" : "false"));
            sb.AppendLine("}");
            File.WriteAllText(_configPath, sb.ToString(), new UTF8Encoding(false));
        }

        private void ApplySettingsFromForm(SettingsForm form)
        {
            _config.Configured = true;
            _config.DarkTheme = form.DarkThemeEnabled;
            _config.GameResolution = form.SelectedGameResolution;
            _config.DesktopResolution = form.SelectedDesktopResolution;
            _config.ShowNotifications = form.NotificationsEnabled;
            SaveConfig();
            try
            {
                SetAutoStart(form.AutoStartEnabled);
            }
            catch (Exception ex)
            {
                WriteLog("设置开机自启失败: " + ex.Message);
            }
        }

        private void OpenSettingsWindow()
        {
            if (_openSettingsForm != null && !_openSettingsForm.IsDisposed)
            {
                _openSettingsForm.Activate();
                return;
            }

            using (var form = new SettingsForm(_config, false, IsAutoStartEnabled(), _appDir, _exePath))
            {
                _openSettingsForm = form;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    ApplySettingsFromForm(form);
                    UpdateResolutionMenuLabels();
                    _menuAutoStart.Checked = IsAutoStartEnabled();
                    WriteLog(string.Format("用户更新了分辨率设置 -> 游戏: {0}x{1}@{2}Hz | 桌面: {3}x{4}@{5}Hz",
                        _config.GameResolution.Width, _config.GameResolution.Height, _config.GameResolution.RefreshRate,
                        _config.DesktopResolution.Width, _config.DesktopResolution.Height, _config.DesktopResolution.RefreshRate));

                    if (_isInGameMode && _monitoringEnabled)
                    {
                        ApplyResolution(_config.GameResolution, "设置更新-游戏运行中");
                    }
                    UpdateUiState();
                    ShowTip("设置已保存",
                        string.Format("下次启动三角洲将自动切换为 {0}×{1} @ {2}Hz。",
                            _config.GameResolution.Width, _config.GameResolution.Height, _config.GameResolution.RefreshRate),
                        ToolTipIcon.Info);
                }
                _openSettingsForm = null;
            }
        }

        private bool IsAutoStartEnabled()
        {
            return !string.IsNullOrEmpty(_startupShortcutPath) && File.Exists(_startupShortcutPath);
        }

        private void InitTray()
        {
            var menu = new ContextMenuStrip();

            _menuStatus = new ToolStripMenuItem("状态：监控中") { Enabled = false };

            var menuSettings = new ToolStripMenuItem("修改分辨率设置...");
            menuSettings.Font = new Font(menuSettings.Font, FontStyle.Bold);
            menuSettings.Click += (s, e) => OpenSettingsWindow();

            _menuToGame = new ToolStripMenuItem();
            _menuToDesktop = new ToolStripMenuItem();
            UpdateResolutionMenuLabels();

            _menuToGame.Click += (s, e) =>
            {
                ApplyResolution(_config.GameResolution, "手动切换-游戏");
                UpdateUiState();
            };

            _menuToDesktop.Click += (s, e) =>
            {
                ApplyResolution(_config.DesktopResolution, "手动切换-桌面");
                UpdateUiState();
            };

            _menuAutoMonitor = new ToolStripMenuItem("启用自动监控") { Checked = true };
            _menuAutoMonitor.Click += (s, e) =>
            {
                _monitoringEnabled = !_monitoringEnabled;
                _menuAutoMonitor.Checked = _monitoringEnabled;
                WriteLog("自动监控已" + (_monitoringEnabled ? "开启" : "暂停"));
                UpdateUiState();
            };

            _menuAutoStart = new ToolStripMenuItem("开机自动启动")
            {
                Checked = IsAutoStartEnabled()
            };
            _menuAutoStart.Click += (s, e) =>
            {
                bool enable = !_menuAutoStart.Checked;
                try
                {
                    SetAutoStart(enable);
                    _menuAutoStart.Checked = enable;
                }
                catch (Exception ex)
                {
                    WriteLog("设置开机自启失败: " + ex.Message);
                    MessageBox.Show("设置开机自启失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            var menuOpenLog = new ToolStripMenuItem("查看运行日志 (switcher.log)");
            menuOpenLog.Click += (s, e) =>
            {
                if (!File.Exists(_logPath)) File.WriteAllText(_logPath, string.Empty, Encoding.UTF8);
                Process.Start("notepad.exe", "\"" + _logPath + "\"");
            };

            var menuExit = new ToolStripMenuItem("退出程序");
            menuExit.Click += (s, e) => ExitThread();

            menu.Items.Add(_menuStatus);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(menuSettings);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_menuToGame);
            menu.Items.Add(_menuToDesktop);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_menuAutoMonitor);
            menu.Items.Add(_menuAutoStart);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(menuOpenLog);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(menuExit);

            _notifyIcon = new NotifyIcon
            {
                Icon = _iconIdle,
                Text = "三角洲自动切分辨率 - 监控中",
                ContextMenuStrip = menu,
                Visible = true
            };
            _notifyIcon.DoubleClick += (s, e) => OpenSettingsWindow();
        }

        private void UpdateResolutionMenuLabels()
        {
            _menuToGame.Text = string.Format("立即切换为游戏分辨率 ({0}x{1} @ {2}Hz)",
                _config.GameResolution.Width, _config.GameResolution.Height, _config.GameResolution.RefreshRate);
            _menuToDesktop.Text = string.Format("立即切换为桌面分辨率 ({0}x{1} @ {2}Hz)",
                _config.DesktopResolution.Width, _config.DesktopResolution.Height, _config.DesktopResolution.RefreshRate);
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (!_monitoringEnabled) return;

            bool hasWindow;
            var currentPids = GetGameProcessState(out hasWindow);

            // Clean up PIDs that have finished shutting down
            if (_shuttingDownPids.Count > 0)
            {
                _shuttingDownPids.RemoveWhere(pid => !currentPids.Contains(pid));
            }

            // Active PIDs exclude any old instance already shutting down
            var activePids = new HashSet<int>();
            foreach (int pid in currentPids)
            {
                if (!_shuttingDownPids.Contains(pid))
                    activePids.Add(pid);
            }

            if (activePids.Count > 0)
            {
                _gameExitDetectedAt = null;
                if (!_isInGameMode)
                {
                    _isInGameMode = true;
                    _hasSeenGameWindow = hasWindow;
                    _windowClosedAt = null;
                    WriteLog("检测到三角洲行动已启动，准备切换为游戏分辨率...");
                    ApplyResolution(_config.GameResolution, "游戏启动");
                    UpdateUiState();
                }
                else if (hasWindow)
                {
                    _hasSeenGameWindow = true;
                    _windowClosedAt = null;
                }
                else if (_hasSeenGameWindow)
                {
                    // Game window closed while process is still cleaning up in background
                    if (_windowClosedAt == null)
                    {
                        _windowClosedAt = DateTime.UtcNow;
                    }
                    else if ((DateTime.UtcNow - _windowClosedAt.Value).TotalSeconds >= 0.8)
                    {
                        foreach (int pid in activePids) _shuttingDownPids.Add(pid);
                        _isInGameMode = false;
                        _hasSeenGameWindow = false;
                        _windowClosedAt = null;
                        _gameExitDetectedAt = null;
                        WriteLog("检测到三角洲窗口已关闭，立即恢复桌面分辨率...");
                        ApplyResolution(_config.DesktopResolution, "游戏窗口关闭");
                        UpdateUiState();
                    }
                }
            }
            else if (_isInGameMode)
            {
                _windowClosedAt = null;
                if (_config.ExitConfirmSeconds <= 0.0)
                {
                    _isInGameMode = false;
                    _hasSeenGameWindow = false;
                    _gameExitDetectedAt = null;
                    WriteLog("检测到三角洲行动已退出，立即恢复桌面分辨率...");
                    ApplyResolution(_config.DesktopResolution, "游戏退出");
                    UpdateUiState();
                }
                else if (_gameExitDetectedAt == null)
                {
                    _gameExitDetectedAt = DateTime.UtcNow;
                }
                else if ((DateTime.UtcNow - _gameExitDetectedAt.Value).TotalSeconds >= _config.ExitConfirmSeconds)
                {
                    _isInGameMode = false;
                    _hasSeenGameWindow = false;
                    _gameExitDetectedAt = null;
                    WriteLog("检测到三角洲行动已退出，准备恢复桌面分辨率...");
                    ApplyResolution(_config.DesktopResolution, "游戏退出");
                    UpdateUiState();
                }
            }
        }

        private HashSet<int> GetGameProcessState(out bool anyHasMainWindow)
        {
            anyHasMainWindow = false;
            var pids = new HashSet<int>();
            foreach (string rawName in _config.ProcessNames)
            {
                if (string.IsNullOrWhiteSpace(rawName)) continue;
                string cleanName = rawName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                    ? rawName.Substring(0, rawName.Length - 4)
                    : rawName;

                Process[] procs = Process.GetProcessesByName(cleanName);
                foreach (var p in procs)
                {
                    try
                    {
                        pids.Add(p.Id);
                        if (!anyHasMainWindow && p.MainWindowHandle != IntPtr.Zero)
                            anyHasMainWindow = true;
                    }
                    catch { }
                    finally
                    {
                        p.Dispose();
                    }
                }
            }
            return pids;
        }

        private void ApplyResolution(ResolutionConfig target, string reason)
        {
            string detail;
            int ret = DisplayHelper.SetResolution(target.Width, target.Height, target.RefreshRate, out detail);
            WriteLog("[" + reason + "] " + detail);
            if (ret == 0)
                ShowTip("三角洲自动切分辨率", detail, ToolTipIcon.Info);
            else
                ShowTip("分辨率切换失败", detail, ToolTipIcon.Warning);
        }

        private void UpdateUiState()
        {
            var cur = DisplayHelper.GetCurrentMode();
            string resStr = string.Format("{0}x{1}@{2}Hz", cur.dmPelsWidth, cur.dmPelsHeight, cur.dmDisplayFrequency);

            if (!_monitoringEnabled)
            {
                _notifyIcon.Icon = _iconPaused;
                SetTrayText("三角洲自动切分辨率 - 已暂停 (" + resStr + ")");
                _menuStatus.Text = "状态：已暂停自动监控 (" + resStr + ")";
            }
            else if (_isInGameMode)
            {
                _notifyIcon.Icon = _iconGame;
                SetTrayText("三角洲运行中 (" + resStr + ")");
                _menuStatus.Text = "状态：三角洲运行中 (" + resStr + ")";
            }
            else
            {
                _notifyIcon.Icon = _iconIdle;
                SetTrayText("三角洲自动切分辨率 - 监控中 (" + resStr + ")");
                _menuStatus.Text = "状态：监控中 - 等待启动 (" + resStr + ")";
            }
        }

        private void SetTrayText(string text)
        {
            _notifyIcon.Text = text.Length > 63 ? text.Substring(0, 63) : text;
        }

        private void ShowTip(string title, string text, ToolTipIcon icon)
        {
            if (_config != null && _config.ShowNotifications && _notifyIcon != null)
            {
                _notifyIcon.ShowBalloonTip(2500, title, text, icon);
            }
        }

        private void SetAutoStart(bool enable)
        {
            if (string.IsNullOrEmpty(_startupShortcutPath))
                throw new InvalidOperationException("无法获取 Windows 启动文件夹路径");

            if (enable)
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(shellType);
                try
                {
                    object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { _startupShortcutPath });
                    Type scType = shortcut.GetType();
                    scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { _exePath });
                    scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { _appDir });
                    scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { "Delta Force Auto Resolution Switcher" });
                    scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
                    Marshal.FinalReleaseComObject(shortcut);
                }
                finally
                {
                    Marshal.FinalReleaseComObject(shell);
                }
                WriteLog("已开启开机自动启动: " + _startupShortcutPath);
            }
            else
            {
                if (File.Exists(_startupShortcutPath))
                {
                    File.Delete(_startupShortcutPath);
                    WriteLog("已取消开机自动启动");
                }
            }
        }

        private void WriteLog(string message)
        {
            string line = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}", DateTime.Now, message);
            try
            {
                File.AppendAllText(_logPath, line + Environment.NewLine, Encoding.UTF8);
                var fi = new FileInfo(_logPath);
                if (fi.Exists && fi.Length > 204800)
                {
                    var lines = File.ReadAllLines(_logPath, Encoding.UTF8);
                    int skip = Math.Max(0, lines.Length - 200);
                    var tail = new string[lines.Length - skip];
                    Array.Copy(lines, skip, tail, 0, tail.Length);
                    File.WriteAllLines(_logPath, tail, Encoding.UTF8);
                }
            }
            catch { }
        }

        private static Icon CreateStatusIcon(Color bgColor)
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            using (var brush = new SolidBrush(bgColor))
            using (var pen = new Pen(Color.White, 2.5f))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.FillEllipse(brush, 2, 2, 28, 28);
                g.DrawRectangle(pen, 8, 9, 16, 11);
                g.DrawLine(pen, 12, 23, 20, 23);
                g.DrawLine(pen, 16, 20, 16, 23);

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    return (Icon)Icon.FromHandle(hIcon).Clone();
                }
                finally
                {
                    DisplayHelper.DestroyIcon(hIcon);
                }
            }
        }

        protected override void ExitThreadCore()
        {
            WriteLog("程序已退出");
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
                _notifyIcon = null;
            }
            if (_iconIdle != null) { _iconIdle.Dispose(); _iconIdle = null; }
            if (_iconGame != null) { _iconGame.Dispose(); _iconGame = null; }
            if (_iconPaused != null) { _iconPaused.Dispose(); _iconPaused = null; }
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
                    MessageBox.Show(msg, code == 0 ? "写入完成" : "写入失败",
                        MessageBoxButtons.OK, code == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    return code;
                }
                if (cmd == "--restore-nv")
                {
                    string msg;
                    int code = NvidiaModesManager.RestoreBackupElevated(appDir, out msg);
                    MessageBox.Show(msg, code == 0 ? "还原完成" : "还原失败",
                        MessageBoxButtons.OK, code == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    return code;
                }
            }

            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\DeltaForceResSwitcher_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(
                        "三角洲自动切分辨率工具已在后台运行。\n请双击屏幕右下角系统托盘图标修改设置。",
                        "三角洲自动切分辨率",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return 0;
                }

                try
                {
                    var ctx = new TrayAppContext();
                    if (ctx.Initialized)
                    {
                        Application.Run(ctx);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "启动失败：" + ex.Message,
                        "三角洲自动切分辨率 - 错误",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return 1;
                }
            }
            return 0;
        }
    }
}
