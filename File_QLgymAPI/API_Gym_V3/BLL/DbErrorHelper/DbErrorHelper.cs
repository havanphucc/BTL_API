using Microsoft.Data.SqlClient;

namespace BLL
{

    public static class DbErrorHelper
    {
        // 547 = mã lỗi FOREIGN KEY constraint của SQL Server
        public static bool IsForeignKeyViolation(Exception ex)
            => ex is SqlException sqlEx && sqlEx.Number == 547;
    }
}