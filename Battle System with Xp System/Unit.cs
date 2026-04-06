using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Threading.Tasks;

namespace Battle_System_with_Xp_System
{
    public class Unit
    {
        public string Name { get; set; }
        public int CurrentHP { get; protected set; }
        public int MaxHP { get; protected set; }
        public int AttackPower { get; protected set; }

        public Unit(string name, int maxHp, int attack)
        {
            Name = name;
            MaxHP = maxHp;
            CurrentHP = maxHp;
            AttackPower = attack;
        }

        public bool TakeDamage(int dmg)
        {
            CurrentHP -= dmg;
            if (CurrentHP < 0) CurrentHP = 0;
            return IsDead();
        }

        public bool IsDead() => CurrentHP <= 0;

        public void Heal(int amount)
        {
            CurrentHP += amount;
            if (CurrentHP > MaxHP) CurrentHP = MaxHP;
        }
    }
}
