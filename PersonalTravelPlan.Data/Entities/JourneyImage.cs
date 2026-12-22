namespace PersonalTravelPlan.Data.Entities {
    public class JourneyImage {
        public int Id {
            get;
            set;
        }

        public int JourneyId {
            get;
            set;
        }

        public string StorageKey {
            get;
            set;
        } = string.Empty;

        public string OriginalFileName {
            get;
            set;
        } = string.Empty;

        public string ContentType {
            get;
            set;
        } = string.Empty;

        public long FileSize {
            get;
            set;
        }

        public int DisplayOrder {
            get;
            set;
        }

        public DateTime CreatedAtUtc {
            get;
            set;
        }

        public Journey Journey {
            get;
            set;
        } = null!;
    }
}