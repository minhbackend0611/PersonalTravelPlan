namespace PersonalTravelPlan.Business.DTOs {
    public sealed class JourneyDetailsDto {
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

        public string Status {
            get;
            set;
        } = string.Empty;

        public IReadOnlyList<int> PlaceIds {
            get;
            set;
        } = Array.Empty<int>();

        public byte[] Version {
            get;
            set;
        } = Array.Empty<byte>();
    }
}
