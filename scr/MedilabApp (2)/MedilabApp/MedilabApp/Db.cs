using Microsoft.Data.SqlClient;

namespace MedilabApp;

/// <summary>Tạo kết nối đến SQL Server theo chuỗi kết nối trong appsettings.json.</summary>
public class Db
{
    private readonly string _cs;

    public Db(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    /// <summary>Mở một kết nối mới. Nơi gọi dùng "using var cn = _db.Open();" để tự đóng kết nối.</summary>
    public SqlConnection Open()
    {
        var cn = new SqlConnection(_cs);
        cn.Open();
        return cn;
    }
}
