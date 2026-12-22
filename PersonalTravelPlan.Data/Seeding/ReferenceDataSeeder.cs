using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Data.Seeding {
    public static class ReferenceDataSeeder {
        private const int VIETNAM_ID = 1;
        private const int UNITED_STATES_ID = 2;
        private const int FRANCE_ID = 3;

        public static void Apply(ModelBuilder modelBuilder) {
            SeedCountries(modelBuilder);
            SeedCurrencies(modelBuilder);
            SeedPlaces(modelBuilder);
        }

        private static void SeedCountries(ModelBuilder modelBuilder) {
            modelBuilder.Entity<Country>().HasData(
                new Country {
                    Id = VIETNAM_ID,
                    Code = "VN",
                    Name = "Vietnam"
                },
                new Country {
                    Id = UNITED_STATES_ID,
                    Code = "US",
                    Name = "United States"
                },
                new Country {
                    Id = FRANCE_ID,
                    Code = "FR",
                    Name = "France"
                });
        }

        private static void SeedCurrencies(ModelBuilder modelBuilder) {
            modelBuilder.Entity<Currency>().HasData(
                new Currency {
                    Id = 1,
                    Code = "VND",
                    Name = "Vietnamese Dong"
                },
                new Currency {
                    Id = 2,
                    Code = "USD",
                    Name = "US Dollar"
                },
                new Currency {
                    Id = 3,
                    Code = "EUR",
                    Name = "Euro"
                });
        }

        private static void SeedPlaces(ModelBuilder modelBuilder) {
            modelBuilder.Entity<Place>().HasData(
                new Place {
                    Id = 1,
                    Name = "Ho Chi Minh City",
                    CountryId = VIETNAM_ID
                },
                new Place {
                    Id = 2,
                    Name = "Ha Noi",
                    CountryId = VIETNAM_ID
                },
                new Place {
                    Id = 3,
                    Name = "Da Nang",
                    CountryId = VIETNAM_ID
                },
                new Place {
                    Id = 4,
                    Name = "California",
                    CountryId = UNITED_STATES_ID
                },
                new Place {
                    Id = 5,
                    Name = "Washington DC",
                    CountryId = UNITED_STATES_ID
                },
                new Place {
                    Id = 6,
                    Name = "Paris",
                    CountryId = FRANCE_ID
                });
        }
    }
}