using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using ResourceManagerGame.Data;
using ResourceManagerGame.Models;

namespace ResourceManagerGame.Forms
{
    public partial class GameForm : Form
    {
        private int userId;
        private User player;
        private Timer autoTimer;
        private Timer eventTimer;
        private Random rnd = new Random();
        private Label lblResources, lblPickaxe, lblAuto, lblCrit, lblMulti, lblLevelInfo;
        private Button btnClick, btnUpgradePickaxe, btnUpgradeAuto, btnUpgradeCrit, btnUpgradeMulti;
        private Button btnLeaderboard, btnAchievements;
        private ProgressBar pbExp;
        private long clickPower;

        // Для звуков (опционально)
        

        public GameForm(int userId)
        {
            this.userId = userId;
            LoadPlayer();
            SetupUI();
            StartAutoTimer();
            StartEventTimer();
            
        }

        

        private void LoadPlayer()
        {
            string sql = @"SELECT Id, Username, Resources, TotalResourcesEarned, PickaxeLevel, AutoMinerLevel,
                           CriticalChance, IncomeMultiplier, Level, CurrentExp, ExpToNextLevel, TotalClicks, TotalUpgrades
                           FROM Users WHERE Id = @id";
            using (var reader = DatabaseHelper.ExecuteReader(sql, ("@id", userId)))
            {
                if (reader.Read())
                {
                    player = new User
                    {
                        Id = reader.GetInt32(0),
                        Username = reader.GetString(1),
                        Resources = reader.GetInt64(2),
                        TotalResourcesEarned = reader.GetInt64(3),
                        PickaxeLevel = reader.GetInt32(4),
                        AutoMinerLevel = reader.GetInt32(5),
                        CriticalChance = reader.GetInt32(6),
                        IncomeMultiplier = reader.GetDouble(7),
                        Level = reader.GetInt32(8),
                        CurrentExp = reader.GetInt64(9),
                        ExpToNextLevel = reader.GetInt64(10),
                        TotalClicks = reader.GetInt32(11),
                        TotalUpgrades = reader.GetInt32(12)
                    };
                }
            }
            RecalcClickPower();
        }

        private void RecalcClickPower()
        {
            long basePower = 1 + player.PickaxeLevel;
            clickPower = (long)(basePower * player.IncomeMultiplier);
        }

        private void SetupUI()
        {
            this.Text = $"Менеджер ресурсов — {player.Username}";
            this.Size = new Size(600, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += GameForm_FormClosing;

            lblResources = new Label { Text = $"Ресурсы: {player.Resources}", Location = new Point(30, 20), AutoSize = true, Font = new Font("Arial", 14, FontStyle.Bold) };
            lblLevelInfo = new Label { Text = $"Уровень: {player.Level}  Опыт: {player.CurrentExp}/{player.ExpToNextLevel}", Location = new Point(30, 50), AutoSize = true };
            pbExp = new ProgressBar { Location = new Point(30, 80), Size = new Size(250, 20), Minimum = 0, Maximum = (int)player.ExpToNextLevel, Value = (int)player.CurrentExp };
            lblPickaxe = new Label { Text = $"Кирка ур.{player.PickaxeLevel} (+{player.PickaxeLevel} к клику)", Location = new Point(30, 110), AutoSize = true };
            lblAuto = new Label { Text = $"Автошахтёр ур.{player.AutoMinerLevel} (даёт {player.AutoMinerLevel}/сек)", Location = new Point(30, 140), AutoSize = true };
            lblCrit = new Label { Text = $"Крит шанс: {player.CriticalChance}% (x2)", Location = new Point(30, 170), AutoSize = true };
            lblMulti = new Label { Text = $"Множитель дохода: x{player.IncomeMultiplier:F1}", Location = new Point(30, 200), AutoSize = true };

            btnClick = new Button { Text = $"Копнуть (+{clickPower})", Location = new Point(30, 240), Size = new Size(180, 50), BackColor = Color.Gold, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnClick.Click += BtnClick_Click;

            btnUpgradePickaxe = new Button { Text = $"Улучшить кирку ({GetPickaxeCost()})", Location = new Point(30, 310), Size = new Size(200, 40) };
            btnUpgradePickaxe.Click += BtnUpgradePickaxe_Click;
            btnUpgradeAuto = new Button { Text = $"Купить автошахтёра ({GetAutoCost()})", Location = new Point(30, 360), Size = new Size(200, 40) };
            btnUpgradeAuto.Click += BtnUpgradeAuto_Click;
            btnUpgradeCrit = new Button { Text = $"Улучшить крит ({GetCritCost()})", Location = new Point(30, 410), Size = new Size(200, 40) };
            btnUpgradeCrit.Click += BtnUpgradeCrit_Click;
            btnUpgradeMulti = new Button { Text = $"Улучшить множитель ({GetMultiCost()})", Location = new Point(30, 460), Size = new Size(200, 40) };
            btnUpgradeMulti.Click += BtnUpgradeMulti_Click;

            btnLeaderboard = new Button { Text = "🏆 Рекорды", Location = new Point(450, 20), Size = new Size(100, 30) };
            btnLeaderboard.Click += (s, e) => new LeaderboardForm().ShowDialog();
            btnAchievements = new Button { Text = "🏅 Достижения", Location = new Point(450, 60), Size = new Size(100, 30) };
            btnAchievements.Click += (s, e) => new AchievementsForm(player.Id).ShowDialog();

            Controls.Add(lblResources);
            Controls.Add(lblLevelInfo);
            Controls.Add(pbExp);
            Controls.Add(lblPickaxe);
            Controls.Add(lblAuto);
            Controls.Add(lblCrit);
            Controls.Add(lblMulti);
            Controls.Add(btnClick);
            Controls.Add(btnUpgradePickaxe);
            Controls.Add(btnUpgradeAuto);
            Controls.Add(btnUpgradeCrit);
            Controls.Add(btnUpgradeMulti);
            Controls.Add(btnLeaderboard);
            Controls.Add(btnAchievements);
        }

        private long GetPickaxeCost() => 50 * (player.PickaxeLevel + 1);
        private long GetAutoCost() => 100 * (player.AutoMinerLevel + 1);
        private long GetCritCost() => 200 * (player.CriticalChance / 5 + 1);
        private long GetMultiCost() => 300 * (int)(player.IncomeMultiplier * 10);

        private void BtnClick_Click(object sender, EventArgs e)
        {
            long gain = clickPower;
            bool isCrit = rnd.Next(100) < player.CriticalChance;
            if (isCrit) gain *= 2;

            player.Resources += gain;
            player.TotalResourcesEarned += gain;
            player.TotalClicks++;
            AddExp(gain);

            UpdateUI();
            SavePlayer();

            // Звук клика
            

            // Анимация всплывающей цифры (просто метка)
            ShowFloatingNumber(gain, isCrit);
        }

        private void ShowFloatingNumber(long gain, bool isCrit)
        {
            Label lbl = new Label
            {
                Text = $"+{gain}",
                Location = new Point(btnClick.Location.X + 50, btnClick.Location.Y - 20),
                AutoSize = true,
                ForeColor = isCrit ? Color.Red : Color.Green,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            Controls.Add(lbl);
            Timer timer = new Timer();
            timer.Interval = 800;
            timer.Tick += (s, e) => { Controls.Remove(lbl); timer.Stop(); timer.Dispose(); };
            timer.Start();
        }

        private void AddExp(long gain)
        {
            player.CurrentExp += gain;
            while (player.CurrentExp >= player.ExpToNextLevel)
            {
                player.CurrentExp -= player.ExpToNextLevel;
                player.Level++;
                player.ExpToNextLevel = 100 + (player.Level - 1) * 50;
                // При повышении уровня небольшой бонус
                player.Resources += 500;
                MessageBox.Show($"Поздравляем! Вы достигли {player.Level} уровня! Бонус 500 ресурсов.", "Уровень повышен");
            }
            pbExp.Maximum = (int)player.ExpToNextLevel;
            pbExp.Value = (int)player.CurrentExp;
            lblLevelInfo.Text = $"Уровень: {player.Level}  Опыт: {player.CurrentExp}/{player.ExpToNextLevel}";
        }

        private void BtnUpgradePickaxe_Click(object sender, EventArgs e)
        {
            long cost = GetPickaxeCost();
            if (player.Resources >= cost)
            {
                player.Resources -= cost;
                player.PickaxeLevel++;
                player.TotalUpgrades++;
                RecalcClickPower();
                UpdateUI();
                SavePlayer();
                
                CheckAchievements();
            }
            else MessageBox.Show($"Не хватает! Нужно {cost}");
        }

        private void BtnUpgradeAuto_Click(object sender, EventArgs e)
        {
            long cost = GetAutoCost();
            if (player.Resources >= cost)
            {
                player.Resources -= cost;
                player.AutoMinerLevel++;
                player.TotalUpgrades++;
                UpdateUI();
                SavePlayer();
                
                CheckAchievements();
            }
            else MessageBox.Show($"Не хватает! Нужно {cost}");
        }

        private void BtnUpgradeCrit_Click(object sender, EventArgs e)
        {
            long cost = GetCritCost();
            if (player.Resources >= cost)
            {
                player.Resources -= cost;
                player.CriticalChance += 5;
                if (player.CriticalChance > 80) player.CriticalChance = 80;
                player.TotalUpgrades++;
                UpdateUI();
                SavePlayer();
                
                CheckAchievements();
            }
            else MessageBox.Show($"Не хватает! Нужно {cost}");
        }

        private void BtnUpgradeMulti_Click(object sender, EventArgs e)
        {
            long cost = GetMultiCost();
            if (player.Resources >= cost)
            {
                player.Resources -= cost;
                player.IncomeMultiplier += 0.1;
                player.TotalUpgrades++;
                RecalcClickPower();
                UpdateUI();
                SavePlayer();
                
                CheckAchievements();
            }
            else MessageBox.Show($"Не хватает! Нужно {cost}");
        }

        private void StartAutoTimer()
        {
            autoTimer = new Timer();
            autoTimer.Interval = 1000;
            autoTimer.Tick += AutoTimer_Tick;
            autoTimer.Start();
        }

        private void AutoTimer_Tick(object sender, EventArgs e)
        {
            if (player.AutoMinerLevel > 0)
            {
                long gain = player.AutoMinerLevel;
                player.Resources += gain;
                player.TotalResourcesEarned += gain;
                AddExp(gain);
                UpdateUI();
                SavePlayer();
            }
        }

        private void StartEventTimer()
        {
            eventTimer = new Timer();
            eventTimer.Interval = 30000; // каждые 30 секунд
            eventTimer.Tick += EventTimer_Tick;
            eventTimer.Start();
        }

        private void EventTimer_Tick(object sender, EventArgs e)
        {
            int eventType = rnd.Next(1, 7);
            string message = "";
            long amount = 0;
            switch (eventType)
            {
                case 1: // Находка
                    amount = rnd.Next(100, 501);
                    player.Resources += amount;
                    message = $"✨ Вы нашли клад! +{amount} ресурсов!";
                    break;
                case 2: // Обвал
                    amount = rnd.Next(50, 301);
                    player.Resources -= amount;
                    if (player.Resources < 0) player.Resources = 0;
                    message = $"💥 Обвал в шахте! Потеряно {amount} ресурсов.";
                    break;
                case 3: // Новый работник
                    player.AutoMinerLevel++;
                    message = $"👨‍🌾 К вам нанялся шахтёр! Автошахтёр +1 уровень.";
                    break;
                case 4: // Забастовка
                    if (player.AutoMinerLevel > 0)
                    {
                        player.AutoMinerLevel--;
                        message = $"⚠️ Шахтёры бастуют! Уровень автошахтёра -1.";
                    }
                    else message = $"🤝 Шахтёры довольны, но ничего не случилось.";
                    break;
                case 5: // Волшебная кирка
                    player.PickaxeLevel += 2;
                    RecalcClickPower();
                    message = $"🔮 Волшебная кирка! Уровень кирки +2!";
                    break;
                case 6: // Бонус множителя
                    player.IncomeMultiplier += 0.2;
                    RecalcClickPower();
                    message = $"🌟 Множитель дохода увеличен на 0.2!";
                    break;
            }
            if (!string.IsNullOrEmpty(message))
            {
                UpdateUI();
                SavePlayer();
                MessageBox.Show(message, "Случайное событие", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateUI()
        {
            lblResources.Text = $"Ресурсы: {player.Resources}";
            lblPickaxe.Text = $"Кирка ур.{player.PickaxeLevel} (+{player.PickaxeLevel} к клику)";
            lblAuto.Text = $"Автошахтёр ур.{player.AutoMinerLevel} (даёт {player.AutoMinerLevel}/сек)";
            lblCrit.Text = $"Крит шанс: {player.CriticalChance}% (x2)";
            lblMulti.Text = $"Множитель дохода: x{player.IncomeMultiplier:F1}";
            btnClick.Text = $"Копнуть (+{clickPower})";
            btnUpgradePickaxe.Text = $"Улучшить кирку ({GetPickaxeCost()})";
            btnUpgradeAuto.Text = $"Купить автошахтёра ({GetAutoCost()})";
            btnUpgradeCrit.Text = $"Улучшить крит ({GetCritCost()})";
            btnUpgradeMulti.Text = $"Улучшить множитель ({GetMultiCost()})";
            pbExp.Maximum = (int)player.ExpToNextLevel;
            pbExp.Value = (int)player.CurrentExp;
            lblLevelInfo.Text = $"Уровень: {player.Level}  Опыт: {player.CurrentExp}/{player.ExpToNextLevel}";
        }

        private void SavePlayer()
        {
            UserRepository.UpdateUser(player);
        }

        private void CheckAchievements()
        {
            // Достижения проверяются при открытии окна достижений, но можно и здесь триггерить
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SavePlayer();
            autoTimer?.Stop();
            eventTimer?.Stop();
        }
    }
}