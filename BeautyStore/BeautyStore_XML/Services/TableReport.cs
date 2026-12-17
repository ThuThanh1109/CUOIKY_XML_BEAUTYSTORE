using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BeautyStore_XML
{
    internal static class TableReport
    {
        public static void Export(DataTable data, string filename, string title)
        {
            using (var d = new SaveFileDialog
            {
                Filter = "XML|*.xml",
                FileName = filename + ".xml"
            })
            {
                if (d.ShowDialog() != DialogResult.OK)
                    return;
                var root = new XElement(
                    "BaoCao",
                    new XAttribute("TieuDe", title),
                    new XElement(
                        "Cot",
                        data.Columns.Cast<DataColumn>().Select(
                            c => new XElement("Ten", Ui.ColumnTitle(c.ColumnName)))),
                    data.AsEnumerable().Select(
                        r => new XElement(
                            "Dong",
                            data.Columns.Cast<DataColumn>().Select(
                                c => new XElement(
                                    "O",
                                    r[c] is DateTime ? ((DateTime)r[c]).ToString("dd/MM/yyyy HH:mm") : Convert.ToString(r[c]))))));
                new XDocument(root).Save(d.FileName);
                XmlService.Transform(d.FileName, "BangDuLieu.xslt", Path.ChangeExtension(d.FileName,
                    "html"));
            }
        }
    }
}
