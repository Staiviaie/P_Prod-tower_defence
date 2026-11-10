using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test_projet_P_Prod_RRT_modif_ia
{
    public class Towers
    {
        public int _range{get; private set;}
        private int _degat;
        public int width {get; private set;}
        public int height {get; private set; }
        public int posX {get; set;}
        public int posY {get; set;}
        public int cooldown { get; set; }

        public Towers(int range, int degat, int cooldown, int width, int height)
        {
            this._range = range;
            this._degat = degat;
            this.cooldown = cooldown;
            this.width = width;
            this.height = height;
        }

        public bool TowerShoot(Enemy enemy)
        {
            cooldown = 50;
            bool isDead = enemy.GetHit(_degat);
            if (isDead)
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
