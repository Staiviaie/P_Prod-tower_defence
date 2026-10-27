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
        int posX;
        int posY;
        public Panel EnemyPanel { get; private set; }
        string currentDirectory = Directory.GetCurrentDirectory();

        public Enemy(int hp, int speed)
        {
            EnemyPanel = new Panel();
            EnemyPanel.BackgroundImage = Image.FromFile(currentDirectory + "\\Ressources\\EnemyType1.png");
            EnemyPanel.BackColor = Color.Transparent;
            EnemyPanel.Location = new Point(20, 20);
            EnemyPanel.Size = new Size(48, 48);
            this.hp = hp;
            this.speed = speed;
        }
        
        public void Move()
        {
            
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
