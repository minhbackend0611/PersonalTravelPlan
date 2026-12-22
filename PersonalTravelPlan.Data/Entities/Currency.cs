namespace PersonalTravelPlan.Data.Entities {
    public class Currency {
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

        public ICollection<Journey> Journeys {
            get;
        } = new List<Journey>();
    }
}