using System.Collections.Generic;
using WingspanBase.BirdProperties;

namespace WingspanBase
{
    public class GameConstants
    {
        //TODO AllBirds, AllBonusCards

        public static List<HabitatProperty> Habitats = new List<HabitatProperty>()
        {
            HabitatProperty.Forest, HabitatProperty.Grassland, HabitatProperty.Wetland
        };

        public static List<GoalNumber> GoalsOrder = new List<GoalNumber>()
        {
            GoalNumber.Goal1, GoalNumber.Goal2, GoalNumber.Goal3, GoalNumber.Goal4
        };

        public static Dictionary<GoalNumber, List<int>> GoalScoringTableGreen = new Dictionary<GoalNumber, List<int>>()
        {
            [GoalNumber.Goal1] = new List<int>() { 4, 1, 0, 0 },
            [GoalNumber.Goal2] = new List<int>() { 5, 2, 1, 0 },
            [GoalNumber.Goal3] = new List<int>() { 6, 3, 2, 0 },
            [GoalNumber.Goal4] = new List<int>() { 7, 4, 3, 0 }
        };

        public static Dictionary<GoalNumber, List<int>> GoalScoringTableGreenFlockingMode = new Dictionary<GoalNumber, List<int>>()
        {
            [GoalNumber.Goal1] = new List<int>() { 5, 2, 1, 0, 0, 0 },
            [GoalNumber.Goal2] = new List<int>() { 6, 3, 2, 1, 0, 0 },
            [GoalNumber.Goal3] = new List<int>() { 7, 4, 3, 2, 1, 0 },
            [GoalNumber.Goal4] = new List<int>() { 8, 5, 4, 3, 2, 0 }
        };

        public static Dictionary<GoalNumber, List<int>> GoalScoringTableBlue = new Dictionary<GoalNumber, List<int>>()
        {
            [GoalNumber.Goal1] = new List<int>() { 5, 4, 3, 2, 1, 0 },
            [GoalNumber.Goal2] = new List<int>() { 5, 4, 3, 2, 1, 0 },
            [GoalNumber.Goal3] = new List<int>() { 5, 4, 3, 2, 1, 0 },
            [GoalNumber.Goal4] = new List<int>() { 5, 4, 3, 2, 1, 0 }
        };

        public static Dictionary<GoalNumber, List<int>> GoalScoringTableAsian = new Dictionary<GoalNumber, List<int>>()
        {
            [GoalNumber.Goal1] = new List<int>() { 2, 0 },
            [GoalNumber.Goal2] = new List<int>() { 3, 0 },
            [GoalNumber.Goal3] = new List<int>() { 4, 0 },
            [GoalNumber.Goal4] = new List<int>() { 5, 0 }
        };

        public static int GoalBoardSpacesGreen = 4;
        public static int GoalBoardSpacesGreenFlockingMode = 6;
        public static int GoalBoardSpacesBlue = 6;
        public static int GoalBoardSpacesAsian = 2;

        public static List<int> NectarScoringTable = new List<int>() { 5, 2 };

        public static Dictionary<(int, int), (BirdPropertiesSet properties, bool bonus)> DuelBoard = new Dictionary<(int, int), (BirdPropertiesSet, bool)>()
        {
            [(1, 1)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyNest(NestProperty.Bowl) }), false),
            [(1, 2)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyNest(NestProperty.Cavity) }), true),
            [(1, 3)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertySize(new SizeProperty(SizeComparer.Less, 50)) }), false),
            [(1, 4)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyFood(FoodType.Seed) }), false),
            [(1, 5)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyNest(NestProperty.Platform) }), false),
            [(1, 6)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyNest(NestProperty.Bowl) }), false),
            [(2, 1)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyFood(FoodType.Fruit) }), false),
            [(2, 2)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyFood(FoodType.Invertebrate) }), true),
            [(2, 3)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyNest(NestProperty.Platform) }), false),
            [(2, 4)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyFood(FoodType.Invertebrate) }), false),
            [(2, 5)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyBeak(BeakProperty.Left) }), true),
            [(2, 6)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyNest(NestProperty.Cavity) }), false),
            [(3, 1)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Forest), new BirdPropertyFood(FoodType.Rodent) }), false),
            [(3, 2)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyNest(NestProperty.Platform) }), true),
            [(3, 3)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyNest(NestProperty.Ground) }), false),
            [(3, 4)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyFood(FoodType.Fish) }), true),
            [(3, 5)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyBeak(BeakProperty.Left) }), false),
            [(3, 6)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyFood(FoodType.Invertebrate) }), false),
            [(4, 1)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyFood(FoodType.Seed) }), false),
            [(4, 2)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyFood(FoodType.Fish) }), false),
            [(4, 3)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyFood(FoodType.Invertebrate) }), false),
            [(4, 4)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyFood(FoodType.Invertebrate) }), false),
            [(4, 5)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyFood(FoodType.Seed) }), true),
            [(4, 6)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyNest(NestProperty.Cavity) }), false),
            [(5, 1)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyNest(NestProperty.Ground) }), false),
            [(5, 2)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyNest(NestProperty.Cavity) }), false),
            [(5, 3)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertySize(new SizeProperty(SizeComparer.MoreEqual, 50)) }), false),
            [(5, 4)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyFood(FoodType.Seed) }), false),
            [(5, 5)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertySize(new SizeProperty(SizeComparer.Less, 50)) }), true),
            [(5, 6)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyFood(FoodType.Rodent) }), false),
            [(6, 1)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Wetland), new BirdPropertyBeak(BeakProperty.Right) }), true),
            [(6, 2)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertySize(new SizeProperty(SizeComparer.MoreEqual, 50)) }), false),
            [(6, 3)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyNest(NestProperty.Ground) }), true),
            [(6, 4)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyBeak(BeakProperty.Right) }), false),
            [(6, 5)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyNest(NestProperty.Bowl) }), false),
            [(6, 6)] = (new BirdPropertiesSet(new List<BirdProperty>() { new BirdPropertyHabitat(HabitatProperty.Grassland), new BirdPropertyFood(FoodType.Fruit) }), false),
        };
    }
}
