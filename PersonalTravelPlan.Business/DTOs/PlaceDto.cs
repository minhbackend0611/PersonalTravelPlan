namespace PersonalTravelPlan.Business.DTOs;

public sealed class PlaceDto {
    public PlaceDto(int id, string name) {
        Id = id;
        Name = name;
    }

    public int Id {
        get;
    }

    public string Name {
        get;
    }
}
