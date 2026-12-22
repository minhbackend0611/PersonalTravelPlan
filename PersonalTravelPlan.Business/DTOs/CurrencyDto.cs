namespace PersonalTravelPlan.Business.DTOs;

public sealed class CurrencyDto {
    public CurrencyDto(int id, string code, string name) {
        Id = id;
        Code = code;
        Name = name;
    }

    public int Id {
        get;
    }

    public string Code {
        get;
    }

    public string Name {
        get;
    }
}
