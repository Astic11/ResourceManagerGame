using System;
using System.Drawing;
using System.Data.SQLite;
using System.Windows.Forms;
using ResourceManagerGame.Data;

namespace ResourceManagerGame.Forms
{
    public partial class LeaderboardForm : Form
    {
        private ListBox lbLeaderboard;

        public LeaderboardForm()
        {
            this.Text = "Таблица рекордов";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            lbLeaderboard = new ListBox { Location = new Point(20, 20), Size = new Size(340, 400), Font = new Font("Consolas", 10) };
            Button btnClose = new Button { Text = "Закрыть", Location = new Point(150, 430), Size = new Size(100, 30) };
            btnClose.Click += (s, e) => this.Close();
            Controls.Add(lbLeaderboard);
            Controls.Add(btnClose);
            LoadLeaderboard();
        }

        private void LoadLeaderboard()
        {
            string sql = "SELECT Username, TotalResourcesEarned FROM Users ORDER BY TotalResourcesEarned DESC LIMIT 20";
            using (var reader = DatabaseHelper.ExecuteReader(sql))
            {
                int rank = 1;
                while (reader.Read())
                {
                    string name = reader.GetString(0);
                    long total = reader.GetInt64(1);
                    lbLeaderboard.Items.Add($"{rank++}. {name} — {total} ресурсов");
                }
            }
            if (lbLeaderboard.Items.Count == 0)
                lbLeaderboard.Items.Add("Нет данных");
        }
    }
}