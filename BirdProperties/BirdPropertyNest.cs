using System;

namespace WingspanBase.BirdProperties
{
    public class BirdPropertyNest : BirdProperty
    {
        public NestProperty Nest { get; set; }

        public BirdPropertyNest(NestProperty nest)
        {
            Nest = nest;
        }

        public override bool Match(Bird bird)
        {
            switch (Nest)
            {
                case NestProperty.Platform:
                    return bird.NestTypeValue == NestType.Platform || bird.NestTypeValue == NestType.Wild;
                case NestProperty.Bowl:
                    return bird.NestTypeValue == NestType.Bowl || bird.NestTypeValue == NestType.Wild;
                case NestProperty.Cavity:
                    return bird.NestTypeValue == NestType.Cavity || bird.NestTypeValue == NestType.Wild;
                case NestProperty.Ground:
                    return bird.NestTypeValue == NestType.Ground || bird.NestTypeValue == NestType.Wild;
                default: throw new ArgumentException();
            }
        }
    }
}