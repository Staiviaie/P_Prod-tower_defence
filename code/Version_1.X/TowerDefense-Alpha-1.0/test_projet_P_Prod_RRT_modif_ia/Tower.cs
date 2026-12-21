using System;

namespace test_projet_P_Prod_RRT_modif_ia
{
    public class Tower
    {
        #region Properties
        public int Range { get; private set; }
        public int Damage { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int PosX { get; set; }
        public int PosY { get; set; }
        public int CurrentCooldown { get; set; }
        public int BaseCooldown { get; private set; }
        public int Type { get; private set; }
        public bool HasShot { get; set; } = false;
        public int TargetEnemyPosX { get; set; }
        public int TargetEnemyPosY { get; set; }
        public int AnimationTime { get; private set; }
        public int AnimationTimeLeft { get; set; }
        #endregion

        #region Constructor
        public Tower(int range, int damage, int cooldown, int width, int height, int type, int animationTime)
        {
            Range = range;
            Damage = damage;
            BaseCooldown = cooldown;
            CurrentCooldown = cooldown;
            Width = width;
            Height = height;
            Type = type;
            AnimationTime = animationTime;
            AnimationTimeLeft = animationTime;
        }
        #endregion
    }
}