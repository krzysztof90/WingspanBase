using System;

namespace WingspanBase.BirdProperties
{
    public class BirdPropertySize : BirdProperty
    {
        public SizeProperty SizeType { get; set; }

        public BirdPropertySize(SizeProperty sizeType)
        {
            SizeType = sizeType;
        }

        public override bool Match(Bird bird)
        {
            switch (SizeType.SizeComparer)
            {
                case SizeComparer.Less:
                    return bird.Wingspan < SizeType.Value;
                case SizeComparer.LessEqual:
                    return bird.Wingspan <= SizeType.Value;
                case SizeComparer.More:
                    return bird.Wingspan > SizeType.Value;
                case SizeComparer.MoreEqual:
                    return bird.Wingspan >= SizeType.Value;
                default: throw new ArgumentException();
            }
        }
    }
}
