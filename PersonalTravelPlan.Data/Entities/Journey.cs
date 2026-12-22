using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Data.Entities {
    public class Journey {
        public int Id {
            get;
            set;
        }

        public string Name {
            get;
            set;
        } = string.Empty;

        public string Description {
            get;
            set;
        } = string.Empty;

        public int CountryId {
            get;
            set;
        }

        public DateOnly StartDate {
            get;
            set;
        }

        public DateOnly? EndDate {
            get;
            set;
        }

        public int? CurrencyId {
            get;
            set;
        }

        public decimal? Amount {
            get;
            set;
        }

        public int? DurationDays {
            get;
            set;
        }

        public int? DurationNights {
            get;
            set;
        }

        public JourneyStatus Status {
            get;
            set;
        } = JourneyStatus.Planning;

        public DateTime CreatedAtUtc {
            get;
            set;
        }

        public DateTime? UpdatedAtUtc {
            get;
            set;
        }

        public byte[] RowVersion {
            get;
            set;
        } = Array.Empty<byte>();

        public Country Country {
            get;
            set;
        } = null!;

        public Currency? Currency {
            get;
            set;
        }

        public ICollection<JourneyPlace> JourneyPlaces {
            get;
        } = new List<JourneyPlace>();

        public ICollection<JourneyImage> Images {
            get;
        } = new List<JourneyImage>();
    }
}