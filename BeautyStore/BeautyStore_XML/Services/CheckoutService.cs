using System;
using System.Data;

namespace BeautyStore_XML
{
    internal static class CheckoutService
    {
        private const string DeductStock = @"
            UPDATE SanPham SET TonKho = TonKho - @n
            WHERE MaSP = @sp AND TonKho >= @n AND HoatDong = 1
              AND HanSuDung >= CAST(GETDATE() AS date) AND DonGia = @p";

        // Ghi hóa đơn và trừ tồn kho trong cùng một giao dịch.
        public static int CreateInvoice(int userId, int customerId, DataTable cart)
        {
            if (cart.Rows.Count == 0)
                throw new InvalidOperationException("Giỏ hàng trống.");
            int id;
            using (var connection = Db.Open())
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    id = Convert.ToInt32(
                        Db.Scalar(
                            connection,
                            transaction,
                            "INSERT HoaDon(MaND,MaKH,TongTien) OUTPUT INSERTED.MaHD VALUES(@nd,@kh,0)",
                            Db.P("@nd", userId),
                            Db.P("@kh", customerId == 0 ? null : (object)customerId)));
                    decimal total = 0;
                    foreach (DataRow row in cart.Rows)
                    {
                        string productCode = (string)row["MaSP"];
                        int quantity = (int)row["SoLuong"];
                        decimal unitPrice = (decimal)row["DonGia"];
                        int changed = Db.Exec(
                            connection,
                            transaction,
                            DeductStock,
                            Db.P("@n", quantity),
                            Db.P("@sp", productCode),
                            Db.P("@p", unitPrice));
                        if (changed != 1)
                            throw new InvalidOperationException("Sản phẩm " + productCode
                                + " đã hết hàng, đổi giá hoặc hết hạn. Vui lòng làm mới giỏ hàng.");
                        Db.Exec(
                            connection,
                            transaction,
                            "INSERT ChiTietHoaDon(MaHD,MaSP,SoLuong,DonGia) VALUES(@id,@sp,@n,@p)",
                            Db.P("@id", id),
                            Db.P("@sp", productCode),
                            Db.P("@n", quantity),
                            Db.P("@p", unitPrice));
                        total += quantity * unitPrice;
                    }
                    Db.Exec(
                        connection,
                        transaction,
                        "UPDATE HoaDon SET TongTien=@s WHERE MaHD=@id",
                        Db.P("@s", total),
                        Db.P("@id", id));
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            return id;
        }
    }
}
