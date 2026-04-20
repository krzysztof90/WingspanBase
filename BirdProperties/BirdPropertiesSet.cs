using System.Collections.Generic;

namespace WingspanBase.BirdProperties
{
    public class BirdPropertiesSet
    {
        public List<BirdProperty> Properties { get; set; }

        public BirdPropertiesSet(List<BirdProperty> properties)
        {
            Properties = properties;
        }
    }
}
