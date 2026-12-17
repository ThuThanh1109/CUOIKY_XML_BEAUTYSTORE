using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BeautyStore_XML
{
    internal sealed class InvoicesPage : StorePage
    {
        readonly DataGridView invoices = Ui.Grid(), details = Ui.Grid();
        readonly TextBox invoiceSearch = Ui.Text(140);
        readonly int userId;
        readonly bool admin;

        public InvoicesPage(int id, bool isAdmin) : base("invoices", "🧾 Hóa đơn")
        {
            userId = id;
            admin = isAdmin;
            BuildInvoices();
        }

        public override void Reload()
        {
            LoadInvoices();
        }

        void BuildInvoices()
        {
            var b = Ui.Bar();
            Ui.Add(
                b,
                Ui.Button("🔄 Làm mới", LoadInvoices, Ui.Success),
                Ui.Button("📄 Xuất XML + HTML", ExportInvoice, Ui.Info, 148),
                Ui.Label("Mã HĐ / khách"),
                invoiceSearch,
                Ui.Button("Tìm", LoadInvoices, Ui.Accent),
                Ui.Button("Xuất lịch sử", ExportHistory, Ui.Success, 120),
                Ui.Label("Chọn hóa đơn để xem chi tiết bên dưới"));
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                Size = new Size(800, 500),
                SplitterDistance = 240,
                BackColor = Ui.Pale
            };
            split.Panel1.Controls.Add(invoices);
            split.Panel2.Controls.Add(details);
            SetContent("Quản lý hóa đơn", "Xem danh sách hóa đơn và xuất hóa đơn XML kèm HTML.", split,
                b);
            invoices.CellClick += (s, e) => Ui.Safe(() =>
            {
                if (e.RowIndex >= 0)
                    LoadDetails(Convert.ToInt32(Ui.Cell(invoices, "MaHD")));
            });
        }

        void LoadInvoices()
        {
            Ui.Bind(invoices, HistoryData());
            details.DataSource = null;
            if (invoices.Rows.Count > 0 && invoices.CurrentRow != null)
                LoadDetails(Convert.ToInt32(invoices.Rows[0].Cells["MaHD"].Value));
        }

        DataTable InvoiceLines(int id)
        {
            return Db.Table(
                "SELECT d.MaSP,s.TenSP,d.SoLuong,d.DonGia,d.SoLuong*d.DonGia AS ThanhTien "
                    + "FROM ChiTietHoaDon d JOIN SanPham s ON s.MaSP=d.MaSP "
                    + "JOIN HoaDon h ON h.MaHD=d.MaHD WHERE d.MaHD=@id" + (admin ? "" : " AND h.MaND=@nd"),
                Db.P("@id", id),
                Db.P("@nd", userId));
        }

        void LoadDetails(int id)
        {
            Ui.Bind(details, InvoiceLines(id));
        }

        void ExportInvoice()
        {
            int id = Convert.ToInt32(Ui.Cell(invoices, "MaHD"));
            var h = Db.Table(
                "SELECT v.* FROM vw_HoaDon v JOIN HoaDon h ON v.MaHD=h.MaHD WHERE v.MaHD=@id" + (admin ? ""
                    : " AND h.MaND=@nd"),
                Db.P("@id", id),
                Db.P("@nd", userId));
            Ui.Require(h.Rows.Count == 1, "Không tìm thấy hóa đơn.");
            using (var d = new FolderBrowserDialog())
            {
                if (d.ShowDialog() != DialogResult.OK)
                    return;
                XmlService.Invoice(h, InvoiceLines(id), Path.Combine(d.SelectedPath, "HoaDon_" + id + ".xml"));
            }
        }

        DataTable HistoryData()
        {
            return Db.Table(
                "SELECT v.* FROM vw_HoaDon v JOIN HoaDon h ON v.MaHD=h.MaHD "
                    + "WHERE (@admin=1 OR h.MaND=@nd) "
                    + "AND (CONVERT(nvarchar(20),v.MaHD) LIKE N'%'+@q+N'%' OR v.KhachHang LIKE N'%'+@q+N'%') "
                    + "ORDER BY v.MaHD DESC",
                Db.P("@admin", admin),
                Db.P("@nd", userId),
                Db.P("@q", invoiceSearch.Text.Trim()));
        }

        void ExportHistory()
        {
            TableReport.Export(HistoryData(), "LichSuHoaDon", "Lịch sử hóa đơn");
        }
    }
}
