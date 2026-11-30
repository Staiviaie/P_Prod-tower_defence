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
        public int value { get; private set; }
        private int CurrentMovement = 0;
        private bool DirectionX = true;
        List<int> Path = new List<int>();

        public Enemy(int hp, int speed, int type, List<int> Movement, int value)
        {
            this.hp = hp;
            this.speed = speed;
            this.type = type;
            foreach (int movement in Movement)
            {
                Path.Add(movement);
            }
            Path[0] += Helper.Random_helper.Random(0, 60);
            this.value = value;
        }
        public void Move()
        {
            if (Path[CurrentMovement] == 0)
            {
                CurrentMovement++;
                DirectionX = !DirectionX;
            }
            else if(DirectionX)
            {
                if (Path[CurrentMovement] >= 1)
                {
                    if (Path[CurrentMovement] - speed < 0)
                    {
                        posX += Path[CurrentMovement];
                        Path[CurrentMovement] = 0;
                    }
                    else
                    {
                        posX += speed;
                        Path[CurrentMovement] -= speed;
                    }
                }
                else
                {
                    if (Path[CurrentMovement] + speed > 0)
                    {
                        posX -= Path[CurrentMovement];
                        Path[CurrentMovement] = 0;
                    }
                    else
                    {
                        posX -= speed;
                        Path[CurrentMovement] += speed;
                    }
                }
            }
            else
            {
                
                if (Path[CurrentMovement] >= 1)
                {   
                    if (Path[CurrentMovement] - speed < 0)
                    {
                        posY += Path[CurrentMovement];
                        Path[CurrentMovement] = 0;
                    }
                    else
                    {
                        posY += speed;
                        Path[CurrentMovement] -= speed;
                    }
                        
                }
                else
                {
                    if (Path[CurrentMovement] + speed > 0)
                    {
                        posY -= Path[CurrentMovement];
                        Path[CurrentMovement] = 0;
                    }
                    else
                    {
                        posY -= speed;
                        Path[CurrentMovement] += speed;
                    }
                }
            }
        }
    }
}
