using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Threading.Tasks;

namespace Battle_System_with_Xp_System
{
    public class Player : Unit
    {
        public int Level { get; private set; }
        public int CurrentXP { get; private set; }
        public int XPToNextLevel { get; private set; }

        public Player(string name, int maxHp, int attack)
            : base(name, maxHp, attack)
        {
            Level = 1;
            CurrentXP = 0;
            XPToNextLevel = 100;
        }

        public bool GainXP(int amount)
        {
            CurrentXP += amount;
            if (CurrentXP >= XPToNextLevel)
            {
                LevelUp();
                return true;
            }
            return false;
        }

        private void LevelUp()
        {
            Level++;
            CurrentXP -= XPToNextLevel;
            XPToNextLevel = (int)(XPToNextLevel * 1.5f);
            MaxHP += 20;
            CurrentHP = MaxHP;
            AttackPower += 5;
        }
    }
}

