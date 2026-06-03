using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ResourceManagerGame.Data;

namespace ResourceManagerGame.Forms
{
    public partial class AchievementsForm : Form
    {
        private int userId;
        private ListBox lbAchievements;
        private List<string> achievements = new List<string>();

        public AchievementsForm(int userId)
        {
            this.userId = userId;
            this.Text = "Достижения";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            lbAchievements = new ListBox { Location = new Point(20, 20), Size = new Size(440, 300), Font = new Font("Segoe UI", 10) };
            Button btnClose = new Button { Text = "Закрыть", Location = new Point(200, 340), Size = new Size(100, 30) };
            btnClose.Click += (s, e) => this.Close();
            Controls.Add(lbAchievements);
            Controls.Add(btnClose);
            LoadAchievements();
        }

        private void LoadAchievements()
        {
            // Получаем данные пользователя
            string sql = "SELECT TotalResourcesEarned, PickaxeLevel, AutoMinerLevel, TotalClicks, TotalUpgrades, Level, CriticalChance FROM Users WHERE Id = @id";
            long totalRes = 0;
            int pickLevel = 0, autoLevel = 0, clicks = 0, upgrades = 0, level = 0, crit = 0;
            using (var reader = DatabaseHelper.ExecuteReader(sql, ("@id", userId)))
            {
                if (reader.Read())
                {
                    totalRes = reader.GetInt64(0);
                    pickLevel = reader.GetInt32(1);
                    autoLevel = reader.GetInt32(2);
                    clicks = reader.GetInt32(3);
                    upgrades = reader.GetInt32(4);
                    level = reader.GetInt32(5);
                    crit = reader.GetInt32(6);
                }
            }

            // Проверка условий
            if (totalRes >= 1000) achievements.Add("💰 1000 ресурсов добыто");
            if (totalRes >= 10000) achievements.Add("💎 10000 ресурсов добыто");
            if (pickLevel >= 5) achievements.Add("⛏️ Кирка 5 уровня");
            if (pickLevel >= 10) achievements.Add("🏆 Кирка 10 уровня");
            if (autoLevel >= 3) achievements.Add("🤖 3 автошахтёра");
            if (autoLevel >= 10) achievements.Add("⚙️ 10 автошахтёров");
            if (clicks >= 1000) achievements.Add("🖱️ 1000 кликов");
            if (upgrades >= 20) achievements.Add("📈 20 улучшений");
            if (level >= 10) achievements.Add("🌟 10 уровень");
            if (crit >= 50) achievements.Add("💥 Крит шанс 50%");

            if (achievements.Count == 0)
                lbAchievements.Items.Add("Пока нет достижений. Играйте дальше!");
            else
                foreach (var ach in achievements)
                    lbAchievements.Items.Add("✔ " + ach);
        }
    }
}