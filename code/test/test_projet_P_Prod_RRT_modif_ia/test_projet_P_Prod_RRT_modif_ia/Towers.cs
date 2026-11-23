using System;
using System.Collections.Generic;
using System.Drawing;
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
        public int _degat{get; private set;}
        public int width {get; private set;}
        public int height {get; private set; }
        public int posX {get; set;}
        public int posY {get; set;}
        public int currentcooldown { get; set; }
        public int basecooldown { get; private set; }
        public int type { get; private set; }
        public bool hasShot { get; set; } = false;
        public int posXEnemy { get; set; }
        public int posYEnemy { get; set; }
        public int animationTime { get; private set; }
        public int animationTimeLeft { get; set; }

        public Towers(int range, int degat, int cooldown, int width, int height, int type, int animationTime)
        {
            this._range = range;
            this._degat = degat;
            this.basecooldown = cooldown;
            this.currentcooldown = cooldown;
            this.width = width;
            this.height = height;
            this.type = type;
            this.animationTime = animationTime;
            this.animationTimeLeft = animationTime;
        }
    }
}
