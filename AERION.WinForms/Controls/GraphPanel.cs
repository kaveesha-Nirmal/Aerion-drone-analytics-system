using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace AERION.WinForms.Controls;

[ToolboxItem(true)]
[DesignTimeVisible(true)]
public class GraphPanel : Control
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<(string Label, double Value)> Points { get; set; } = new();

    [Category("Appearance")]
    [DefaultValue(false)]
    [Description("Draw a line chart instead of a bar chart.")]
    public bool LineMode { get; set; }

    public GraphPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        Font = new Font("DM Sans", 9);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);
        using var grid = new Pen(Color.FromArgb(224, 232, 241), 1);
        using var blue = new Pen(Color.FromArgb(57, 118, 168), 3);
        using var dark = new SolidBrush(Color.FromArgb(18, 59, 104));
        using var medium = new SolidBrush(Color.FromArgb(57, 118, 168));
        using var muted = new SolidBrush(Color.FromArgb(99, 116, 139));
        var left = 45;
        var top = 21;
        var width = Math.Max(40, ClientSize.Width - 65);
        var height = Math.Max(35, ClientSize.Height - 61);
        for (var i = 0; i <= 4; i++)
        {
            var y = top + height * i / 4;
            g.DrawLine(grid, left, y, left + width, y);
        }
        if (Points.Count == 0)
        {
            g.DrawString("No data available", Font, muted, left + 15, top + height / 2);
            return;
        }
        var max = Math.Max(1, Points.Max(p => p.Value) * 1.12);
        using var labelFont = new Font("DM Sans", 8.3f);
        if (LineMode)
        {
            var positions = new List<PointF>();
            for (var i = 0; i < Points.Count; i++)
            {
                var x = left + (Points.Count == 1 ? width / 2f : i * width / (float)(Points.Count - 1));
                var y = top + height - (float)(Points[i].Value / max * height);
                positions.Add(new PointF(x, y));
            }
            if (positions.Count > 1) g.DrawLines(blue, positions.ToArray());
            foreach (var point in positions) g.FillEllipse(medium, point.X - 4, point.Y - 4, 8, 8);
            for (var i = 0; i < Points.Count; i++)
            {
                var label = Points[i].Label;
                if (DateTime.TryParse(label, out var date)) label = date.ToString("MMM dd");
                var x = positions[i].X - 21;
                g.DrawString(label, labelFont, muted, x, top + height + 10);
            }
        }
        else
        {
            var cell = width / (float)Points.Count;
            var barWidth = Math.Min(85, cell * .54f);
            for (var i = 0; i < Points.Count; i++)
            {
                var barHeight = Math.Max(2, (float)(Points[i].Value / max * height));
                var x = left + cell * i + (cell - barWidth) / 2;
                var y = top + height - barHeight;
                using var brush = new SolidBrush(i % 2 == 0 ? Color.FromArgb(18, 59, 104) : Color.FromArgb(57, 118, 168));
                g.FillRectangle(brush, x, y, barWidth, barHeight);
                var label = Points[i].Label;
                if (label.Length > 16) label = label[..16];
                g.DrawString(label, labelFont, muted, x - 9, top + height + 10);
            }
        }
    }
}
