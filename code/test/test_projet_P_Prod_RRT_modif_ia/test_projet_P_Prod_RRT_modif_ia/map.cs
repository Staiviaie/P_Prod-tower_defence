using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace test_projet_P_Prod_RRT_modif_ia
{
    public partial class map : Form
    {
        private const int TAILLESCREENX = 1500;
        private const int TAILLESCREENY = 800;

        private const int TAILLEMAPX = 3000;
        private const int TAILLEMAPY = 800;

        private const int LOCABUTTON1_X = 300;
        private const int LOCABUTTON1_Y = 700;

        private int nbCasesX;
        private int nbCasesY;
        
        private const int TAILLECASESX = 100;
        private const int TAILLECASESY = 100;
        
        // Variables pour suivre l'état de la souris
        private bool isPanning = false;
        private Point mouseStartPos;

        // Variables représentant la position de la carte
        private int mapOffsetX;
        private int mapOffsetY;
        private bool orderfromtower = false;

        private int currentlocation_X;
        private int currentlocation_Y;

        private double casecursX;
        private double casecursY;

        private Button buttontest = new Button();
        private Label label1 = new Label();
        private Panel shadow_button = new Panel();

        List<Enemy> allEnemy = new List<Enemy>();
        List<Towers> allTowers = new List<Towers>();

        public map()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            GameLoop();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ClientSize = new System.Drawing.Size(TAILLESCREENX, TAILLESCREENY);
            shadow_button.Size = new Size(TAILLECASESX, TAILLECASESY);
            shadow_button.BackColor = Color.FromArgb(127, Color.White); // Semi-transparent

            // TRÈS IMPORTANT : Désactive le panel de l'ombre pour qu'il ne bloque pas la souris
            shadow_button.Enabled = false;

            label1.BackColor = Color.LightBlue;
            this.Controls.Add(label1);

            buttontest.Text = "Tour 1";
            buttontest.Location = new Point(LOCABUTTON1_X, LOCABUTTON1_Y);
            buttontest.MouseDown += Button_pressed;
            this.Controls.Add(buttontest);

            
        }

        public void GameLoop()
        {
            foreach (Towers towers in allTowers)
            {
                if (towers.cooldown == 0)
                {
                    TowerChoose(towers);
                }
                else
                {
                    towers.cooldown--;
                }
            }
        }



        // 1. Gestion du clic de la souris sur la form
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && !orderfromtower)
            {
                isPanning = true;
                mouseStartPos = e.Location;
            }
        }

        // 2. Gestion du mouvement de la souris
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // Cas A : On déplace la carte
            if (isPanning)
            {
                int deltaX = e.X - mouseStartPos.X;
                int deltaY = e.Y - mouseStartPos.Y;

                mapOffsetX += deltaX;
                mapOffsetY += deltaY;

                mouseStartPos = e.Location;
                this.Invalidate();
                foreach (Towers towers in allTowers)
                {
                    int oldLocationX = towers.Tower.Location.X + deltaX;
                    int oldLocationY = towers.Tower.Location.Y + deltaY;
                    towers.Tower.Location = new Point(oldLocationX, oldLocationY);
                }
            }
            // Cas B : On déplace l'ombre de la tour
            else if (orderfromtower)
            {
                Point clientCursorPos = this.PointToClient(Cursor.Position);
                casecursX = (clientCursorPos.X - (mapOffsetX % TAILLECASESX)) / TAILLECASESX;
                casecursY = (clientCursorPos.Y - (mapOffsetY % TAILLECASESY)) / TAILLECASESY;
                shadow_button.Location = new Point(Convert.ToInt32(Math.Floor(casecursX)) * TAILLECASESX + (mapOffsetX % TAILLECASESX),Convert.ToInt32(Math.Floor(casecursY)) * TAILLECASESY + (mapOffsetY % TAILLECASESY));
                
            }
        }

        // 3. Relâchement de la souris sur la form
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                if (isPanning)
                {
                    isPanning = false;
                }

                // Si on était en train de placer une tour, on valide le dépôt au relâchement
                if (orderfromtower)
                {
                    if (shadow_button.Location.X < mapOffsetX || shadow_button.Location.Y < mapOffsetY || shadow_button.Location.X > mapOffsetX + TAILLEMAPX - 1 || shadow_button.Location.Y > mapOffsetY + TAILLEMAPY - 1)
                    {
                        this.Controls.Remove(shadow_button);
                        orderfromtower = false;
                    }
                    else
                    {
                        Towers towers = new Towers(4, 5, 3, TAILLECASESX, TAILLECASESY);
                        towers.Tower.Location = shadow_button.Location;
                        towers.Tower.BringToFront();
                        towers.Tower.Enabled = false;
                        towers.Tower.BackColor = Color.Blue;
                        this.Controls.Add(towers.Tower);
                        this.allTowers.Add(towers);

                        this.Controls.Remove(shadow_button);
                        orderfromtower = false;

                    }
                }
            }
        }


        // 4. Dessin de la carte
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (orderfromtower)
            {
                // Si on place une tour, on garde le fond statique à sa dernière position
                g.FillRectangle(Brushes.DarkGreen, currentlocation_X, currentlocation_Y, TAILLEMAPX, TAILLEMAPY);
            }
            else
            {
                currentlocation_X = mapOffsetX;
                currentlocation_Y = mapOffsetY;

                g.FillRectangle(Brushes.DarkGreen, currentlocation_X, currentlocation_Y, TAILLEMAPX, TAILLEMAPY);
                
                label1.Text = Convert.ToString("X : " + mapOffsetX + "  Y : " + mapOffsetY);
                label1.Location = new Point(10, 10);
            }
        }

        // 5. Clic sur le bouton de la tour pour l'attraper
        private void Button_pressed(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                orderfromtower = true;

                // ASTUCE CRUCIALE : On force le bouton à relâcher la souris.
                // Ainsi, c'est la Form qui va récupérer le MouseMove et le MouseUp.
                ((Button)sender).Capture = false;

                // Récupère la position exacte de la souris par rapport à la fenêtre
                Point clientCursorPos = this.PointToClient(Cursor.Position);

                // Positionne l'ombre instantanément sous la souris
                shadow_button.Location = new Point(clientCursorPos.X - (shadow_button.Width / 2), clientCursorPos.Y - (shadow_button.Height / 2));

                if (!this.Controls.Contains(shadow_button))
                {
                    this.Controls.Add(shadow_button);
                }
                shadow_button.BringToFront();
            }
        }
        private void NewEnemy()
        {
            Enemy enemy = new Enemy(30, 20);
            this.Controls.Add(enemy.EnemyPanel);
            this.allEnemy.Add(enemy);
        }
        
        public void EnemyISDead(Enemy enemy)
        {
            this.Controls.Remove(enemy.EnemyPanel);
            this.allEnemy.Remove(enemy);
        }

        private void TowerChoose(Towers towers)
        {
            int enemychosen = Helper.Random_helper.Random(0, allEnemy.Count);
            bool isDead = towers.TowerShoot(allEnemy[enemychosen]);
            if (isDead)
            {
                EnemyISDead(allEnemy[enemychosen]);
            }
            GameLoop();
        }
        
    }
}
