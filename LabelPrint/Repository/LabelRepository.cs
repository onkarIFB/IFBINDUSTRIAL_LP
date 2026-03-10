using LabelPrint.Data;
using Microsoft.Data.Sqlite;

namespace LabelPrint.Repository
{
    public class LabelRepository
    {
        private readonly DbFactory _db;

        public LabelRepository(DbFactory db)
        {
            _db = db;
        }

        public void SaveLabel(string matCode, string serial, string fullCode)
        {
            using var conn = _db.CreateConnection();
            using var transaction = conn.BeginTransaction(); // 🔥 important

            var cmd = conn.CreateCommand();
            cmd.Transaction = transaction;

            cmd.CommandText =
            @"INSERT INTO LabelPrint
              (MatCode, PrintDate, SerialNo, FullCode)
              VALUES(@mat, @date, @serial, @full);";

            cmd.Parameters.AddWithValue("@mat", matCode);
            cmd.Parameters.AddWithValue("@date", DateTime.Now); // store real datetime
            cmd.Parameters.AddWithValue("@serial", serial);
            cmd.Parameters.AddWithValue("@full", fullCode);

            cmd.ExecuteNonQuery();

            transaction.Commit();
        }
    }
}
