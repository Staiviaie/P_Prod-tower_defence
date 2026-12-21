using System;

namespace test_projet_P_Prod_RRT_modif_ia.Helper
{
    internal static class RandomHelper
    {
        #region Private Fields
        private static Random _random = new Random();
        #endregion

        #region Public Methods
        public static int GetRandomNumber(int min, int max)
        {
            return _random.Next(min, max);
        }
        #endregion
    }
}