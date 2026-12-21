using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using test_projet_P_Prod_RRT_modif_ia.Helper;
using test_projet_P_Prod_RRT_modif_ia.Properties;

namespace test_projet_P_Prod_RRT_modif_ia
{
    public partial class MapForm : Form
    {
        #region Constants
        private const int SCREEN_WIDTH = 1500;
        private const int SCREEN_HEIGHT = 800;
        private const int BUTTON_TOWER1_X = 300;
        private const int BUTTON_TOWER1_Y = 700;
        private const int TILE_WIDTH = 100;
        private const int TILE_HEIGHT = 100;
        private const int RESEARCH_PROB = 15;
        #endregion

        #region Private Fields - Game State & Map
        private bool _isPanning = false;
        private Point _mouseStartPosition;
        private int _mapOffsetX;
        private int _mapOffsetY;

        private bool _isOrderingTower = false;
        private bool _isShadowButtonEnabled = false;
        private bool _OptionMenuIsOpen = false;
        private bool _hasLost = false;
        private bool _hasWon = false;
        private bool _isTickWaiting = false;
        private bool _isMenuOpen = true;
        private bool _isWaveMessageVisible = false;
        private bool _upgradeMenuIsOpen = false;

        private int _currentLocationX;
        private int _currentLocationY;
        private int _shadowButtonLocationX;
        private int _shadowButtonLocationY;
        private int _executeTickCount;

        private int _mapWidth = Resources.difficultée_3.Width;
        private int _mapHeight = Resources.difficultée_3.Height;
        private int _enemyWidth = Resources.Enemy_3.Width;
        private int _enemyHeight = Resources.Enemy_3.Height;
        private Point _startPath = new Point(0, Resources.difficultée_3.Height / 2);
        #endregion

        #region Private Fields - Gameplay & Economy
        private int _remainingEnemiesType1 = 100;
        private int _remainingEnemiesType2 = 60;
        private int _remainingEnemiesType3 = 40;
        private int _spawnChances = 20;
        private int _selectedActionTag = 0;
        private int _livesLeft = 3;
        private int _totalPoints = 0;
        private int _enemyIndex = 0;
        private int _gold = Map3.START_GOLD;
        private int _researchPoints = 0;
        private int _towerPrice;
        private int _messageCounter;

        private double _cursorTileX;
        private double _cursorTileY;
        #endregion

        #region Private Fields - FPS & Performance
        private int _fps;
        private double _currentFps = 0;
        private int _frameCount = 0;
        private Stopwatch _stopwatch = new Stopwatch();
        private readonly Stopwatch _sw = Stopwatch.StartNew();
        private readonly Queue<long> _frameTimes = new Queue<long>();
        private List<DateTime> _frames = new List<DateTime>();
        #endregion

        #region Private Fields - UI Controls & Collections
        private Button _btnTower1 = new Button();
        private Button _btnTower2 = new Button();
        private Button _btnTower3 = new Button();
        private Button _btnTower4 = new Button();
        private Button _btnDestroy = new Button();
        private Button _btnOptions = new Button();
        private Button _btnQuit = new Button();
        private Button _btnExit = new Button();
        private Button _btnPlay = new Button();
        private Button _btnExitOptionMenu = new Button();
        private Button _btnUpgrades = new Button();

        private Button _btnUnlockTower3 = new Button();
        private Button _btnUnlockTower4 = new Button();

        private Dictionary<Control, Point> _moveButtons = new Dictionary<Control, Point>();


        private Timer _timeGameTick = new Timer();

        private List<Enemy> _enemies = new List<Enemy>();
        private List<Tower> _towers = new List<Tower>();
        private List<int> _endedEnemyIndices = new List<int>();
        private List<Button> _upgradesButtons = new List<Button>();

        private SolidBrush _whiteTransparentBrush = new SolidBrush(Color.FromArgb(128, 255, 255, 255));
        #endregion

        #region Constructor & Initialization
        public MapForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            _stopwatch.Start();
        }

        private void MapForm_Load(object sender, EventArgs e)
        {
            this.ClientSize = new Size(SCREEN_WIDTH, SCREEN_HEIGHT);

            // Timer pour les ticks
            _timeGameTick.Interval = 12; // ~60 FPS
            _timeGameTick.Tick += TimGameTick_Tick;
            _timeGameTick.Start();

            InitializeButtons();
        }

        private void InitializeButtons()
        {
            _btnTower1.Text = "Tour 1\n100 Gold";
            _btnTower1.Location = new Point(BUTTON_TOWER1_X, BUTTON_TOWER1_Y);
            _btnTower1.MouseDown += BtnTowerAction_MouseDown;
            _btnTower1.Tag = 1;
            _btnTower1.Height = 40;
            _btnTower1.Visible = false;
            this.Controls.Add(_btnTower1);

            _btnTower2.Text = "Tour 2\n300 Gold";
            _btnTower2.Location = new Point(BUTTON_TOWER1_X + 100, BUTTON_TOWER1_Y);
            _btnTower2.MouseDown += BtnTowerAction_MouseDown;
            _btnTower2.Tag = 2;
            _btnTower2.Height = 40;
            _btnTower2.Visible = false;
            this.Controls.Add(_btnTower2);

            _btnTower3.Text = "Tour 3\n200 Gold";
            _btnTower3.Location = new Point(BUTTON_TOWER1_X + 200, BUTTON_TOWER1_Y);
            _btnTower3.Visible = false;
            _btnTower3.Enabled = false;
            _btnTower3.Tag = 3;
            _btnTower3.Height = 40;
            _btnTower3.MouseDown += BtnTowerAction_MouseDown;
            this.Controls.Add(_btnTower3);

            _btnTower4.Text = "Tour 4\n700 Gold";
            _btnTower4.Location = new Point(BUTTON_TOWER1_X + 300, BUTTON_TOWER1_Y);
            _btnTower4.Visible = false;
            _btnTower4.Enabled = false;
            _btnTower4.Tag = 4;
            _btnTower4.Height = 40;
            _btnTower4.MouseDown += BtnTowerAction_MouseDown;
            this.Controls.Add(_btnTower4);

            _btnDestroy.Text = "Remove \nTower";
            _btnDestroy.Location = new Point(BUTTON_TOWER1_X - 100, BUTTON_TOWER1_Y);
            _btnDestroy.MouseDown += BtnTowerAction_MouseDown;
            _btnDestroy.Tag = 60;
            _btnDestroy.Height = 40;
            _btnDestroy.Visible = false;
            this.Controls.Add(_btnDestroy);

            _btnOptions.Text = "Options";
            _btnOptions.Location = new Point(SCREEN_WIDTH - 100, 50);
            _btnOptions.Height = 30;
            _btnOptions.MouseDown += Btnoptions_MouseDown;
            _btnOptions.Visible = false;
            this.Controls.Add(_btnOptions);

            _btnPlay.Text = "Jouer";
            _btnPlay.Location = new Point(SCREEN_WIDTH / 2 - 100, 300);
            _btnPlay.Height = 70;
            _btnPlay.Width = 200;
            _btnPlay.MouseDown += BtnPlay_MouseDown;
            this.Controls.Add(_btnPlay);

            _btnExit.Text = "Retours au menu";
            _btnExit.Location = new Point(SCREEN_WIDTH / 2 - 100, 300);
            _btnExit.Height = 70;
            _btnExit.Width = 200;
            _btnExit.MouseDown += BtnExit_MouseDown;
            _btnExit.Visible = false;
            this.Controls.Add(_btnExit);

            _btnExitOptionMenu.Text = "Reprendre";
            _btnExitOptionMenu.Location = new Point(SCREEN_WIDTH / 2 - 100, 400);
            _btnExitOptionMenu.Height = 70;
            _btnExitOptionMenu.Width = 200;
            _btnExitOptionMenu.MouseDown += BtnCloseOptions_MouseDown;
            _btnExitOptionMenu.Visible = false;
            this.Controls.Add(_btnExitOptionMenu);

            _btnQuit.Text = "Quitter le jeux";
            _btnQuit.Location = new Point(SCREEN_WIDTH / 2 - 100, 500);
            _btnQuit.Visible = true;
            _btnQuit.Height = 70;
            _btnQuit.Width = 200;
            _btnQuit.MouseDown += BtnQuit_MouseDown;
            this.Controls.Add(_btnQuit);

            _btnUpgrades.Text = "Ameliorations";
            _btnUpgrades.Location = new Point(SCREEN_WIDTH / 2 - 100, 400);
            _btnUpgrades.Visible = true;
            _btnUpgrades.Height = 70;
            _btnUpgrades.Width = 200;
            _btnUpgrades.MouseDown += BtnUpgrades_MouseDown;
            this.Controls.Add(_btnUpgrades);

            _btnUnlockTower3.Text = "Unlock Tower\nTier 3";
            _btnUnlockTower3.Location = new Point(100, 400);
            _btnUnlockTower3.Visible = false;
            _btnUnlockTower3.Height = 100;
            _btnUnlockTower3.Width = 100;
            _btnUnlockTower3.Tag = 40;
            _btnUnlockTower3.MouseDown += BtnUnlockTower3;
            this.Controls.Add(_btnUnlockTower3);

            _btnUnlockTower4.Text = "Unlock Tower\nTier 4";
            _btnUnlockTower4.Location = new Point(400, 300);
            _btnUnlockTower4.Visible = false;
            _btnUnlockTower4.Height = 100;
            _btnUnlockTower4.Width = 100;
            _btnUnlockTower4.Tag = 200;
            _btnUnlockTower4.MouseDown += BtnUnlockTower4;
            this.Controls.Add(_btnUnlockTower4);

            _moveButtons.Add(_btnPlay, _btnPlay.Location);
            _moveButtons.Add(_btnQuit, _btnQuit.Location);
            _moveButtons.Add(_btnUpgrades, _btnUpgrades.Location);
            _moveButtons.Add(_btnUnlockTower3, _btnUnlockTower3.Location);
            _moveButtons.Add(_btnUnlockTower4, _btnUnlockTower4.Location);

            _upgradesButtons.Add(_btnUnlockTower3);
            _upgradesButtons.Add(_btnUnlockTower4);
        }
        #endregion

        #region Game Loop
        private void TimGameTick_Tick(object sender, EventArgs e)
        {
            if (!_OptionMenuIsOpen && !_isMenuOpen)
            {
                if (_executeTickCount >= 5)
                {
                    UpdateEnemies();
                    UpdateTowers();
                    SpawnEnemies();
                    CheckWaveAndGameState();

                    _executeTickCount = 0;
                    _gold++;
                }
                _executeTickCount++;
            }

            if (_isMenuOpen)
            {
                UpdateMenu();
            }

            this.Invalidate();
        }

        private void UpdateMenu()
        {
            foreach (var item in _moveButtons)
            {
                Control bouton = item.Key;
                Point posInitiale = item.Value;
                Point nouvellePos = new Point(posInitiale.X + _mapOffsetX, posInitiale.Y + _mapOffsetY);

                // On ne modifie Location que si le bouton a vraiment bougé (évite les redessins inutiles)
                if (bouton.Location != nouvellePos)
                {
                    bouton.Location = nouvellePos;
                }
            }
        }

        private void UpdateEnemies()
        {
            _enemyIndex = 0;

            foreach (Enemy enemy in _enemies)
            {
                enemy.Move();
                if (enemy.PosX > _mapWidth)
                {
                    _livesLeft--;
                    _endedEnemyIndices.Add(_enemyIndex);
                }
                _enemyIndex++;
            }

            // Suppression en ordre inverse pour préserver les index
            for (int i = _endedEnemyIndices.Count - 1; i >= 0; i--)
            {
                _enemies.RemoveAt(_endedEnemyIndices[i]);
            }
            _endedEnemyIndices.Clear();
        }

        private void UpdateTowers()
        {
            foreach (Tower tower in _towers)
            {
                if (tower.CurrentCooldown <= 0)
                {
                    SelectTargetForTower(tower);
                }
                else
                {
                    tower.CurrentCooldown--;
                }
            }
        }

        private void SpawnEnemies()
        {
            switch (RandomHelper.GetRandomNumber(0, _spawnChances))
            {
                case 1:
                    if (_remainingEnemiesType1 != 0)
                    {
                        CreateEnemy(1);
                        _remainingEnemiesType1--;
                    }
                    break;
                case 2:
                    if (_remainingEnemiesType2 != 0)
                    {
                        CreateEnemy(2);
                        _remainingEnemiesType2--;
                    }
                    break;
                case 3:
                    if (_remainingEnemiesType3 != 0)
                    {
                        CreateEnemy(3);
                        _remainingEnemiesType3--;
                    }
                    break;
            }
        }

        private void CheckWaveAndGameState()
        {
            int totalRemainingEnemies = _remainingEnemiesType1 + _remainingEnemiesType2 + _remainingEnemiesType3;

            if (totalRemainingEnemies < 100 && totalRemainingEnemies >= 40)
            {
                _spawnChances = 4;
                if (!_isWaveMessageVisible)
                {
                    _isWaveMessageVisible = true;
                }
            }
            else if (totalRemainingEnemies < 40)
            {
                _spawnChances = 20;
            }

            if (totalRemainingEnemies <= 0 && _enemies.Count == 0)
            {
                if (!_hasWon)
                {
                    if (_isTickWaiting)
                    {
                        _hasWon = true;
                        _timeGameTick.Stop();
                        MessageBox.Show("Vous avez gagner !");
                    }
                    _isTickWaiting = true;
                }
            }

            if (_livesLeft <= 0)
            {
                if (!_hasLost)
                {
                    if (_isTickWaiting)
                    {
                        _hasLost = true;
                        _timeGameTick.Stop();
                        MessageBox.Show("Vous avez perdu");
                    }
                    _isTickWaiting = true;
                }
            }
        }
        #endregion

        #region Mouse & Input Events
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Right)
            {
                _isPanning = true;
                _isOrderingTower = false;
                _isShadowButtonEnabled = false;
                _mouseStartPosition = e.Location;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_isPanning)
            {
                int deltaX = e.X - _mouseStartPosition.X;
                int deltaY = e.Y - _mouseStartPosition.Y;

                _mapOffsetX += deltaX;
                _mapOffsetY += deltaY;

                _mouseStartPosition = e.Location;

                if (_isMenuOpen)
                {
                    if (_mapOffsetX < -220) _mapOffsetX = -220;
                    else if (_mapOffsetX > 200) _mapOffsetX = 200;

                    if (_mapOffsetY < -400) _mapOffsetY = -400;
                    else if (_mapOffsetY > 200) _mapOffsetY = 200;
                }
            }

            if (_isOrderingTower)
            {
                _isShadowButtonEnabled = true;
                Point clientCursorPosition = this.PointToClient(Cursor.Position);
                _cursorTileX = (clientCursorPosition.X - (_mapOffsetX % TILE_WIDTH)) / TILE_WIDTH;
                _cursorTileY = (clientCursorPosition.Y - (_mapOffsetY % TILE_HEIGHT)) / TILE_HEIGHT;
                _shadowButtonLocationX = Convert.ToInt32(Math.Floor(_cursorTileX)) * TILE_WIDTH + (_mapOffsetX % TILE_WIDTH);
                _shadowButtonLocationY = Convert.ToInt32(Math.Floor(_cursorTileY)) * TILE_HEIGHT + (_mapOffsetY % TILE_HEIGHT);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && _isOrderingTower)
            {
                HandleTowerPlacement();
                _isShadowButtonEnabled = false;
                _isOrderingTower = false;
            }

            if (e.Button == MouseButtons.Right && _isPanning)
            {
                _isPanning = false;
            }
        }

        private void HandleTowerPlacement()
        {
            int targetMapX = _shadowButtonLocationX - _mapOffsetX;
            int targetMapY = _shadowButtonLocationY - _mapOffsetY;
            bool isOnInvalidPoint = false;

            foreach (Point point in Map3.InvalidPoints)
            {
                if (point.X == targetMapX && point.Y == targetMapY)
                {
                    isOnInvalidPoint = true;
                    break;
                }
            }

            if (_shadowButtonLocationX < _mapOffsetX || _shadowButtonLocationY < _mapOffsetY ||
                _shadowButtonLocationX > _mapOffsetX + _mapWidth - 1 || _shadowButtonLocationY > _mapOffsetY + _mapHeight - 1 ||
                isOnInvalidPoint)
            {
                MessageBox.Show("Position invalide");
                return;
            }

            bool isPositionOccupied = false;
            foreach (Tower tower in _towers)
            {
                if (tower.PosX == targetMapX && tower.PosY == targetMapY)
                {
                    isPositionOccupied = true;
                    break;
                }
            }

            if (!isPositionOccupied)
            {
                switch (_selectedActionTag)
                {
                    case 1:
                        if (_gold >= _towerPrice)
                        {
                            Tower firstTower = new Tower(250, 1, 20, TILE_WIDTH, TILE_HEIGHT, _selectedActionTag, 5);
                            firstTower.PosX = targetMapX;
                            firstTower.PosY = targetMapY;
                            _towers.Add(firstTower);
                            _gold -= _towerPrice;
                            _towerPrice = 0;
                        }
                        else
                        {
                            MessageBox.Show("Pas asser de 'Gold'");
                        }
                        break;

                    case 2:
                        if (_gold >= _towerPrice)
                        {
                            Tower secondTower = new Tower(550, 5, 30, TILE_WIDTH, TILE_HEIGHT, _selectedActionTag, 30);
                            secondTower.PosX = targetMapX;
                            secondTower.PosY = targetMapY;
                            _towers.Add(secondTower);
                            _gold -= _towerPrice;
                            _towerPrice = 0;
                        }
                        else
                        {
                            MessageBox.Show("Pas asser de 'Gold'");
                        }
                        break;

                    case 3:
                        if (_gold >= _towerPrice)
                        {
                            Tower thirdTower = new Tower(150, 2, 12, TILE_WIDTH, TILE_HEIGHT, _selectedActionTag, 5);
                            thirdTower.PosX = targetMapX;
                            thirdTower.PosY = targetMapY;
                            _towers.Add(thirdTower);
                            _gold -= _towerPrice;
                            _towerPrice = 0;
                        }
                        else
                        {
                            MessageBox.Show("Pas asser de 'Gold'");
                        }
                        break;

                    case 4:
                        if (_gold >= _towerPrice)
                        {
                            Tower fourthTower = new Tower(650, 5, 20, TILE_WIDTH, TILE_HEIGHT, _selectedActionTag, 40);
                            fourthTower.PosX = targetMapX;
                            fourthTower.PosY = targetMapY;
                            _towers.Add(fourthTower);
                            _gold -= _towerPrice;
                            _towerPrice = 0;
                        }
                        else
                        {
                            MessageBox.Show("Pas asser de 'Gold'");
                        }
                        break;
                }
            }
            else if (_selectedActionTag == 60)
            {
                foreach (Tower tower in _towers)
                {
                    if (targetMapX == tower.PosX && targetMapY == tower.PosY)
                    {
                        switch (tower.Type)
                        {
                            case 1:
                                _gold += 50;
                                break;
                            case 2:
                                _gold += 150;
                                break;
                            case 3:
                                _gold += 100;
                                break;
                            case 4:
                                _gold += 350;
                                break;
                        }
                        _towers.Remove(tower);
                        break;
                    }
                }
            }
        }
        #endregion

        #region Rendering
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;

            if (_isMenuOpen)
            {
                RenderMenu(graphics);
            }
            else
            {
                RenderGame(graphics);
            }
        }

        private void RenderMenu(Graphics graphics)
        {
            graphics.DrawImage(Resources.difficultée_1, _mapOffsetX, _mapOffsetY);

            if(_upgradeMenuIsOpen)
            {
                using (Font upgradesFont = new Font("Arial", 24f, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    graphics.DrawString($"Research Points : {_researchPoints}", upgradesFont, Brushes.Black, new Point(100, 100));
                }
            }
        }

        private void RenderGame(Graphics graphics)
        {
            UpdateFpsCounters(out string fpsText, out int realTimeFps);

            // 1. Dessiner le fond
            _currentLocationX = _mapOffsetX;
            _currentLocationY = _mapOffsetY;

            graphics.DrawImage(Resources.difficultée_3, _currentLocationX, _currentLocationY);
            graphics.DrawImage(Resources.chateau, _mapOffsetX + _mapWidth, _mapOffsetY + 380);

            if (_isWaveMessageVisible)
            {
                if (_messageCounter < 120)
                {
                    _messageCounter++;
                    using (Font waveFont = new Font("Arial", 72f, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        graphics.DrawString("Incoming wave !!", waveFont, Brushes.Red, new Point(SCREEN_WIDTH / 2 - 400, SCREEN_HEIGHT / 2 - 100));
                    }
                }
                else
                {
                    _isWaveMessageVisible = false;
                }
            }

            if (_isShadowButtonEnabled)
            {
                graphics.FillRectangle(_whiteTransparentBrush, _shadowButtonLocationX, _shadowButtonLocationY, TILE_WIDTH, TILE_HEIGHT);
            }

            // 2. Dessiner les tours
            RenderTowers(graphics);

            // 3. Dessiner les ennemis
            RenderEnemies(graphics);

            // 4. Dessiner l'interface texte (HUD)
            using (Font infoFont = new Font("Arial", 24f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                graphics.DrawString($"Lifes : {_livesLeft} \tPoints : {_totalPoints} \tGold : {_gold} \tResearch Points : {_researchPoints} \t{fpsText}\tFPS AI 2: {realTimeFps} \tMy FPS : {_fps}", infoFont, Brushes.Black, new Point(0, 0));
            }
        }

        private void UpdateFpsCounters(out string fpsText, out int realTimeFps)
        {
            DateTime currentDateTime = DateTime.Now;
            _frames.Add(currentDateTime);
            _fps = 0;

            for (int i = 0; i < _frames.Count; i++)
            {
                if (currentDateTime.Second - _frames[i].Second == 0)
                {
                    _fps++;
                }
                else if (currentDateTime.Second - _frames[i].Second == 1 || currentDateTime.Second - _frames[i].Second == -59)
                {
                    if (currentDateTime.Millisecond + _frames[i].Millisecond > 1000)
                    {
                        _frames.Remove(_frames[i]);
                    }
                    else
                    {
                        _fps++;
                    }
                }
                else
                {
                    _frames.Remove(_frames[i]);
                }
            }

            _frameCount++;
            if (_stopwatch.ElapsedMilliseconds >= 1000)
            {
                _currentFps = _frameCount * 1000.0 / _stopwatch.ElapsedMilliseconds;
                _frameCount = 0;
                _stopwatch.Restart();
            }

            fpsText = $"FPS AI 1: {_currentFps:F1}";

            long now = _sw.ElapsedMilliseconds;
            _frameTimes.Enqueue(now);

            while (_frameTimes.Count > 0 && (now - _frameTimes.Peek()) > 1000)
            {
                _frameTimes.Dequeue();
            }

            realTimeFps = _frameTimes.Count;
        }

        private void RenderTowers(Graphics graphics)
        {
            foreach (Tower tower in _towers)
            {
                switch (tower.Type)
                {
                    case 1:
                        graphics.DrawImage(Resources.Tower_1, tower.PosX + _mapOffsetX, tower.PosY + _mapOffsetY, tower.Width, tower.Height);
                        break;
                    case 2:
                        graphics.DrawImage(Resources.Tower_2, tower.PosX + _mapOffsetX, tower.PosY + _mapOffsetY, tower.Width, tower.Height);
                        break;
                    case 3:
                        graphics.DrawImage(Resources.Tower_3, tower.PosX + _mapOffsetX, tower.PosY + _mapOffsetY, tower.Width, tower.Height);
                        break;
                    case 4:
                        graphics.DrawImage(Resources.Tower_4, tower.PosX + _mapOffsetX, tower.PosY + _mapOffsetY, tower.Width, tower.Height);
                        break;
                }

                if (tower.HasShot)
                {
                    int shotStartX = tower.PosX + _mapOffsetX + tower.Width / 2;
                    int shotStartY = tower.PosY + _mapOffsetY + tower.Height / 2;

                    if (tower.AnimationTimeLeft > 0)
                    {
                        int targetX = tower.TargetEnemyPosX + _mapOffsetX + _enemyWidth / 2;
                        int targetY = tower.TargetEnemyPosY + _mapOffsetY + _enemyHeight / 2;

                        switch (tower.Type)
                        {
                            case 1:
                                using (Pen redPen = new Pen(Brushes.Red, 2))
                                {
                                    graphics.DrawLine(redPen, shotStartX, shotStartY, targetX, targetY);
                                }
                                break;
                            case 2:
                                using (Pen greenPen = new Pen(Brushes.Green, 3))
                                {
                                    graphics.DrawLine(greenPen, shotStartX, shotStartY, targetX, targetY);
                                }
                                break;
                            case 3:
                                using (Pen yellowPen = new Pen(Brushes.Yellow, 2))
                                {
                                    graphics.DrawLine(yellowPen, shotStartX, shotStartY, targetX, targetY);
                                }
                                break;
                            case 4:
                                using(Pen powerPen = new Pen(Brushes.SteelBlue, 4))
                                {
                                    graphics.DrawLine(powerPen, shotStartX, shotStartY, targetX, targetY);
                                }
                                break;
                        }

                        tower.AnimationTimeLeft--;
                    }
                    else
                    {
                        tower.AnimationTimeLeft = tower.AnimationTime;
                        tower.TargetEnemyPosY = 0;
                        tower.TargetEnemyPosX = 0;
                        tower.HasShot = false;
                    }
                }

                using (Font cooldownFont = new Font("Arial", 12f, FontStyle.Regular, GraphicsUnit.Pixel))
                {
                    graphics.DrawString($"{tower.CurrentCooldown}", cooldownFont, Brushes.Black, new Point(tower.PosX + _mapOffsetX, tower.PosY + _mapOffsetY));
                }
            }
        }

        private void RenderEnemies(Graphics graphics)
        {
            foreach (Enemy enemy in _enemies)
            {
                switch (enemy.Type)
                {
                    case 1:
                        graphics.DrawImage(Resources.Enemy_1, enemy.PosX + _mapOffsetX, enemy.PosY + _mapOffsetY);
                        break;
                    case 2:
                        graphics.DrawImage(Resources.Enemy_2, enemy.PosX + _mapOffsetX, enemy.PosY + _mapOffsetY);
                        break;
                    case 3:
                        graphics.DrawImage(Resources.Enemy_3, enemy.PosX + _mapOffsetX, enemy.PosY + _mapOffsetY);
                        break;
                }
            }
        }
        #endregion

        #region Button Events
        private void BtnTowerAction_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isOrderingTower = true;
                Button clickedButton = (Button)sender;

                switch (clickedButton.Tag)
                {
                    case 1:
                        _selectedActionTag = 1;
                        _towerPrice = 100;
                        break;
                    case 2:
                        _selectedActionTag = 2;
                        _towerPrice = 300;
                        break;
                    case 3:
                        _selectedActionTag = 3;
                        _towerPrice = 200;
                        break;
                    case 4:
                        _selectedActionTag = 4;
                        _towerPrice = 700;
                        break;
                    case 60:
                        _selectedActionTag = 60;
                        break;
                }

                clickedButton.Capture = false;
                Point clientCursorPosition = this.PointToClient(Cursor.Position);

                _shadowButtonLocationX = clientCursorPosition.X - (TILE_WIDTH / 2);
                _shadowButtonLocationY = clientCursorPosition.Y - (TILE_HEIGHT / 2);
            }
        }

        private void Btnoptions_MouseDown(object sender, MouseEventArgs e)
        {
            _OptionMenuIsOpen = !_OptionMenuIsOpen;
            _btnExit.Visible = true;
            _btnExitOptionMenu.Visible = true;
            _btnTower1.Enabled = false;
            _btnTower2.Enabled = false;
            _btnTower3.Enabled = false;
            _btnTower4.Enabled = false;
            _btnDestroy.Enabled = false;
            _btnOptions.Enabled = false;
            _btnUnlockTower3.Enabled = false;
            _btnUnlockTower4.Enabled = false;
        }

        private void BtnCloseOptions_MouseDown(object sender, MouseEventArgs e)
        {
            _OptionMenuIsOpen = !_OptionMenuIsOpen;
            _btnExit.Visible = false;
            _btnExitOptionMenu.Visible = false;
            _btnTower1.Enabled = true;
            _btnTower2.Enabled = true;
            _btnTower3.Enabled = true;
            _btnTower4.Enabled = true;
            _btnDestroy.Enabled = true;
            _btnOptions.Enabled = true;

            foreach (Button button in _upgradesButtons)
            {
                switch (button.Tag)
                {
                    case 1:
                        button.Enabled = false; break;
                    default:
                        button.Enabled = true; break;
                }
            }
        }

        private void BtnExit_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_upgradeMenuIsOpen)
            {
                _mapOffsetX = 0;
                _mapOffsetY = 0;
            }

            _isMenuOpen = true;
            _OptionMenuIsOpen = false;
            _hasLost = false;
            _hasWon = false;
            _isWaveMessageVisible = false;
            _isPanning = false;
            _isOrderingTower = false;
            _isShadowButtonEnabled = false;
            _upgradeMenuIsOpen = false;

            _livesLeft = 3;
            _totalPoints = 0;
            _gold = Map3.START_GOLD;
            _remainingEnemiesType1 = 100;
            _remainingEnemiesType2 = 60;
            _remainingEnemiesType3 = 40;
            _spawnChances = 20;
            _executeTickCount = 0;
            _messageCounter = 0;
            _selectedActionTag = 0;
            _towerPrice = 0;

            _enemies.Clear();
            _towers.Clear();
            _endedEnemyIndices.Clear();

            _btnPlay.Visible = true;
            _btnExit.Visible = false;
            _btnExitOptionMenu.Visible = false;
            _btnQuit.Visible = true;
            _btnUpgrades.Visible = true;
            _btnUnlockTower3.Visible = false;
            _btnUnlockTower4.Visible = false;

            _btnTower1.Visible = false;
            _btnTower1.Enabled = true;

            _btnTower2.Visible = false;
            _btnTower2.Enabled = true;

            _btnTower3.Visible = false;
            _btnTower3.Enabled = true;

            _btnTower4.Visible = false;
            _btnTower4.Enabled = true;

            _btnDestroy.Visible = false;
            _btnDestroy.Enabled = true;

            _btnOptions.Visible = false;
            _btnOptions.Enabled = true;

            if (!_timeGameTick.Enabled)
            {
                _timeGameTick.Start();
            }

            this.Invalidate();
        }

        private void BtnQuit_MouseDown(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnPlay_MouseDown(object sender, MouseEventArgs e)
        {
            _isMenuOpen = !_isMenuOpen;
            _btnDestroy.Visible = true;
            _btnTower1.Visible = true;
            _btnTower2.Visible = true;
            _btnOptions.Visible = true;
            _btnPlay.Visible = false;
            _btnQuit.Visible = false;
            _btnUpgrades.Visible = false;
            _mapOffsetX = 0;
            _mapOffsetY = 0;

            switch(_btnUnlockTower3.Tag)
            {
                case 1:
                    _btnTower3.Visible = true; break;
            }
            switch (_btnUnlockTower4.Tag)
            {
                case 1:
                    _btnTower4.Visible = true; break;
            }
        }

        private void BtnUpgrades_MouseDown(object sender, MouseEventArgs e)
        {
            _btnPlay.Visible = false;
            _btnQuit.Visible = false;
            _btnUpgrades.Visible = false;
            _btnUnlockTower3.Visible = true;
            _btnUnlockTower4.Visible = true;
            _btnOptions.Visible = true;
            _upgradeMenuIsOpen = true;
            
            foreach(Button button in _upgradesButtons)
            {
                switch (button.Tag)
                {
                    case 1:
                        button.Enabled = false; break;
                    default:
                        button.Enabled = true; break;
                }
            }
        }

        private void BtnUnlockTower3(object sender, MouseEventArgs e)
        {
            if (Convert.ToInt32(_btnUnlockTower3.Tag) <= _researchPoints)
            {
                _btnUnlockTower3.Enabled = false;
                _researchPoints -= Convert.ToInt32(_btnUnlockTower3.Tag);
                _btnUnlockTower3.Tag = 1;
            }
            else MessageBox.Show("pas assez de points de recherche");
        }

        private void BtnUnlockTower4(object sender, MouseEventArgs e)
        {
            if (Convert.ToInt32(_btnUnlockTower4.Tag) <= _researchPoints)
            {
                _btnUnlockTower4.Enabled = false;
                _researchPoints -= Convert.ToInt32(_btnUnlockTower4.Tag);
                _btnUnlockTower4.Tag = 1;
            }
           else MessageBox.Show("pas assez de points de recherche");
        }
        #endregion

        #region Helper Methods
        private void CreateEnemy(int type)
        {
            int hp = 0;
            int speed = 0;
            int value = 0;

            switch (type)
            {
                case 1:
                    hp = 5;
                    speed = 2;
                    value = 1;
                    break;
                case 2:
                    hp = 3;
                    speed = 3;
                    value = 2;
                    break;
                case 3:
                    hp = 20;
                    speed = 1;
                    value = 5;
                    break;
            }

            Enemy enemy = new Enemy(hp, speed, type, Map3.ChoosePath(), value);
            enemy.PosX = _startPath.X;
            enemy.PosY = _startPath.Y - RandomHelper.GetRandomNumber(10, 70);
            _enemies.Add(enemy);
        }

        private void SelectTargetForTower(Tower tower)
        {
            if (_enemies.Count != 0)
            {
                List<Enemy> enemiesInRange = new List<Enemy>();

                foreach (Enemy currentEnemy in _enemies)
                {
                    double distance = Math.Sqrt(Math.Pow(tower.PosX + 50 - (currentEnemy.PosX + _enemyWidth / 2), 2) +
                                                Math.Pow(tower.PosY + 50 - (currentEnemy.PosY + _enemyHeight / 2), 2));
                    if (distance <= tower.Range)
                    {
                        enemiesInRange.Add(currentEnemy);
                    }
                }

                if (enemiesInRange.Count != 0)
                {
                    int chosenIndex = RandomHelper.GetRandomNumber(0, enemiesInRange.Count);
                    Enemy targetEnemy = enemiesInRange[chosenIndex];

                    double targetDistance = Math.Sqrt(Math.Pow(tower.PosX + 50 - (targetEnemy.PosX + _enemyWidth / 2), 2) +
                                                      Math.Pow(tower.PosY + 50 - (targetEnemy.PosY + _enemyHeight / 2), 2));
                    if (targetDistance <= tower.Range)
                    {
                        targetEnemy.Hp -= tower.Damage;
                        if (targetEnemy.Hp <= 0)
                        {
                            _gold += targetEnemy.Value;
                            _totalPoints += targetEnemy.Value;
                            _enemies.Remove(targetEnemy);
                            switch(RandomHelper.GetRandomNumber(0, RESEARCH_PROB))
                            {
                                case 0:
                                    _researchPoints++;
                                    break;
                            }
                        }

                        tower.CurrentCooldown = tower.BaseCooldown;
                        tower.HasShot = true;
                        tower.TargetEnemyPosX = targetEnemy.PosX;
                        tower.TargetEnemyPosY = targetEnemy.PosY;
                    }
                }
            }
        }
        #endregion
    }
}