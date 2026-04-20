namespace WingspanBase.BirdProperties
{
    public class BirdPropertyFood : BirdProperty
    {
        public FoodType FoodType { get; set; }

        public BirdPropertyFood(FoodType foodType)
        {
            FoodType = foodType;
        }

        public override bool Match(Bird bird)
        {
            //TODO zależy czym zapłacone
            return bird.PlayCost.FoodCount[FoodType] != 0;
        }
    }
}
