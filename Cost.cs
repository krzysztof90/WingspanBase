using System.Collections.Generic;

namespace WingspanBase
{
    public class Cost
    {
        public Dictionary<FoodType, int> FoodCount { get; private set; }
        public bool FoodSlash { get; private set; }

        public Cost(Dictionary<FoodType, int> foodCount, bool foodSlash)
        {
            //TODO uzupełnianie pustych na 0
            FoodCount = foodCount;
            FoodSlash = foodSlash;
        }
    }
}
