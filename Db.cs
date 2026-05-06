using System;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace LibraryApp
{
    internal static class Db
    {
        private static readonly string[] SchemaStatements =
        {
            "CREATE TABLE IF NOT EXISTS Publishers (" +
            "Id_Publisher INTEGER PRIMARY KEY AUTOINCREMENT," +
            "PublisherName TEXT NOT NULL," +
            "City TEXT NOT NULL," +
            "Country TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS Genres (" +
            "Id_Genre INTEGER PRIMARY KEY AUTOINCREMENT," +
            "GenreName TEXT NOT NULL," +
            "Description TEXT NULL)",
            "CREATE TABLE IF NOT EXISTS Authors (" +
            "Id_Author INTEGER PRIMARY KEY AUTOINCREMENT," +
            "FullName TEXT NOT NULL," +
            "BirthDate TEXT NOT NULL," +
            "Country TEXT NOT NULL)",
            "CREATE TABLE IF NOT EXISTS Readers (" +
            "Id_Reader INTEGER PRIMARY KEY AUTOINCREMENT," +
            "FullName TEXT NOT NULL," +
            "ContactInfo TEXT NOT NULL," +
            "RegistrationDate TEXT NOT NULL DEFAULT (date('now')))",
            "CREATE TABLE IF NOT EXISTS Books (" +
            "Id_Book INTEGER PRIMARY KEY AUTOINCREMENT," +
            "Title TEXT NOT NULL," +
            "YearPublished INTEGER NOT NULL," +
            "Quantity INTEGER NOT NULL CHECK (Quantity >= 0)," +
            "Id_Publisher INTEGER NOT NULL," +
            "Id_Genre INTEGER NOT NULL," +
            "FOREIGN KEY (Id_Publisher) REFERENCES Publishers(Id_Publisher) ON DELETE RESTRICT," +
            "FOREIGN KEY (Id_Genre) REFERENCES Genres(Id_Genre) ON DELETE RESTRICT)",
            "CREATE TABLE IF NOT EXISTS BookAuthors (" +
            "Id_Book INTEGER NOT NULL," +
            "Id_Author INTEGER NOT NULL," +
            "PRIMARY KEY (Id_Book, Id_Author)," +
            "FOREIGN KEY (Id_Book) REFERENCES Books(Id_Book) ON DELETE CASCADE," +
            "FOREIGN KEY (Id_Author) REFERENCES Authors(Id_Author) ON DELETE RESTRICT)",
            "CREATE TABLE IF NOT EXISTS Issues (" +
            "Id_Issue INTEGER PRIMARY KEY AUTOINCREMENT," +
            "Id_Book INTEGER NOT NULL," +
            "Id_Reader INTEGER NOT NULL," +
            "IssueDate TEXT NOT NULL DEFAULT (date('now'))," +
            "DueDate TEXT NULL," +
            "FOREIGN KEY (Id_Book) REFERENCES Books(Id_Book) ON DELETE RESTRICT," +
            "FOREIGN KEY (Id_Reader) REFERENCES Readers(Id_Reader) ON DELETE RESTRICT)",
            "CREATE TABLE IF NOT EXISTS Returns (" +
            "Id_Return INTEGER PRIMARY KEY AUTOINCREMENT," +
            "Id_Issue INTEGER NOT NULL UNIQUE," +
            "ReturnDate TEXT NOT NULL DEFAULT (date('now'))," +
            "FOREIGN KEY (Id_Issue) REFERENCES Issues(Id_Issue) ON DELETE CASCADE)"
        };

        public static string ConnectionString
        {
            get
            {
                var dataDirectory = Convert.ToString(AppDomain.CurrentDomain.GetData("DataDirectory"));
                if (string.IsNullOrWhiteSpace(dataDirectory))
                    dataDirectory = AppDomain.CurrentDomain.BaseDirectory;

                var configured = ConfigurationManager.ConnectionStrings["LibraryFinal"];
                var rawConnectionString = configured != null
                    ? configured.ConnectionString
                    : "Data Source=" + Path.Combine(dataDirectory, "library.db") + ";Version=3;Foreign Keys=True;";

                return rawConnectionString.Replace("|DataDirectory|", dataDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            }
        }

        public static void InitializeDatabase()
        {
            var builder = new SQLiteConnectionStringBuilder(ConnectionString);
            var databasePath = builder.DataSource;
            var directoryPath = Path.GetDirectoryName(databasePath);

            if (!string.IsNullOrWhiteSpace(directoryPath))
                Directory.CreateDirectory(directoryPath);

            if (!File.Exists(databasePath))
                SQLiteConnection.CreateFile(databasePath);

            using (var con = OpenConnection())
            {
                foreach (var statement in SchemaStatements)
                {
                    using (var cmd = new SQLiteCommand(statement, con))
                        cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable Query(string sql, params SQLiteParameter[] parameters)
        {
            using (var con = OpenConnection())
            using (var cmd = new SQLiteCommand(sql, con))
            using (var da = new SQLiteDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int Execute(string sql, params SQLiteParameter[] parameters)
        {
            using (var con = OpenConnection())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteNonQuery();
            }
        }

        private static SQLiteConnection OpenConnection()
        {
            var con = new SQLiteConnection(ConnectionString);
            con.Open();

            using (var pragma = new SQLiteCommand("PRAGMA foreign_keys = ON;", con))
                pragma.ExecuteNonQuery();

            return con;
        }
    }
}
