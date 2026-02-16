using MySql.Data.MySqlClient;

namespace AddressBook
{
    public static class Database
    {
        private static string connectionString =
            "server=localhost;port=3306;database=addressbookdb;user=root;password=1234;Charset=utf8mb4;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
