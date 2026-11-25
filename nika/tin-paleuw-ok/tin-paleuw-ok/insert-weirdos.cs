using System;
using Microsoft.Data.Sqlite;
using Dapper;

namespace HelpmePLEASE
{
    internal class insertweirdos
    {
        public static void insertness(int id , int polla_pragmata, int liga_pragmata)
        {


            string path = @"C:\Users\Praktiki3\Git\help.db";

            using var connection =
                new SqliteConnection($"Data Source={path}");

            connection.Open();

            string insertQuery = @"
        INSERT INTO den_jerw
        (id, polla_pragmata, liga_pragmata)
        VALUES
        (@id,@polla_pragmata,@liga_pragmata);";

            connection.Execute(insertQuery, new
            {
                id,
                polla_pragmata,
                liga_pragmata
            });

            Console.WriteLine("ididit");
        }

    }

}

