namespace PersonalTravelPlan.Data.Entities {
    public class JourneyPlace {
        public int JourneyId {
            get;
            set;
        }

        public int PlaceId {
            get;
            set;
        }

        public Journey Journey {
            get;
            set;
        } = null!;

        public Place Place {
            get;
            set;
        } = null!;
    }
}