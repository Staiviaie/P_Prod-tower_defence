using System.Collections.Generic;
using System.Drawing;
using test_projet_P_Prod_RRT_modif_ia.Helper;
using test_projet_P_Prod_RRT_modif_ia.Properties;

namespace test_projet_P_Prod_RRT_modif_ia
{
    internal static class Map3
    {
        #region Constants
        public const int START_GOLD = 500;
        private const int START_PATH = 300;
        private const int MID_PATH = 300;
        private const int END_PATH = 600;
        #endregion

        #region Fields & Collections
        private static int _width = Resources.difficultée_3.Width;
        private static int _height = Resources.difficultée_3.Height;

        public static readonly List<Point> InvalidPoints = new List<Point>()
        {
            // --- 1. LE CHEMIN ---
            //start
            new Point(0, 400),
            new Point(100, 400),
            new Point(200, 400),
            new Point(300, 400),

            //first path
            new Point(300, 500),
            new Point(300, 600),
            new Point(300, 700),

            //second path
            new Point(300, 300),
            new Point(300, 200),
            new Point(300, 100)
        };

        private static readonly List<int> _firstPaths = new List<int>() { START_PATH, -300, 600, 300, MID_PATH, -200, 300, 100, 300, 100, END_PATH };
        private static readonly List<int> _secondPaths = new List<int>() { START_PATH, 300, 600, -300, MID_PATH, -200, 300, 100, 300, 100, END_PATH };
        private static readonly List<int> _thirdPaths = new List<int>() { START_PATH, -300, 600, 300, MID_PATH, 300, 600, -300, END_PATH };
        private static readonly List<int> _fourthPaths = new List<int>() { START_PATH, 300, 600, -300, MID_PATH, 300, 600, -300, END_PATH };
        #endregion

        #region Public Methods
        public static List<int> ChoosePath()
        {
            switch (RandomHelper.GetRandomNumber(0, 4))
            {
                case 0:
                    return _firstPaths;
                case 1:
                    return _secondPaths;
                case 2:
                    return _thirdPaths;
                case 3:
                    return _fourthPaths;
                default:
                    return new List<int>();
            }
        }
        #endregion
    }
}