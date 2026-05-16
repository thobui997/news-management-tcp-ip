using MySql.Data.MySqlClient;
using NewsManagement.Server.Models;

namespace NewsManagement.Server.Database
{
    public class NewsRepository
    {
        private readonly DbContext _db;

        public NewsRepository(DbContext db) => _db = db;

        public List<News> GetAll()
        {
            var list = new List<News>();
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(@"
              SELECT n.id, n.title, n.body, n.image_link,
                     c.id AS cat_id, c.name AS cat_name
              FROM news n
              LEFT JOIN categories c ON n.category_id = c.id AND c.is_deleted = 0
              WHERE n.is_deleted = 0", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var newsItem = new News
                {
                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                    Title = reader.GetString(reader.GetOrdinal("title")),
                    Body = reader.GetString(reader.GetOrdinal("body")),
                    ImageLink = reader.GetString(reader.GetOrdinal("image_link"))
                };

                int catIdOrdinal = reader.GetOrdinal("cat_id");
                if (!reader.IsDBNull(catIdOrdinal))
                {
                    newsItem.Category = new Category
                    {
                        Id = reader.GetInt32(catIdOrdinal),
                        Name = reader.GetString(reader.GetOrdinal("cat_name"))
                    };
                }

                list.Add(newsItem);
            }

            return list;
        }

        public List<News> GetDeletedAll()
        {
            var list = new List<News>();
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(@"
              SELECT n.id, n.title, n.body, n.image_link,
                     c.id AS cat_id, c.name AS cat_name
              FROM news n
              LEFT JOIN categories c ON n.category_id = c.id
              WHERE n.is_deleted = 1", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new News
                {
                    Id = reader.GetInt32("id"),
                    Title = reader.GetString("title"),
                    Body = reader.GetString("body"),
                    ImageLink = reader.GetString("image_link"),
                    Category = new Category
                    {
                        Id = reader.GetInt32("cat_id"),
                        Name = reader.GetString("cat_name")
                    }
                });
            return list;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand("UPDATE news SET is_deleted = 1 WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}