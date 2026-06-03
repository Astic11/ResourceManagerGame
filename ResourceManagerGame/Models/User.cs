using System;

namespace ResourceManagerGame.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public long Resources { get; set; }
        public long TotalResourcesEarned { get; set; }
        public int PickaxeLevel { get; set; }
        public int AutoMinerLevel { get; set; }

        // Новые поля
        public int CriticalChance { get; set; }   // шанс крита в процентах (0-100)
        public double IncomeMultiplier { get; set; } // множитель всего дохода
        public int Level { get; set; }            // уровень игрока
        public long CurrentExp { get; set; }      // опыт для уровня
        public long ExpToNextLevel { get; set; }  // опыт до след уровня (рассчитывается)
        public int TotalClicks { get; set; }      // для достижений
        public int TotalUpgrades { get; set; }    // для достижений

        public User()
        {
            CriticalChance = 5;     // базовый шанс 5%
            IncomeMultiplier = 1.0;
            Level = 1;
            CurrentExp = 0;
            ExpToNextLevel = 100;
            TotalClicks = 0;
            TotalUpgrades = 0;
        }
    }
}