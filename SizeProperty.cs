namespace WingspanBase
{
    public class SizeProperty
    {
        public SizeComparer SizeComparer { get; set; }
        public int Value { get; set; }

        public SizeProperty(SizeComparer sizeComparer, int value)
        {
            SizeComparer = sizeComparer;
            Value = value;
        }
    }
}
