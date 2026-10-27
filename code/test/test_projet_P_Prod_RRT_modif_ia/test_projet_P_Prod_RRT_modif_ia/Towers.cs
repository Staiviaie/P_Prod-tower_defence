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
        public Panel Tower;

        private int _range;
        private int _degat;
        private int width;
        private int height;
        public int cooldown;

        public Towers(int range, int degat, int cooldown, int width, int height)
        {
            this.Tower = new Panel();
            this._range = range;
            this._degat = degat;
            this.cooldown = cooldown;
            this.width = width;
            this.height = height;
            Tower.Size = new System.Drawing.Size(width, height);
        }

        public bool TowerShoot(Enemy enemy)
        {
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
