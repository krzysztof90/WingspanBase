using System.Linq;
using WingspanBase.BirdProperties;

namespace WingspanBase
{
    public class Bird
    {
        public string Name { get; set; }
        public string ScientificName { get; set; }

        public int Wingspan { get; set; }
        public int Points { get; set; }
        public int EggCapacity { get; set; }
        public bool StarFoodChecked { get; set; }
        public bool AnatomistChecked { get; set; }
        public bool CartographerChecked { get; set; }
        public bool HistorianChecked { get; set; }
        public bool PhotographerChecked { get; set; }
        public bool BackyardBirderChecked { get; set; }
        public bool BirdBanderChecked { get; set; }
        public bool BirdCounterChecked { get; set; }
        public bool BirdFeederChecked { get; set; }
        public bool DietSpecialistChecked { get; set; }
        public bool EnclosureBuilderChecked { get; set; }
        public bool FalconerChecked { get; set; }
        public bool FisheryManagerChecked { get; set; }
        public bool FoodWebExpertChecked { get; set; }
        public bool ForesterChecked { get; set; }
        public bool LargeBirdSpecialistChecked { get; set; }
        public bool NestBoxBuilderChecked { get; set; }
        public bool OmnivoreExpertChecked { get; set; }
        public bool PasserineSpecialistChecked { get; set; }
        public bool PlatformBuilderChecked { get; set; }
        public bool PrairieManagerChecked { get; set; }
        public bool RodentologistChecked { get; set; }
        public bool ViticulturalistChecked { get; set; }
        public bool WetlandScientistChecked { get; set; }
        public bool WildlifeGardenerChecked { get; set; }
        public bool CaprimulgiformSpecialistChecked { get; set; }
        public bool SmallClutchSpecialistChecked { get; set; }
        public bool EndangeredSpeciesProtectorChecked { get; set; }

        public Expansion? ExpansionValue { get; set; }
        public HabitatsType HabitatsTypeValue { get; set; }
        public NestType NestTypeValue { get; set; }
        public Cost PlayCost { get; set; }
        public PowerType PowerType { get; set; }
        public BeakType BeakType { get; set; }
        public ActionIndicatorType ActionIndicatorType { get; set; }

        public bool Match(BirdPropertiesSet propertiesSet)
        {
            return propertiesSet.Properties.All(p => p.Match(this));
        }
    }
}
