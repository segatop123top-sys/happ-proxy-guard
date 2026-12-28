using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HappProxyGuard
{
    internal sealed class RoundedPanel : Panel
    {
        private int _cornerRadius;
        private Color _fillColor;
        private Color _borderColor;
        private int _borderThickness;

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; Invalidate(); }
        }

        public Color FillColor
        {
            get { return _fillColor; }
            set { _fillColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        public int BorderThickness
        {
            get { return _borderThickness; }
            set { _borderThickness = value; Invalidate(); }
        }

        public RoundedPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.ResizeRedraw,
                true
            );
            BackColor = Color.Transparent;
            _cornerRadius = 16;
            _fillColor = Theme.Panel;
            _borderColor = Theme.Border;
            _borderThickness = 1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.RoundedRect(bounds, _cornerRadius))
            using (SolidBrush fill = new SolidBrush(_fillColor))
            {
                e.Graphics.FillPath(fill, path);
                if (_borderThickness > 0)
                {
                    using (Pen pen = new Pen(_borderColor, _borderThickness))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
        }
    }

    internal sealed class RoundedButton : Control
    {
        private bool _hover;
        private bool _pressed;
        private int _cornerRadius;
        private Color _fillColor;
        private Color _hoverColor;
        private Color _pressedColor;
        private Color _textColor;
        private Color _borderColor;
        private int _borderThickness;

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; Invalidate(); }
        }

        public Color FillColor
        {
            get { return _fillColor; }
            set { _fillColor = value; Invalidate(); }
        }

        public Color HoverColor
        {
            get { return _hoverColor; }
            set { _hoverColor = value; Invalidate(); }
        }

        public Color PressedColor
        {
            get { return _pressedColor; }
            set { _pressedColor = value; Invalidate(); }
        }

        public Color TextColor
        {
            get { return _textColor; }
            set { _textColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        public int BorderThickness
        {
            get { return _borderThickness; }
            set { _borderThickness = value; Invalidate(); }
        }

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true
            );
            TabStop = true;
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.PushButton;
            Size = new Size(140, 42);
            _cornerRadius = 11;
            _fillColor = Theme.ButtonDark;
            _hoverColor = Theme.ButtonDarkHover;
            _pressedColor = Theme.ButtonDarkPressed;
            _textColor = Theme.Text;
            _borderColor = Theme.Border;
            _borderThickness = 1;
        }

        public void PerformClick()
        {
            if (Enabled)
            {
                OnClick(EventArgs.Empty);
            }
        }

        protected override AccessibleObject CreateAccessibilityInstance()
        {
            return new RoundedButtonAccessibleObject(this);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color fill = !Enabled
                ? Color.FromArgb(30, 42, 62)
                : (_pressed ? _pressedColor : (_hover ? _hoverColor : _fillColor));
            Color textColor = !Enabled ? Theme.Muted : _textColor;
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.RoundedRect(bounds, _cornerRadius))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                e.Graphics.FillPath(brush, path);
                if (_borderThickness > 0)
                {
                    using (Pen pen = new Pen(Focused ? Theme.Accent : _borderColor, Focused ? 2 : _borderThickness))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }

            TextFormatFlags flags =
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(2, 0, Width - 4, Height), textColor, flags);
        }

        private sealed class RoundedButtonAccessibleObject : Control.ControlAccessibleObject
        {
            private readonly RoundedButton _owner;

            public RoundedButtonAccessibleObject(RoundedButton owner) : base(owner)
            {
                _owner = owner;
            }

            public override AccessibleRole Role
            {
                get { return AccessibleRole.PushButton; }
            }

            public override string Name
            {
                get
                {
                    return string.IsNullOrEmpty(_owner.AccessibleName) ? _owner.Text : _owner.AccessibleName;
                }
            }

            public override string DefaultAction
            {
                get { return "Нажать"; }
            }

            public override void DoDefaultAction()
            {
                _owner.PerformClick();
            }
        }
    }

    internal sealed class ToggleSwitch : Control
    {
        private bool _checked;

        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    OnCheckedChanged(EventArgs.Empty);
                }
            }
        }

        public ToggleSwitch()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true
            );
            TabStop = true;
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.CheckButton;
            Size = new Size(46, 26);
        }

        public void Toggle()
        {
            Checked = !Checked;
        }

        protected override AccessibleObject CreateAccessibilityInstance()
        {
            return new ToggleSwitchAccessibleObject(this);
        }

        protected override void OnClick(EventArgs e)
        {
            Toggle();
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                Checked = !Checked;
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        private void OnCheckedChanged(EventArgs e)
        {
            EventHandler handler = CheckedChanged;
            if (handler != null) handler(this, e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int radius = Height / 2;
            Rectangle track = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.RoundedRect(track, radius))
            using (SolidBrush brush = new SolidBrush(_checked ? Theme.Accent : Color.FromArgb(48, 66, 94)))
            {
                e.Graphics.FillPath(brush, path);
                using (Pen pen = new Pen(_checked ? Theme.Accent : Theme.Border, 1))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }

            int knob = Height - 6;
            int knobX = _checked ? Width - knob - 3 : 3;
            using (SolidBrush knobBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
            {
                e.Graphics.FillEllipse(knobBrush, knobX, 3, knob, knob);
            }
        }

        private sealed class ToggleSwitchAccessibleObject : Control.ControlAccessibleObject
        {
            private readonly ToggleSwitch _owner;

            public ToggleSwitchAccessibleObject(ToggleSwitch owner) : base(owner)
            {
                _owner = owner;
            }

            public override AccessibleRole Role
            {
                get { return AccessibleRole.CheckButton; }
            }

            public override string Name
            {
                get
                {
                    return string.IsNullOrEmpty(_owner.AccessibleName) ? _owner.Text : _owner.AccessibleName;
                }
            }

            public override AccessibleStates State
            {
                get
                {
                    AccessibleStates state = base.State;
                    if (_owner.Checked) state |= AccessibleStates.Checked;
                    else state &= ~AccessibleStates.Checked;
                    return state;
                }
            }

            public override string DefaultAction
            {
                get { return "Переключить"; }
            }

            public override void DoDefaultAction()
            {
                _owner.Toggle();
            }
        }
    }

    internal sealed class StatusOrb : Control
    {
        private Color _color;
        private Timer _timer;
        private float _phase;

        public StatusOrb()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.ResizeRedraw,
                true
            );
            BackColor = Color.Transparent;
            Size = new Size(64, 64);
            _color = Theme.Warning;
            _timer = new Timer();
            _timer.Interval = 50;
            _timer.Tick += delegate
            {
                _phase += 0.12f;
                if (_phase > (float)(Math.PI * 2)) _phase -= (float)(Math.PI * 2);
                Invalidate();
            };
            _timer.Start();
        }

        public void SetColor(Color color)
        {
            _color = color;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float width = ClientSize.Width;
            float height = ClientSize.Height;
            float size = Math.Min(width, height);
            float cx = width / 2f;
            float cy = height / 2f;
            float pulse = (float)(Math.Sin(_phase) * 0.5 + 0.5);

            RectangleF glowRect = new RectangleF(
                cx - size * 0.48f,
                cy - size * 0.48f,
                size * 0.96f,
                size * 0.96f
            );
            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(glowRect);
                using (PathGradientBrush glow = new PathGradientBrush(glowPath))
                {
                    glow.CenterColor = Color.FromArgb((int)(70 + 55 * pulse), _color);
                    glow.SurroundColors = new Color[] { Color.FromArgb(0, _color) };
                    e.Graphics.FillPath(glow, glowPath);
                }
            }

            float radius = size * 0.27f;
            using (SolidBrush fill = new SolidBrush(_color))
            {
                e.Graphics.FillEllipse(fill, cx - radius, cy - radius, radius * 2f, radius * 2f);
            }
            using (Pen ring = new Pen(Color.FromArgb(150, Color.White), 1.5f))
            {
                e.Graphics.DrawEllipse(ring, cx - radius, cy - radius, radius * 2f, radius * 2f);
            }
            using (SolidBrush shine = new SolidBrush(Color.FromArgb(70, Color.White)))
            {
                e.Graphics.FillEllipse(shine, cx - radius * 0.55f, cy - radius * 0.72f, radius * 0.75f, radius * 0.42f);
            }

            float fontSize = Math.Max(10f, size * 0.28f);
            using (Font font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString("P", font, Brushes.White, new RectangleF(0, 0, width, height - 1), format);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class DarkMenuColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected { get { return Theme.ButtonDarkHover; } }
        public override Color MenuItemSelectedGradientBegin { get { return Theme.ButtonDarkHover; } }
        public override Color MenuItemSelectedGradientEnd { get { return Theme.ButtonDarkHover; } }
        public override Color MenuItemBorder { get { return Theme.Accent; } }
        public override Color MenuBorder { get { return Theme.Border; } }
        public override Color ToolStripDropDownBackground { get { return Theme.Panel; } }
        public override Color ImageMarginGradientBegin { get { return Theme.Panel; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.Panel; } }
        public override Color ImageMarginGradientEnd { get { return Theme.Panel; } }
        public override Color SeparatorDark { get { return Theme.Border; } }
        public override Color SeparatorLight { get { return Theme.Border; } }
    }

    internal sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkMenuColorTable())
        {
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            Color tagColor;
            if (e.Item.Tag is Color)
            {
                tagColor = (Color)e.Item.Tag;
                e.TextColor = tagColor;
            }
            else
            {
                e.TextColor = e.Item.Enabled ? Theme.Text : Theme.Muted;
            }
            base.OnRenderItemText(e);
        }
    }
}
