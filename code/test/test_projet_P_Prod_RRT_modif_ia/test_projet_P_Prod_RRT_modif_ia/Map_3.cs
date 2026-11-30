using System.Collections.Generic;
using System.Drawing;
using test_projet_P_Prod_RRT_modif_ia.Properties;

namespace test_projet_P_Prod_RRT_modif_ia
{
    static internal class Map_3
    {
        static int Width = Resources.difficultée_3.Width;
        static int Height = Resources.difficultée_3.Height;
        static int StartPath = 300;
        static int MidPath = 300;
        static int EndPath = 600;
        static public int startGold = 500;

        static public List<Point> badPoints = new List<Point>() { new Point(100, 200), new Point(0, 0), new Point(100, 100), new Point(100, 0), new Point(0, 100), new Point(0, 400), new Point(100, 400), new Point(200, 400), new Point(300, 400), new Point(300, 300), new Point(300, 500), new Point(300, 200), new Point(300, 600), new Point(300, 700), new Point(300, 100), new Point(400, 100), };
        
        static List<int> Path1 = new List<int>() { StartPath, -300, 600, 300, MidPath, -200, 300, 100, 300, 100, EndPath };
        static List<int> Path2 = new List<int>() { StartPath, 300, 600, -300, MidPath, -200, 300, 100, 300, 100, EndPath };
        static List<int> Path3 = new List<int>() { StartPath, -300, 600, 300, MidPath, 300, 600, -300, EndPath };
        static List<int> Path4 = new List<int>() { StartPath, 300, 600, -300, MidPath, 300, 600, -300, EndPath };

        public static List<int> ChoosePath()
        {
            switch(Helper.Random_helper.Random(0,4))
            {
                case 0: return Path1;
                case 1: return Path2;
                case 2: return Path3;
                case 3: return Path4;
            }
            return new List<int>();
        }
    }
}
