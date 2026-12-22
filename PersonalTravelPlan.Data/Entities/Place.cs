namespace PersonalTravelPlan.Data.Entities {
    public class Place {
        public int Id {
            get;
            set;
        }

        public string Name {
            get;
            set;
        } = string.Empty;

        public int CountryId {
            get;
            set;
        }

        public Country Country {
            get;
            set;
        } = null!;

        public ICollection<JourneyPlace> JourneyPlaces {
            get;
        } = new List<JourneyPlace>();
    }
}