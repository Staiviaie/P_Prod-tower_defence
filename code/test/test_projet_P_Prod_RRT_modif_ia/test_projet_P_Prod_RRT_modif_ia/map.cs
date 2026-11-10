using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Reflection;
using test_projet_P_Prod_RRT_modif_ia.Properties;
using System.Runtime.Versioning;
using System.Diagnostics;

namespace test_projet_P_Prod_RRT_modif_ia
{
    public partial class map : Form
    {
        private const int TAILLESCREENX = 1500;
        private const int TAILLESCREENY = 800;

        private const int LOCABUTTON1_X = 300;
        private const int LOCABUTTON1_Y = 700;
        
        private const int TAILLECASESX = 100;
        private const int TAILLECASESY = 100;
        
        // Variables pour suivre l'état de la souris
        private bool isPanning = false;
        private Point mouseStartPos;

        // Variables représentant la position de la carte
        private int mapOffsetX;
        private int mapOffsetY;

        private bool orderfromtower = false;
        private bool DrawEnemy = false;
        private bool Lost = false;

        private int currentlocation_X;
        private int currentlocation_Y;

        private double casecursX;
        private double casecursY;

        private Button buttontour = new Button();
        private Button buttontestEnemy = new Button();
        private Label coordonnée = new Label();
        private Panel shadow_button = new Panel();

        private Point startPath = new Point(0,Resources.difficultée_3.Height / 2);

        private Timer gameTickTimer = new Timer();

        List<Enemy> allEnemy = new List<Enemy>();
        List<Towers> allTowers = new List<Towers>();
        List<Point> badPoints = new List<Point>();

        public map()
        {
            InitializeComponent();
            this.DoubleBuffered = true; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ClientSize = new System.Drawing.Size(TAILLESCREENX, TAILLESCREENY);
            shadow_button.Size = new Size(TAILLECASESX, TAILLECASESY);
            shadow_button.BackColor = Color.FromArgb(127, Color.White); // Semi-transparent

            // TRÈS IMPORTANT : Désactive le panel de l'ombre pour qu'il ne bloque pas la souris
            shadow_button.Enabled = false;

            //Timer pour les ticks
            gameTickTimer.Interval = 50;
            gameTickTimer.Tick += GameTick_Execute;
            gameTickTimer.Start();

            coordonnée.BackColor = Color.LightBlue;
            this.Controls.Add(coordonnée);

            buttontour.Text = "Tour 1";
            buttontour.Location = new Point(LOCABUTTON1_X, LOCABUTTON1_Y);
            buttontour.MouseDown += Button_pressed;
            this.Controls.Add(buttontour);

            buttontestEnemy.Text = "Spawn Enemy";
            buttontestEnemy.Location = new Point(LOCABUTTON1_X + 100, LOCABUTTON1_Y);
            buttontestEnemy.MouseDown += Button_enemy;
            this.Controls.Add(buttontestEnemy);

            badPoints.Add(new Point(100, 200));
        }

        private void GameTick_Execute(object sender, EventArgs e)
        {
            foreach (Towers towers in allTowers)
            {
                if (towers.cooldown == 0)
                {
                    TowerChoose(towers);
                }
                else
                {
                    if (towers.cooldown > 0)
                    {
                        towers.cooldown--;
                    }
                }
            }
            
            foreach (Enemy enemy in allEnemy)
            {
                enemy.Move();
                if(enemy.posX - mapOffsetX > Resources.difficultée_3.Width)
                {
                    Lost = true;
                }
            }
            DrawEnemy = true;
            this.Invalidate();
            DrawEnemy = false;
            if (Lost)
            {
                coordonnée.Text = "lost";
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
                
                foreach (Towers towers in allTowers)
                {
                    towers.posX = towers.posX + deltaX;
                    towers.posY = towers.posY + deltaY;
                }
                foreach (Enemy enemy in allEnemy)
                {
                    enemy.posX = enemy.posX + deltaX;
                    enemy.posY = enemy.posY + deltaY;
                }
                this.Invalidate();
            }
            // Cas B : On déplace l'ombre de la tour
            else if (orderfromtower)
            {
                Point clientCursorPos = this.PointToClient(Cursor.Position);
                casecursX = (clientCursorPos.X - (mapOffsetX % TAILLECASESX)) / TAILLECASESX;
                casecursY = (clientCursorPos.Y - (mapOffsetY % TAILLECASESY)) / TAILLECASESY;
                shadow_button.Location = new Point(Convert.ToInt32(Math.Floor(casecursX)) * TAILLECASESX + (mapOffsetX % TAILLECASESX),Convert.ToInt32(Math.Floor(casecursY)) * TAILLECASESY + (mapOffsetY % TAILLECASESY));
                this.Invalidate();
                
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
                    bool onBadPoint = false;
                    foreach (Point point in badPoints)
                    {
                        if (point.X == shadow_button.Location.X - mapOffsetX && point.Y == shadow_button.Location.Y - mapOffsetY)
                        {
                            onBadPoint = true;
                            break;
                        }
                    }
                    if (shadow_button.Location.X < mapOffsetX || shadow_button.Location.Y < mapOffsetY || shadow_button.Location.X > mapOffsetX + Resources.difficultée_3.Width - 1 || shadow_button.Location.Y > mapOffsetY + Resources.difficultée_3.Height - 1 || onBadPoint)
                    {
                        this.Controls.Remove(shadow_button);
                        orderfromtower = false;
                    }
                    else
                    {
                        bool occupiedpos = false;
                        foreach (Towers towers1 in allTowers)
                        {
                            if (towers1.posX == shadow_button.Location.X && towers1.posY == shadow_button.Location.Y)
                            {
                                occupiedpos = true;
                                this.Controls.Remove(shadow_button);
                                orderfromtower = false;
                            }
                        }
                        if (!occupiedpos)
                        {
                            Towers towers = new Towers(5, 1, 50, TAILLECASESX, TAILLECASESY);
                            towers.posX = shadow_button.Location.X;
                            towers.posY = shadow_button.Location.Y;
                            this.allTowers.Add(towers);

                            this.Controls.Remove(shadow_button);
                            orderfromtower = false;
                        }

                    }
                }
            }
        }


        // 4. Dessin de la carte
        protected override void OnPaint(PaintEventArgs e)
        {
            if (!DrawEnemy)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;

                if (orderfromtower)
                {
                    // Si on place une tour, on garde le fond statique à sa dernière position
                    
                    g.DrawImage(Resources.difficultée_3, currentlocation_X, currentlocation_Y);
                    foreach (Towers towers in allTowers)
                    {
                        g.FillRectangle(Brushes.Blue, towers.posX, towers.posY, towers.width, towers.height);
                    }
                }
                else
                {
                    currentlocation_X = mapOffsetX;
                    currentlocation_Y = mapOffsetY;

                    g.DrawImage(Resources.difficultée_3, currentlocation_X, currentlocation_Y);
                    foreach (Towers towers in allTowers)
                    {
                        g.FillRectangle(Brushes.Blue, towers.posX, towers.posY, towers.width, towers.height);
                    }
                    //coordonnée.Text = Convert.ToString("X : " + mapOffsetX + "  Y : " + mapOffsetY);
                    coordonnée.Location = new Point(10, 10);
                }
            }

            PaintEnemy(e);
        }

        private void PaintEnemy(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            foreach (Enemy enemy in allEnemy)
            {
                g.DrawImage(Resources.Enemy_1, enemy.posX, enemy.posY);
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
                shadow_button.BringToFront();
                this.Controls.Add(shadow_button);
                
            }
        }

        private void Button_enemy(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                NewEnemy();
            }
        }

        private void NewEnemy()
        {
            Enemy enemy = new Enemy(2, 5);
            enemy.posX = startPath.X + mapOffsetX;
            enemy.posY = startPath.Y + mapOffsetY;
            this.allEnemy.Add(enemy);
        }
        
        public void EnemyISDead(Enemy enemy)
        {
            this.allEnemy.Remove(enemy);
        }

        private void TowerChoose(Towers towers)
        {
            if (allEnemy.Count != 0)
            {
                int enemychosen = Helper.Random_helper.Random(0, allEnemy.Count);

                bool isDead = towers.TowerShoot(allEnemy[enemychosen]);
                if (isDead)
                {
                    EnemyISDead(allEnemy[enemychosen]);
                }

            }
        }
        
    }
}
