using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Threading.Tasks;

namespace Battle_System_with_Xp_System
{
    public class Enemy : Unit
    {
         public int XPReward { get; private set; }

         public Enemy(string name, int maxHp, int attack, int xpReward)
                : base(name, maxHp, attack)
         {
             XPReward = xpReward;
         }
        

    }
}
