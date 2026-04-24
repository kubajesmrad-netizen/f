using MySqlConnector;
using SMGBackend.Models;
using System.Data;

namespace SMGBackend.Services
{
    public class DatabaseService : IDisposable
    {
        private readonly MySqlConnection _conn;

        public DatabaseService(string connectionString)
        {
            _conn = new MySqlConnection(connectionString);
            _conn.Open();
            InitializeTables();
        }

        private void InitializeTables()
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS users (
                    id INT PRIMARY KEY AUTO_INCREMENT,
                    username VARCHAR(255) NOT NULL UNIQUE,
                    email VARCHAR(255) NOT NULL,
                    password_hash VARCHAR(255) NOT NULL,
                    is_admin TINYINT(1) NOT NULL DEFAULT 0,
                    is_ceo TINYINT(1) NOT NULL DEFAULT 0,
                    role VARCHAR(50) NOT NULL DEFAULT 'user',
                    created_at DATETIME NOT NULL,
                    last_login DATETIME NOT NULL,
                    wallet_balance DECIMAL(10,2) NOT NULL DEFAULT 0.00
                );
                CREATE TABLE IF NOT EXISTS games (
                    id INT PRIMARY KEY AUTO_INCREMENT,
                    title VARCHAR(255) NOT NULL,
                    description TEXT NOT NULL,
                    cover_image VARCHAR(500) NOT NULL DEFAULT '',
                    executable_path VARCHAR(500) NOT NULL DEFAULT '',
                    install_path VARCHAR(500) NOT NULL DEFAULT '',
                    price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
                    category VARCHAR(100) NOT NULL DEFAULT '',
                    developer VARCHAR(255) NOT NULL DEFAULT '',
                    release_date DATETIME NOT NULL,
                    size_bytes BIGINT NOT NULL DEFAULT 0,
                    publisher_user_id INT NOT NULL DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS purchases (
                    id INT PRIMARY KEY AUTO_INCREMENT,
                    user_id INT NOT NULL,
                    game_id INT NOT NULL,
                    price_paid DECIMAL(10,2) NOT NULL,
                    purchase_date DATETIME NOT NULL,
                    transaction_id VARCHAR(100) NOT NULL DEFAULT '',
                    FOREIGN KEY (user_id) REFERENCES users(id),
                    FOREIGN KEY (game_id) REFERENCES games(id),
                    UNIQUE(user_id, game_id)
                );
                CREATE TABLE IF NOT EXISTS announcements (
                    id INT PRIMARY KEY AUTO_INCREMENT,
                    title VARCHAR(255) NOT NULL,
                    content TEXT NOT NULL,
                    author_id INT NOT NULL,
                    created_at DATETIME NOT NULL,
                    FOREIGN KEY (author_id) REFERENCES users(id)
                );
                CREATE TABLE IF NOT EXISTS global_settings (
                    `key` VARCHAR(255) PRIMARY KEY,
                    `value` TEXT NOT NULL
                );
            ";
            cmd.ExecuteNonQuery();
        }

        // --- Users ---
        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM users ORDER BY username";
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) users.Add(ReadUser(reader));
            return users;
        }

        public User? GetUserByUsername(string username)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM users WHERE username = @u";
            cmd.Parameters.AddWithValue("@u", username);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            return ReadUser(reader);
        }

        public void CreateUser(User user)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO users (username, email, password_hash, is_admin, is_ceo, role, created_at, last_login, wallet_balance)
                                VALUES (@u, @e, @ph, @ia, @ic, @r, @ca, @ll, @wb)";
            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.Parameters.AddWithValue("@e", user.Email);
            cmd.Parameters.AddWithValue("@ph", user.PasswordHash);
            cmd.Parameters.AddWithValue("@ia", user.IsAdmin ? 1 : 0);
            cmd.Parameters.AddWithValue("@ic", user.IsCeo ? 1 : 0);
            cmd.Parameters.AddWithValue("@r", user.Role);
            cmd.Parameters.AddWithValue("@ca", user.CreatedAt);
            cmd.Parameters.AddWithValue("@ll", user.LastLogin);
            cmd.Parameters.AddWithValue("@wb", user.WalletBalance);
            cmd.ExecuteNonQuery();
            user.Id = (int)cmd.LastInsertedId;
        }

        public void UpdateUser(User user)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"UPDATE users SET email=@e, is_admin=@ia, is_ceo=@ic, role=@r, last_login=@ll, wallet_balance=@wb WHERE id=@id";
            cmd.Parameters.AddWithValue("@e", user.Email);
            cmd.Parameters.AddWithValue("@ia", user.IsAdmin ? 1 : 0);
            cmd.Parameters.AddWithValue("@ic", user.IsCeo ? 1 : 0);
            cmd.Parameters.AddWithValue("@r", user.Role);
            cmd.Parameters.AddWithValue("@ll", user.LastLogin);
            cmd.Parameters.AddWithValue("@wb", user.WalletBalance);
            cmd.Parameters.AddWithValue("@id", user.Id);
            cmd.ExecuteNonQuery();
        }

        public void UpdateUserRole(int userId, bool isAdmin, bool isCeo, string role)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"UPDATE users SET is_admin=@ia, is_ceo=@ic, role=@r WHERE id=@id";
            cmd.Parameters.AddWithValue("@ia", isAdmin ? 1 : 0);
            cmd.Parameters.AddWithValue("@ic", isCeo ? 1 : 0);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        public void AddMoney(int userId, decimal amount)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "UPDATE users SET wallet_balance = wallet_balance + @a WHERE id=@id";
            cmd.Parameters.AddWithValue("@a", amount);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        public bool DeductMoney(int userId, decimal amount)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "UPDATE users SET wallet_balance = wallet_balance - @a WHERE id=@id AND wallet_balance >= @a";
            cmd.Parameters.AddWithValue("@a", amount);
            cmd.Parameters.AddWithValue("@id", userId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public void DeleteUser(int userId)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"DELETE FROM purchases WHERE user_id = @id; 
                                DELETE FROM announcements WHERE author_id = @id;
                                DELETE FROM users WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        // --- Games ---
        public List<Game> GetAllGames()
        {
            var games = new List<Game>();
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM games ORDER BY title";
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) games.Add(ReadGame(reader));
            return games;
        }

        public List<Game> GetOwnedGames(int userId)
        {
            var games = new List<Game>();
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"SELECT g.* FROM games g 
                                INNER JOIN purchases p ON g.id = p.game_id 
                                WHERE p.user_id = @uid ORDER BY g.title";
            cmd.Parameters.AddWithValue("@uid", userId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var game = ReadGame(reader);
                game.IsOwned = true;
                games.Add(game);
            }
            return games;
        }

        public bool UserOwnsGame(int userId, int gameId)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM purchases WHERE user_id=@u AND game_id=@g";
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@g", gameId);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public void AddGame(Game game)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO games (title, description, cover_image, executable_path, install_path, 
                                price, category, developer, release_date, size_bytes, publisher_user_id) 
                                VALUES (@t, @d, @ci, @ep, @ip, @pr, @ca, @de, @rd, @sb, @pu)";
            cmd.Parameters.AddWithValue("@t", game.Title);
            cmd.Parameters.AddWithValue("@d", game.Description);
            cmd.Parameters.AddWithValue("@ci", game.CoverImagePath);
            cmd.Parameters.AddWithValue("@ep", game.ExecutablePath);
            cmd.Parameters.AddWithValue("@ip", game.InstallPath);
            cmd.Parameters.AddWithValue("@pr", game.Price);
            cmd.Parameters.AddWithValue("@ca", game.Category);
            cmd.Parameters.AddWithValue("@de", game.Developer);
            cmd.Parameters.AddWithValue("@rd", game.ReleaseDate);
            cmd.Parameters.AddWithValue("@sb", game.SizeBytes);
            cmd.Parameters.AddWithValue("@pu", game.PublisherUserId);
            cmd.ExecuteNonQuery();
            game.Id = (int)cmd.LastInsertedId;
        }

        public void DeleteGame(int gameId)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "DELETE FROM purchases WHERE game_id = @id; DELETE FROM games WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", gameId);
            cmd.ExecuteNonQuery();
        }

        // --- Purchases ---
        public void PurchaseGame(int userId, int gameId, decimal pricePaid)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"INSERT IGNORE INTO purchases (user_id, game_id, price_paid, purchase_date, transaction_id) 
                                VALUES (@u, @g, @pp, @pd, @ti)";
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@g", gameId);
            cmd.Parameters.AddWithValue("@pp", pricePaid);
            cmd.Parameters.AddWithValue("@pd", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("@ti", Guid.NewGuid().ToString("N"));
            cmd.ExecuteNonQuery();
        }

        // --- Announcements ---
        public List<Announcement> GetAnnouncements()
        {
            var list = new List<Announcement>();
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"SELECT a.*, u.username FROM announcements a 
                                LEFT JOIN users u ON a.author_id = u.id 
                                ORDER BY a.created_at DESC";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Announcement
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Content = reader.GetString(2),
                    AuthorId = reader.GetInt32(3),
                    CreatedAt = reader.GetDateTime(4),
                    AuthorName = reader.IsDBNull(5) ? "Unknown" : reader.GetString(5)
                });
            }
            return list;
        }

        public void AddAnnouncement(Announcement a)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO announcements (title, content, author_id, created_at) 
                                VALUES (@t, @c, @aid, @ca)";
            cmd.Parameters.AddWithValue("@t", a.Title);
            cmd.Parameters.AddWithValue("@c", a.Content);
            cmd.Parameters.AddWithValue("@aid", a.AuthorId);
            cmd.Parameters.AddWithValue("@ca", DateTime.UtcNow);
            cmd.ExecuteNonQuery();
        }

        public void DeleteAnnouncement(int id)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "DELETE FROM announcements WHERE id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // --- Global Settings ---
        public string GetGlobalSetting(string key, string defaultValue = "")
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT `value` FROM global_settings WHERE `key` = @k";
            cmd.Parameters.AddWithValue("@k", key);
            var res = cmd.ExecuteScalar();
            return res == null ? defaultValue : (string)res;
        }

        public void SetGlobalSetting(string key, string value)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "INSERT INTO global_settings (`key`, `value`) VALUES (@k, @v) ON DUPLICATE KEY UPDATE `value`=@v";
            cmd.Parameters.AddWithValue("@k", key);
            cmd.Parameters.AddWithValue("@v", value);
            cmd.ExecuteNonQuery();
        }

        // --- Helpers ---
        private static User ReadUser(MySqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Username = r.GetString(1),
            Email = r.GetString(2),
            PasswordHash = r.GetString(3),
            IsAdmin = r.GetBoolean(4),
            IsCeo = r.GetBoolean(5),
            Role = r.GetString(6),
            CreatedAt = r.GetDateTime(7),
            LastLogin = r.GetDateTime(8),
            WalletBalance = r.GetDecimal(9)
        };

        private static Game ReadGame(MySqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Title = r.GetString(1),
            Description = r.GetString(2),
            CoverImagePath = r.GetString(3),
            ExecutablePath = r.GetString(4),
            InstallPath = r.GetString(5),
            Price = r.GetDecimal(6),
            Category = r.GetString(7),
            Developer = r.GetString(8),
            ReleaseDate = r.GetDateTime(9),
            SizeBytes = r.GetInt64(10),
            PublisherUserId = r.GetInt32(11)
        };

        public void Dispose()
        {
            _conn?.Close();
            _conn?.Dispose();
        }
    }
}
