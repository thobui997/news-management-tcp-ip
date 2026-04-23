using MySql.Data.MySqlClient;
using NewsManagement.Server.Models;

namespace NewsManagement.Server.Database
{
    public class CategoryRepository
    {
        private readonly DbContext _db;

        public CategoryRepository(DbContext db)
        {
            _db = db;
        }

        public List<Category> GetAll()
        {
            var list = new List<Category>();
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand("SELECT id, name, description, created_at FROM categories WHERE is_deleted = 0", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Category
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    Description = reader.GetString("description"),
                    CreatedAt = reader.GetDateTime("created_at")
                });
            }

            return list;
        }

        public List<Category> GetDeletedAll()
        {
            var list = new List<Category>();
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand("SELECT id, name, description, created_at FROM categories WHERE is_deleted = 1", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Category
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    Description = reader.GetString("description"),
                    CreatedAt = reader.GetDateTime("created_at")
                });
            }

            return list;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand("UPDATE categories SET is_deleted = 1 WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}