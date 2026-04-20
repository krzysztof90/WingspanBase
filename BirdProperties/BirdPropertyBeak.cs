using System;

namespace WingspanBase.BirdProperties
{
    public class BirdPropertyBeak : BirdProperty
    {
        public BeakProperty Beak { get; set; }

        public BirdPropertyBeak(BeakProperty beakType)
        {
            Beak = beakType;
        }

        public override bool Match(Bird bird)
        {
            switch (Beak)
            {
                case BeakProperty.Left:
                    return bird.BeakType == BeakType.Left || bird.BeakType == BeakType.Both;
                case BeakProperty.Right:
                    return bird.BeakType == BeakType.Right || bird.BeakType == BeakType.Both;
                default: throw new ArgumentException();
            }
        }
    }
}
