using System;
using System.Collections.Generic;
using test_projet_P_Prod_RRT_modif_ia.Helper;

namespace test_projet_P_Prod_RRT_modif_ia
{
    public class Enemy
    {
        #region Properties
        public int Hp { get; set; }
        public int Speed { get; set; }
        public int PosX { get; set; }
        public int PosY { get; set; }
        public int Type { get; private set; }
        public int Value { get; private set; }
        #endregion

        #region Private Fields
        private int _currentMovementIndex = 0;
        private bool _isMovingHorizontally = true;
        private List<int> _paths = new List<int>();
        #endregion

        #region Constructor
        public Enemy(int hp, int speed, int type, List<int> movements, int value)
        {
            Hp = hp;
            Speed = speed;
            Type = type;
            Value = value;

            foreach (int movement in movements)
            {
                _paths.Add(movement);
            }

            if (_paths.Count > 0)
            {
                _paths[0] += RandomHelper.GetRandomNumber(0, 60);
            }
        }
        #endregion

        #region Public Methods
        public void Move()
        {
            if (_paths[_currentMovementIndex] == 0)
            {
                _currentMovementIndex++;
                _isMovingHorizontally = !_isMovingHorizontally;
            }
            else if (_isMovingHorizontally)
            {
                if (_paths[_currentMovementIndex] >= 1)
                {
                    if (_paths[_currentMovementIndex] - Speed < 0)
                    {
                        PosX += _paths[_currentMovementIndex];
                        _paths[_currentMovementIndex] = 0;
                    }
                    else
                    {
                        PosX += Speed;
                        _paths[_currentMovementIndex] -= Speed;
                    }
                }
                else
                {
                    if (_paths[_currentMovementIndex] + Speed > 0)
                    {
                        PosX -= _paths[_currentMovementIndex];
                        _paths[_currentMovementIndex] = 0;
                    }
                    else
                    {
                        PosX -= Speed;
                        _paths[_currentMovementIndex] += Speed;
                    }
                }
            }
            else
            {
                if (_paths[_currentMovementIndex] >= 1)
                {
                    if (_paths[_currentMovementIndex] - Speed < 0)
                    {
                        PosY += _paths[_currentMovementIndex];
                        _paths[_currentMovementIndex] = 0;
                    }
                    else
                    {
                        PosY += Speed;
                        _paths[_currentMovementIndex] -= Speed;
                    }
                }
                else
                {
                    if (_paths[_currentMovementIndex] + Speed > 0)
                    {
                        PosY -= _paths[_currentMovementIndex];
                        _paths[_currentMovementIndex] = 0;
                    }
                    else
                    {
                        PosY -= Speed;
                        _paths[_currentMovementIndex] += Speed;
                    }
                }
            }
        }
        #endregion
    }
}