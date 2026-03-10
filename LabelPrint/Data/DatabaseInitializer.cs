using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelPrint.Data
{
    using Microsoft.Data.Sqlite;

    namespace LabelPrint.Data
    {
        public class DatabaseInitializer
        {
            private readonly DbFactory _db;

            public DatabaseInitializer(DbFactory db)
            {
                _db = db;
            }

            public void Initialize()
            {
                using var conn = _db.CreateConnection();

                var cmd = conn.CreateCommand();

                cmd.CommandText = @"

            CREATE TABLE IF NOT EXISTS Material(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                MatCode TEXT NOT NULL UNIQUE,
                Description TEXT
            );

            CREATE TABLE IF NOT EXISTS SerialTracker(
                MatCode TEXT PRIMARY KEY,
                LastSerial INTEGER NOT NULL
            );

            CREATE TABLE IF NOT EXISTS LabelPrint(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                MatCode TEXT NOT NULL,
                PrintDate TEXT NOT NULL,
                SerialNo INTEGER NOT NULL,
                FullCode TEXT NOT NULL
            );

            CREATE INDEX IF NOT EXISTS idx_label_fullcode
            ON LabelPrint(FullCode);

            ";

                cmd.ExecuteNonQuery();
            }
        }
    }

}
