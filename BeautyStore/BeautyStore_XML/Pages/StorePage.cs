using System;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal abstract class StorePage : TabPage
    {
        protected StorePage(string key, string title) : base(title)
        {
            Name = key;
            BackColor = Ui.Pale;
            Padding = new Padding(12);
        }

        // Mỗi trang chỉ tải dữ liệu của mình khi được chọn.
        public virtual void Reload()
        {
        }

        protected void SetContent(string title, string subtitle, Control content, params Control[] bars)
        {
            var host = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = bars.Length + 2,
                BackColor = Ui.Pale
            };
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            host.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            host.Controls.Add(Ui.HeaderBlock(title, subtitle), 0, 0);
            for (int i = 0; i < bars.Length; i++)
            {
                host.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                host.Controls.Add(bars[i], 0, i + 1);
            }

            host.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.Dock = DockStyle.Fill;
            host.Controls.Add(content, 0, bars.Length + 1);
            Controls.Add(host);
        }
    }
}
