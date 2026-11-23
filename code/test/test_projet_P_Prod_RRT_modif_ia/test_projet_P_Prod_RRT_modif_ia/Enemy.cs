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
        public int hp {get; set;}
        public int speed;
        public int posX;
        public int posY;
        public int type { get; private set; }

        public Enemy(int hp, int speed, int type)
        {
            this.hp = hp;
            this.speed = speed;
            this.type = type;
        }
        public void Move()
        {
            //TODO move path (random + up down depending position etc..)
            posX += speed;
        }
    }
}
