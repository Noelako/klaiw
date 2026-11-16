
//using Microsoft.Data.Sqlite;

//class Program
//{
//    static void Main()
//    {
//        string path = @"C:\Users\Praktiki3\Git\help.db";

//        using var connection = new SqliteConnection($"Data Source={path}");

//        connection.Open();

//        Console.WriteLine("CONNECTED SUCCESSFULLY!");

//        string[] tables =
//        {

//        };

//        foreach (string table in tables)
//        {
//            Console.WriteLine("\n=== " + table + " ===");

//            string sql = $"SELECT * FROM \"{table}\"";

//            using var command =
//                new SqliteCommand(sql, connection);

//            using var reader = command.ExecuteReader();

//            while (reader.Read())
//            {
//                for (int i = 0; i < reader.FieldCount; i++)
//                {
//                    string column = reader.GetName(i);

//                    string value = reader.IsDBNull(i)
//                        ? "NULL"
//                        : reader.GetValue(i).ToString()!;

//                    Console.WriteLine($"{column}: {value}");
//                }

//                Console.WriteLine("----------------");
//            }
//        }
//    }
//}



using Microsoft.Data.Sqlite;

class Program
{
    static void Main()
    {
        string path = @"C:\Users\Praktiki3\Git\help.db";

        using var connection = new SqliteConnection($"Data Source={path}");

        connection.Open();

        Console.WriteLine("CONNECTED SUCCESSFULLY!");

        // Get all table names
        string sqlTables =
            "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'";

        using var tableCommand = new SqliteCommand(sqlTables, connection);
        using var tableReader = tableCommand.ExecuteReader();

        List<string> tables = new List<string>();

        while (tableReader.Read())
        {
            tables.Add(tableReader.GetString(0));
        }

        tableReader.Close();

        // Read every table
        foreach (string table in tables)
        {
            Console.WriteLine("\n=== " + table + " ===");

            string sql = $"SELECT * FROM \"{table.Replace("\"", "\"\"")}\"";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    string column = reader.GetName(i);

                    string value = reader.IsDBNull(i)
                        ? "NULL"
                        : reader.GetValue(i).ToString()!;

                    Console.WriteLine($"{column}: {value}");
                }

                Console.WriteLine("----------------");
            }
        }
    }
}