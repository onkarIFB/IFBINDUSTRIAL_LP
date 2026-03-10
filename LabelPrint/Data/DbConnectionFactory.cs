using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelPrint.Data
{

    public class DbFactory
    {
        private readonly string _connectionString;

        public DbFactory()
        {
            var dataFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data");

            Directory.CreateDirectory(dataFolder);

            var dbPath = Path.Combine(dataFolder, "IFBlabels.db");

            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared
            }.ToString();
        }

        public SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // 🔥 VERY IMPORTANT FOR PERFORMANCE
            EnablePragmas(connection);

            return connection;
        }

        private static void EnablePragmas(SqliteConnection connection)
        {
            using var cmd = connection.CreateCommand();

            cmd.CommandText =
            @"
        PRAGMA journal_mode = WAL;
        PRAGMA synchronous = NORMAL;
        PRAGMA temp_store = MEMORY;
        PRAGMA foreign_keys = ON;
        ";

            cmd.ExecuteNonQuery();
        }
    }

}
