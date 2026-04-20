using System;

namespace WingspanBase.BirdProperties
{
    public class BirdPropertyHabitat : BirdProperty
    {
        public HabitatProperty Habitat { get; set; }

        public BirdPropertyHabitat(HabitatProperty habitat)
        {
            Habitat = habitat;
        }

        public override bool Match(Bird bird)
        {
            //TODO zależy gdzie zagrany
            switch (Habitat)
            {
                case HabitatProperty.Forest:
                    return bird.HabitatsTypeValue == HabitatsType.Forest || bird.HabitatsTypeValue == HabitatsType.ForestGrassland || bird.HabitatsTypeValue == HabitatsType.ForestWetland || bird.HabitatsTypeValue == HabitatsType.ForestGrasslandWetland;
                case HabitatProperty.Grassland:
                    return bird.HabitatsTypeValue == HabitatsType.Grassland || bird.HabitatsTypeValue == HabitatsType.ForestGrassland || bird.HabitatsTypeValue == HabitatsType.GrasslandWetland || bird.HabitatsTypeValue == HabitatsType.ForestGrasslandWetland;
                case HabitatProperty.Wetland:
                    return bird.HabitatsTypeValue == HabitatsType.Wetland || bird.HabitatsTypeValue == HabitatsType.ForestWetland || bird.HabitatsTypeValue == HabitatsType.GrasslandWetland || bird.HabitatsTypeValue == HabitatsType.ForestGrasslandWetland;
                default: throw new ArgumentException();
            }
        }
    }
}
