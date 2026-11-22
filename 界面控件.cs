using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// 自绘控件集合：圆角卡片、滑动开关、圆角按钮（主脚本用 Add-Type 加载）
public static class UiDraw {
    public static GraphicsPath Rounded(Rectangle r, int rad) {
        GraphicsPath gp = new GraphicsPath();
        if (rad <= 0) { gp.AddRectangle(r); return gp; }
        int d = rad * 2;
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        gp.AddArc(r.X, r.Y, d, d, 180, 90);
        gp.AddArc(r.X + r.Width - d, r.Y, d, d, 270, 90);
        gp.AddArc(r.X + r.Width - d, r.Y + r.Height - d, d, d, 0, 90);
        gp.AddArc(r.X, r.Y + r.Height - d, d, d, 90, 90);
        gp.CloseFigure();
        return gp;
    }
}

public class CardPanel : Panel {
    public int Radius = 14;
    public Color BorderColor = Color.FromArgb(226, 232, 240);
    public Color HoverBorder = Color.FromArgb(147, 197, 253);
    public Color AccentColor = Color.FromArgb(37, 99, 235);
    public bool AccentOn = false;
    private bool hover;

    public CardPanel() {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (GraphicsPath gp = UiDraw.Rounded(r, Radius)) {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : Color.White);
            using (SolidBrush b = new SolidBrush(BackColor)) e.Graphics.FillPath(b, gp);
            using (Pen p = new Pen(hover ? HoverBorder : BorderColor, 1)) e.Graphics.DrawPath(p, gp);
        }
        if (AccentOn) {
            Rectangle ar = new Rectangle(0, 20, 4, Height - 40);
            using (GraphicsPath gp2 = UiDraw.Rounded(ar, 2))
            using (SolidBrush b2 = new SolidBrush(AccentColor)) e.Graphics.FillPath(b2, gp2);
        }
    }
}

public class ToggleSwitch : Control {
    private bool isChecked;
    private Timer t;
    private float pos;
    public Color OnColor = Color.FromArgb(37, 99, 235);
    public Color OffColor = Color.FromArgb(203, 213, 225);

    public bool Checked {
        get { return isChecked; }
        set {
            if (isChecked == value) return;
            isChecked = value;
            if (t != null) t.Start();
            Invalidate();
        }
    }
    public ToggleSwitch() {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Size = new Size(50, 26);
        Cursor = Cursors.Hand;
        t = new Timer();
        t.Interval = 15;
        t.Tick += delegate {
            float target = isChecked ? 1f : 0f;
            float step = 15f / 140f;
            if (pos < target) { pos += step; if (pos > target) pos = target; }
            else if (pos > target) { pos -= step; if (pos < target) pos = target; }
            Invalidate();
            if (pos == target) t.Stop();
        };
    }
    protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }

    protected override void OnPaint(PaintEventArgs e) {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent != null ? Parent.BackColor : Color.White);
        Color c = Color.FromArgb(
            (int)(OffColor.R + (OnColor.R - OffColor.R) * pos),
            (int)(OffColor.G + (OnColor.G - OffColor.G) * pos),
            (int)(OffColor.B + (OnColor.B - OffColor.B) * pos));
        Rectangle pill = new Rectangle(0, 0, Width - 1, Height - 1);
        using (GraphicsPath gp = UiDraw.Rounded(pill, Height / 2))
        using (SolidBrush b = new SolidBrush(c)) e.Graphics.FillPath(b, gp);
        int d = Height - 6;
        int x = 3 + (int)((Width - d - 6) * pos);
        using (SolidBrush kb = new SolidBrush(Color.White)) e.Graphics.FillEllipse(kb, x, 3, d, d);
    }
}

public class RoundButton : Button {
    public int Radius = 10;
    public Color Fill = Color.FromArgb(37, 99, 235);
    public Color FillHover = Color.FromArgb(29, 78, 216);
    public Color FillDown = Color.FromArgb(30, 64, 175);
    public Color LineColor = Color.Transparent;
    public Color TextColor = Color.White;
    private bool hover, down;

    public RoundButton() {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        ForeColor = Color.White;
        Cursor = Cursors.Hand;
    }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e) {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent != null ? Parent.BackColor : Color.White);
        Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
        Color fill = down ? FillDown : (hover ? FillHover : Fill);
        if (!Enabled) fill = Color.FromArgb(226, 232, 240);
        using (GraphicsPath gp = UiDraw.Rounded(r, Radius)) {
            if (fill.A > 0) using (SolidBrush b = new SolidBrush(fill)) e.Graphics.FillPath(b, gp);
            if (LineColor.A > 0) using (Pen p = new Pen(LineColor, 1)) e.Graphics.DrawPath(p, gp);
        }
        Color tc = Enabled ? TextColor : Color.FromArgb(148, 163, 184);
        TextRenderer.DrawText(e.Graphics, Text, Font, r, tc,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
