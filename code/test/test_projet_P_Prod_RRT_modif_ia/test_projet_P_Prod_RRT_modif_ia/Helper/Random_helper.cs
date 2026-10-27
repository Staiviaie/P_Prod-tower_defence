using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test_projet_P_Prod_RRT_modif_ia.Helper
{
    internal static  class Random_helper
    {
        public static int Random(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
    }
}
