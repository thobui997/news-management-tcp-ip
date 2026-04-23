using MySql.Data.MySqlClient;

namespace NewsManagement.Server.Database
{
    public class DbContext
    {
        private readonly string _connectionString = "Server=localhost;Port=3306;Database=news;Uid=root;Pwd=;CharSet=utf8mb4;";

        public MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}