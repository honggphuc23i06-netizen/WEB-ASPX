using System;
using System.Configuration;

// Khởi tạo DataContext LINQ to SQL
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
