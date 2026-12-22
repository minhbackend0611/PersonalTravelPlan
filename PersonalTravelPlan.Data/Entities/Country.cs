namespace PersonalTravelPlan.Data.Entities {
    public class Country {
        public int Id {
            get;
            set;
        }

        public string Code {
            get;
            set;
        } = string.Empty;

        public string Name {
            get;
            set;
        } = string.Empty;

        public ICollection<Place> Places {
            get;
        } = new List<Place>();

        public ICollection<Journey> Journeys {
            get;
        } = new List<Journey>();
    }
}