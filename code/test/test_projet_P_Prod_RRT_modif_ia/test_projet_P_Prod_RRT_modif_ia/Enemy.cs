using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using test_projet_P_Prod_RRT_modif_ia.Properties;

namespace test_projet_P_Prod_RRT_modif_ia
{
    public class Enemy
    {
        public int hp {get; private set;}
        int speed;
        public int posX;
        public int posY;

        public Enemy(int hp, int speed)
        {
            this.hp = hp;
            this.speed = speed;
        }
        
        public void Move()
        {
            posX += speed;
        }
        public bool GetHit(int damage)
        {
            hp -= damage;
            if (hp <= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
    }
}
