using ResourceManagerGame.Models;
using System.Data.SQLite;

namespace ResourceManagerGame.Data
{
    public static class UserRepository
    {
        public static bool CreateUser(string username, string password)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string sql = "INSERT INTO Users (Username, PasswordHash) VALUES (@u, @h)";
            try
            {
                DatabaseHelper.ExecuteNonQuery(sql, ("@u", username), ("@h", hash));
                return true;
            }
            catch { return false; }
        }

        public static User GetUserByUsername(string username)
        {
            string sql = @"SELECT Id, Username, PasswordHash, CreatedAt, Resources, TotalResourcesEarned, 
                   PickaxeLevel, AutoMinerLevel, CriticalChance, IncomeMultiplier, Level, CurrentExp, 
                   ExpToNextLevel, TotalClicks, TotalUpgrades 
                   FROM Users WHERE Username = @u";
            using (var reader = DatabaseHelper.ExecuteReader(sql, ("@u", username)))
            {
                if (reader.Read())
                {
                    return new User
                    {
                        Id = reader.GetInt32(0),
                        Username = reader.GetString(1),
                        PasswordHash = reader.GetString(2),
                        CreatedAt = reader.GetDateTime(3),
                        Resources = reader.GetInt64(4),
                        TotalResourcesEarned = reader.GetInt64(5),
                        PickaxeLevel = reader.GetInt32(6),
                        AutoMinerLevel = reader.GetInt32(7),
                        CriticalChance = reader.GetInt32(8),
                        IncomeMultiplier = reader.GetDouble(9),
                        Level = reader.GetInt32(10),
                        CurrentExp = reader.GetInt64(11),
                        ExpToNextLevel = reader.GetInt64(12),
                        TotalClicks = reader.GetInt32(13),
                        TotalUpgrades = reader.GetInt32(14)
                    };
                }
                return null;
            }
        }

        public static bool VerifyPassword(string username, string password)
        {
            var user = GetUserByUsername(username);
            if (user == null) return false;
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }

        public static void UpdateUser(User user)
        {
            string sql = @"UPDATE Users SET 
                   Resources = @res, TotalResourcesEarned = @total, PickaxeLevel = @pick, AutoMinerLevel = @auto,
                   CriticalChance = @crit, IncomeMultiplier = @mult, Level = @lvl, CurrentExp = @exp,
                   ExpToNextLevel = @nextExp, TotalClicks = @clicks, TotalUpgrades = @upgrades
                   WHERE Id = @id";
            DatabaseHelper.ExecuteNonQuery(sql,
                ("@res", user.Resources),
                ("@total", user.TotalResourcesEarned),
                ("@pick", user.PickaxeLevel),
                ("@auto", user.AutoMinerLevel),
                ("@crit", user.CriticalChance),
                ("@mult", user.IncomeMultiplier),
                ("@lvl", user.Level),
                ("@exp", user.CurrentExp),
                ("@nextExp", user.ExpToNextLevel),
                ("@clicks", user.TotalClicks),
                ("@upgrades", user.TotalUpgrades),
                ("@id", user.Id));
        }
    }
}