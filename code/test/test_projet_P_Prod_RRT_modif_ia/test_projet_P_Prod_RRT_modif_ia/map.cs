using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Reflection;
using test_projet_P_Prod_RRT_modif_ia.Properties;
using System.Runtime.Versioning;
using System.Diagnostics;
using test_projet_P_Prod_RRT_modif_ia.Helper;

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
        private bool ShadowBEnable = false;
        private bool Pause = false;
        private bool hasLost = false;
        private bool hasWon = false;

        private int currentlocation_X;
        private int currentlocation_Y;
        private int shadowButtonLocationX;
        private int shadowButtonLocationY;
        private int executeTick;
        private int tailleMapX = Resources.difficultée_3.Width;
        private int tailleMapY = Resources.difficultée_3.Height;
        private int tailleEnemyX = Resources.Enemy_3.Width;
        private int tailleEnemyY = Resources.Enemy_3.Height;

        private int nbEnemy1 = 100;
        private int nbEnemy2 = 60;
        private int nbEnemy3 = 40;
        private int chances = 20;
        private int orderingButton = 0;
        private int lifeLeft = 3;
        private int totalPoints = 0;
        private int enemyNb = 0;
        private int Gold = Map_3.startGold;
        private int towerPrice;
        private int FPS;

        private double casecursX;
        private double casecursY;

        private double _currentFps = 0;
        private int _frameCount = 0;
        private Stopwatch _stopwatch = new Stopwatch();

        private Button buttontour1 = new Button();
        private Button buttontour2 = new Button();
        private Button buttonDestroy = new Button();
        private Button buttonPause = new Button();

        private Point startPath = new Point(0,Resources.difficultée_3.Height / 2);

        private Timer gameTickTimer = new Timer();

        List<Enemy> allEnemy = new List<Enemy>();
        List<Towers> allTowers = new List<Towers>();
        List<int> enemyEnd = new List<int>();
        List<DateTime> Frames = new List<DateTime>();

        SolidBrush whiteTranspa = new SolidBrush(Color.FromArgb(128, 255, 255, 255));

        private readonly Stopwatch _sw = Stopwatch.StartNew();
        private readonly Queue<long> _frameTimes = new Queue<long>();

        public map()
        {
            InitializeComponent();
            this.DoubleBuffered = true; 

            _stopwatch.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ClientSize = new System.Drawing.Size(TAILLESCREENX, TAILLESCREENY);

            //Timer pour les ticks
            gameTickTimer.Interval = 12; // ~60 FPS
            gameTickTimer.Tick += GameTick_Execute;
            gameTickTimer.Start();

            buttontour1.Text = "Tour 1\n100 Gold";
            buttontour1.Location = new Point(LOCABUTTON1_X, LOCABUTTON1_Y);
            buttontour1.MouseDown += Button_pressed;
            buttontour1.Tag = 1;
            buttontour1.Height = 40;
            this.Controls.Add(buttontour1);

            buttontour2.Text = "Tour 2\n300 Gold";
            buttontour2.Location = new Point(LOCABUTTON1_X + 100, LOCABUTTON1_Y);
            buttontour2.MouseDown += Button_pressed;
            buttontour2.Tag = 2;
            buttontour2.Height = 40;
            this.Controls.Add(buttontour2);

            buttonDestroy.Text = "Remove \nTower";
            buttonDestroy.Location = new Point(LOCABUTTON1_X + 200, LOCABUTTON1_Y);
            buttonDestroy.MouseDown += Button_pressed;
            buttonDestroy.Tag = 3;
            buttonDestroy.Height = 40;
            this.Controls.Add(buttonDestroy);

            buttonPause.Text = "Pause";
            buttonPause.Location = new Point(TAILLESCREENX - 100, 50);
            buttonPause.Height = 30;
            buttonPause.MouseDown += ButtonPause;
            this.Controls.Add(buttonPause);
        }

        private void GameTick_Execute(object sender, EventArgs e)
        {
            if (!Pause)
            {
                if (executeTick >= 5)
                {
                    enemyNb = 0;
                    foreach (Enemy enemy in allEnemy)
                    {
                        enemy.Move();
                        if (enemy.posX > tailleMapX)
                        {
                            lifeLeft--;
                            enemyEnd.Add(enemyNb);
                        }
                        enemyNb++;
                    }
                    foreach (int enemyID in enemyEnd)
                    {
                        allEnemy.Remove(allEnemy[enemyID]);
                    }
                    enemyEnd.Clear();

                    foreach (Towers towers in allTowers)
                    {
                        if (towers.currentcooldown <= 0)
                        {
                            TowerChoose(towers);
                        }
                        else
                        {
                            towers.currentcooldown--;
                        }
                    }


                    executeTick = 0;
                    if (nbEnemy1 + nbEnemy2 + nbEnemy3 <= 0) {
                        if(!hasWon)
                        {
                            hasWon = true;
                            gameTickTimer.Stop();
                            MessageBox.Show("Vous avez gagner !");
                        }
                        
                    }

                    switch (Random_helper.Random(0, chances))
                    {
                        case 1:
                            if (nbEnemy1 != 0)
                            { NewEnemy(1); nbEnemy1--; }
                            break;
                        case 2:
                            if (nbEnemy2 != 0)
                            { NewEnemy(2); nbEnemy2--; }
                            break;
                        case 3:
                            if (nbEnemy3 != 0)
                            { NewEnemy(3); nbEnemy3--; }
                            break;
                    }
                    if (nbEnemy1 + nbEnemy2 + nbEnemy3 < 100 && nbEnemy1 + nbEnemy2 + nbEnemy3 >= 40)
                    {
                        chances = 4;
                    }
                    else if (nbEnemy1 + nbEnemy2 + nbEnemy3 < 40) chances = 20;
                    
                    

                    if (lifeLeft <= 0)
                    {
                        if (!hasLost)
                        {
                            hasLost = true;
                            gameTickTimer.Stop(); // Arrête le jeu si perdu
                            MessageBox.Show("Vous avez perdu");

                        }

                    }
                    Gold++;
                }
                
                executeTick++;

                // On demande simplement de redessiner l'écran à chaque tick
                
            }
            this.Invalidate();
        }



        // 1. Gestion du clic de la souris sur la form
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Right)
            {
                isPanning = true;
                orderfromtower = false;
                ShadowBEnable = false;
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
            }

            // Cas B : On déplace l'ombre de la tour
            if (orderfromtower)
            {
                ShadowBEnable = true;
                Point clientCursorPos = this.PointToClient(Cursor.Position);
                casecursX = (clientCursorPos.X - (mapOffsetX % TAILLECASESX)) / TAILLECASESX;
                casecursY = (clientCursorPos.Y - (mapOffsetY % TAILLECASESY)) / TAILLECASESY;
                shadowButtonLocationX = Convert.ToInt32(Math.Floor(casecursX)) * TAILLECASESX + (mapOffsetX % TAILLECASESX);
                shadowButtonLocationY = Convert.ToInt32(Math.Floor(casecursY)) * TAILLECASESY + (mapOffsetY % TAILLECASESY);
            }
        }

        // 3. Relâchement de la souris sur la form
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                // Si on était en train de placer une tour, on valide le dépôt au relâchement
                if (orderfromtower)
                {
                    bool onBadPoint = false;
                    foreach (Point point in Map_3.badPoints)
                    {
                        if (point.X == shadowButtonLocationX - mapOffsetX && point.Y == shadowButtonLocationY - mapOffsetY)
                        {
                            onBadPoint = true;
                            break;
                        }
                    }
                    if (shadowButtonLocationX < mapOffsetX || shadowButtonLocationY < mapOffsetY || shadowButtonLocationX > mapOffsetX + tailleMapX - 1 || shadowButtonLocationY > mapOffsetY + tailleMapY - 1 || onBadPoint) {
                        MessageBox.Show("Position invalide");
                    }
                    else
                    {
                        bool occupiedpos = false;
                        foreach (Towers towers1 in allTowers)
                        {
                            if (towers1.posX == shadowButtonLocationX - mapOffsetX && towers1.posY == shadowButtonLocationY - mapOffsetY)
                            {
                                occupiedpos = true;
                            }
                        }

                        if (!occupiedpos)
                        {
                            switch (orderingButton)
                            {
                                case 1:
                                    if (Gold >= towerPrice)
                                    {
                                        Towers towers1 = new Towers(200, 1, 10, TAILLECASESX, TAILLECASESY, orderingButton, 3);
                                        towers1.posX = shadowButtonLocationX - mapOffsetX;
                                        towers1.posY = shadowButtonLocationY - mapOffsetY;
                                        this.allTowers.Add(towers1);
                                        Gold -= towerPrice;
                                        towerPrice = 0;
                                        break;
                                    }
                                    MessageBox.Show("Pas asser de 'Gold'");
                                    break;
                                case 2:
                                    if (Gold >= towerPrice)
                                    {
                                        Towers towers2 = new Towers(500, 2, 30, TAILLECASESX, TAILLECASESY, orderingButton, 30);
                                        towers2.posX = shadowButtonLocationX - mapOffsetX;
                                        towers2.posY = shadowButtonLocationY - mapOffsetY;
                                        this.allTowers.Add(towers2);
                                        Gold -= towerPrice;
                                        towerPrice = 0;
                                        break;
                                    }
                                    MessageBox.Show("Pas asser de 'Gold'");
                                    break;

                            }
                        }
                        else if (orderingButton == 3)
                        {
                            foreach (Towers towers in this.allTowers)
                            {
                                if (shadowButtonLocationX - mapOffsetX == towers.posX && shadowButtonLocationY - mapOffsetY == towers.posY)
                                {
                                    switch(towers.type)
                                    {
                                        case 1:
                                            Gold += 50;
                                            break;
                                        case 2:
                                            Gold += 150;
                                            break;
                                    }
                                    allTowers.Remove(towers);
                                    break;
                                }

                            }
                        }

                    }
                    ShadowBEnable = false;
                    orderfromtower = false;
                }
            }
            
            if (e.Button == MouseButtons.Right)
            {
                if (isPanning)
                {
                    isPanning = false;
                }
            }
        }


        // 4. Dessin de la carte
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            DateTime dateTime = DateTime.Now;
            Frames.Add(dateTime);
            FPS = 0;
            
            for (int i = 0; i < Frames.Count; i++)
            {
                if (dateTime.Second - Frames[i].Second == 0)
                {
                     FPS++;
                }
                else if(dateTime.Second - Frames[i].Second == 1 || dateTime.Second - Frames[i].Second == -59)
                {
                    if (dateTime.Millisecond + Frames[i].Millisecond > 1000) Frames.Remove(Frames[i]);
                    else FPS++;  
                }
                else
                {
                    Frames.Remove(Frames[i]);
                }
                
            }


            _frameCount++;

            // 2. Vérifier si 1 seconde (1000 millisecondes) s'est écoulée
            if (_stopwatch.ElapsedMilliseconds >= 1000)
            {
                // Calcul précis des FPS (en tenant compte du temps exact écoulé)
                _currentFps = _frameCount * 1000.0 / _stopwatch.ElapsedMilliseconds;

                // Réinitialiser le compteur et redémarrer le chronomètre
                _frameCount = 0;
                _stopwatch.Restart();
            }

            // --- RENDU GRAPHIQUE ---
            // Affiche les FPS en haut à gauche de la fenêtre
            string fpsText = $"FPS AI 1: {_currentFps:F1}";

            long now = _sw.ElapsedMilliseconds;
            _frameTimes.Enqueue(now);

            // On retire proprement tout ce qui a plus de 1000 ms (1 seconde)
            while (_frameTimes.Count > 0 && (now - _frameTimes.Peek()) > 1000)
            {
                _frameTimes.Dequeue();
            }

            int fpsTempsReel = _frameTimes.Count;


            // 1. Dessiner le fond
            currentlocation_X = mapOffsetX;
            currentlocation_Y = mapOffsetY;
            
            g.DrawImage(Resources.difficultée_3, currentlocation_X, currentlocation_Y);

            g.DrawImage(Resources.chateau, mapOffsetX  + tailleMapX, mapOffsetY+380);
            

            if(ShadowBEnable)
            g.FillRectangle(whiteTranspa, shadowButtonLocationX, shadowButtonLocationY, TAILLECASESX, TAILLECASESY);
            // 2. Dessiner les tours (Position Monde + Offset de la map)
            foreach (Towers towers in allTowers)
            {
                switch (towers.type)
                {
                    case 1:
                        g.DrawImage(Resources.Tower_1, towers.posX + mapOffsetX, towers.posY + mapOffsetY, towers.width, towers.height);
                        break;
                    case 2:
                        g.DrawImage(Resources.Tower_2, towers.posX + mapOffsetX, towers.posY + mapOffsetY, towers.width, towers.height);
                        break;
                }

                if (towers.hasShot)
                {
                    int tireX = towers.posX + mapOffsetX + towers.width/2;
                    int tireY = towers.posY + mapOffsetY + towers.height/2;
                    if (towers.animationTimeLeft > 0)
                    {
                        switch (towers.type)
                        {
                            case 1:
                                Pen pen = new Pen(Brushes.Red, 2);
                                g.DrawLine(pen, tireX, tireY, towers.posXEnemy + mapOffsetX + tailleEnemyX / 2, towers.posYEnemy + mapOffsetY + tailleEnemyY / 2);
                                break;
                            case 2:
                                Pen pen1 = new Pen(Brushes.Green, 2);
                                g.DrawLine(pen1, tireX, tireY, towers.posXEnemy + mapOffsetX + tailleEnemyX / 2, towers.posYEnemy + mapOffsetY + tailleEnemyY / 2);
                                break;
                        }

                        towers.animationTimeLeft--;
                    }
                    else
                    {
                        towers.animationTimeLeft = towers.animationTime;
                        towers.posYEnemy = 0;
                        towers.posXEnemy = 0;
                        towers.hasShot = false;
                    }
                }
                using (Font cooldownFont = new Font("Arial", 12f, FontStyle.Regular, GraphicsUnit.Pixel))
                    g.DrawString($"{towers.currentcooldown}", cooldownFont, Brushes.Black, new Point(towers.posX + mapOffsetX, towers.posY + mapOffsetY));
            }

            // 3. Dessiner les ennemis (Position Monde + Offset de la map)
            foreach (Enemy enemy in allEnemy)
            {
                switch(enemy.type)
                {
                    case 1:
                        g.DrawImage(Resources.Enemy_1, enemy.posX + mapOffsetX, enemy.posY + mapOffsetY);
                        break;
                    case 2:
                        g.DrawImage(Resources.Enemy_2, enemy.posX + mapOffsetX, enemy.posY + mapOffsetY);
                        break;
                    case 3:
                        g.DrawImage(Resources.Enemy_3, enemy.posX + mapOffsetX, enemy.posY + mapOffsetY);
                        break;
                }
            }
            using (Font infoFont = new Font("Arial", 24f, FontStyle.Bold, GraphicsUnit.Pixel))
                g.DrawString($"Lifes : {lifeLeft} \tPoints : {totalPoints} \tGold : {Gold}\t{fpsText}\tFPS AI 2: {fpsTempsReel} \tMy FPS : {FPS}", infoFont, Brushes.Black, new Point(0, 0));
        }


        // 5. Clic sur le bouton de la tour pour l'attraper
        private void Button_pressed(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                orderfromtower = true;
                ShadowBEnable = true;
                Button button = (Button)sender;
                
                switch(button.Tag)
                {
                    case 1:
                        orderingButton = 1;
                        towerPrice = 100;
                        break;
                    case 2:
                        orderingButton = 2;
                        towerPrice = 300;
                        break;
                    case 3:
                        orderingButton = 3;
                        break;
                }

                // ASTUCE CRUCIALE : On force le bouton à relâcher la souris.
                // Ainsi, c'est la Form qui va récupérer le MouseMove et le MouseUp.
                ((Button)sender).Capture = false;

                // Récupère la position exacte de la souris par rapport à la fenêtre
                Point clientCursorPos = this.PointToClient(Cursor.Position);

                // Positionne l'ombre instantanément sous la souris
                shadowButtonLocationX = clientCursorPos.X - (TAILLECASESX / 2);
                shadowButtonLocationY = clientCursorPos.Y - (TAILLECASESY / 2);
                
            }
        }

        private void ButtonPause(object sender, MouseEventArgs e)
        {
            Pause = !Pause;
        }
        private void Button_enemy(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Button button = (Button)sender;
                
                NewEnemy(Convert.ToInt32(button.Tag));
            }
        }

        private void NewEnemy(int type)
        {
            int hp = 0;
            int speed = 0;
            int value = 0;
            switch(type)
            {
                case 1:
                    hp = 1;
                    speed = 2;
                    value = 1;
                    break;

                case 2:
                    hp = 2;
                    speed = 3;
                    value = 2;
                    break;
                case 3:
                    hp = 5;
                    speed = 1;
                    value = 5;
                    break;
                
            }
            Enemy enemy = new Enemy(hp, speed, type, Map_3.ChoosePath(), value);
            enemy.posX = startPath.X;
            enemy.posY = startPath.Y - Random_helper.Random(10, 70);
            this.allEnemy.Add(enemy);
        }

        private void TowerChoose(Towers towers)
        {
            if (allEnemy.Count != 0)
            {
                List<Enemy> enemyList = new List<Enemy>();
                
                foreach(Enemy enemy1 in allEnemy)
                {
                    if (Math.Sqrt(Math.Pow(towers.posX + 50 - (enemy1.posX + tailleEnemyX / 2), 2) + Math.Pow(towers.posY + 50 - (enemy1.posY + tailleEnemyY / 2), 2)) <= towers._range)
                    {
                        enemyList.Add(enemy1);
                    }
                }
                if (enemyList.Count != 0)
                {
                    int enemychosen = Random_helper.Random(0, enemyList.Count);
                    Enemy enemy = enemyList[enemychosen];
                    if (Math.Sqrt(Math.Pow(towers.posX + 50 - (enemy.posX + tailleEnemyX / 2), 2) + Math.Pow(towers.posY + 50 - (enemy.posY + tailleEnemyY / 2), 2)) <= towers._range)
                    {
                        enemy.hp -= towers._degat;
                        if (enemy.hp <= 0)
                        {
                            Gold += enemy.value;
                            totalPoints += enemy.value;
                            this.allEnemy.Remove(enemy);
                        }
                        towers.currentcooldown = towers.basecooldown;
                        towers.hasShot = true;
                        towers.posXEnemy = enemy.posX;
                        towers.posYEnemy = enemy.posY;
                    }
                }
                
            }
        }
        
    }
}
