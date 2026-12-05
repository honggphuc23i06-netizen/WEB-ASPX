using System;
using System.Configuration;

/// <summary>
/// Lớp hỗ trợ khởi tạo LINQ to SQL DataContext tập trung
/// Chuẩn theo bài giảng và đề cương Thầy Lương Thái Ngọc
/// </summary>
public static class DbContextHelper
{
    public static CINEMADataContext GetContext()
    {
        string connStr = ConfigurationManager.ConnectionStrings["CINEMAConnectionString"] != null
            ? ConfigurationManager.ConnectionStrings["CINEMAConnectionString"].ConnectionString
            : ConfigurationManager.ConnectionStrings["CINEMA"].ConnectionString;

        return new CINEMADataContext(connStr);
    }
}
