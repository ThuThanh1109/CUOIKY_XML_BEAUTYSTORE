using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal static class RevenueChart
    {
        public static void Show(IWin32Window owner, DataTable data)
        {
            using (var f = new Form
            {
                Text = "Biểu đồ doanh thu",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(1000, 580),
                BackColor = Ui.Pale
            })
            {
                var canvas = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Margin = new Padding(16)
                };
                f.Controls.Add(canvas);
                canvas.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.Clear(Color.White);
                    using (var font = new Font("Segoe UI", 10f))
                    using (var big = new Font("Segoe UI Semibold", 15f))
                    using (var pen = new Pen(Ui.Border))
                    using (var ink = new SolidBrush(Ui.Ink))
                    using (var green = new SolidBrush(Ui.Accent))
                    {
                        g.DrawString("Doanh thu theo ngày • VNĐ", big, ink, 25, 20);
                        if (data.Rows.Count == 0)
                        {
                            g.DrawString("Chưa có hóa đơn trong kỳ.", font, ink, 25, 70);
                            return;
                        }
                        decimal max = data.AsEnumerable().Max(r => r.Field<decimal>("DoanhThu"));
                        int left = 90, top = 85, w = Math.Max(1, canvas.Width - left - 25), h = Math.Max(
                            1,
                            canvas.Height - top - 70);
                        for (int i = 0; i <= 4; i++)
                        {
                            float y = top + h - i * h / 4f;
                            g.DrawLine(pen, left, y, left + w, y);
                            g.DrawString((max * i / 4).ToString("N0"), font, ink, 4, y - 9);
                        }
                        int n = data.Rows.Count;
                        float step = (float)w / n;
                        for (int i = 0; i < n; i++)
                        {
                            float bh = max == 0 ? 0 : (float)(data.Rows[i].Field<decimal>("DoanhThu") / max) * h;
                            float x = left + step * i;
                            g.FillRectangle(green, x + step * .15f, top + h - bh, Math.Max(1, step * .7f),
                                bh);
                            if (i % Math.Max(1, (n + 11) / 12) == 0)
                                g.DrawString(
                                ((DateTime)data.Rows[i]["Ngay"]).ToString("dd/MM"),
                                font,
                                ink,
                                x,
                                top + h + 8);
                        }
                    }
                };
                canvas.Resize += (s, e) => canvas.Invalidate();
                f.ShowDialog(owner);
            }
        }
    }
}
