using LabelPrint.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelPrint.Repository
{
    public class SerialRepository
    {
        private readonly DbFactory _db;

        public SerialRepository(DbFactory db)
        {
            _db = db;
        }

        public int GetNextSerial(string matCode)
        {
            using var conn = _db.CreateConnection();

            using var transaction = conn.BeginTransaction();

            var cmd = conn.CreateCommand();
            cmd.Transaction = transaction;

            cmd.CommandText =
            @"INSERT INTO SerialTracker(MatCode, LastSerial)
          VALUES(@mat, 1)
          ON CONFLICT(MatCode)
          DO UPDATE SET LastSerial = LastSerial + 1;

          SELECT LastSerial FROM SerialTracker WHERE MatCode = @mat;";

            cmd.Parameters.AddWithValue("@mat", matCode);

            var serial = Convert.ToInt32(cmd.ExecuteScalar());

            transaction.Commit();

            return serial;
        }
    }

}
