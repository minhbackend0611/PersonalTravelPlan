namespace PersonalTravelPlan.Business.Validation;

public static class FieldErrorCodes {
    public const string REQUIRED = "required";
    public const string INVALID_VALUE = "invalid_value";
    public const string MAX_LENGTH = "max_length";
    public const string OUT_OF_RANGE = "out_of_range";
    public const string INVALID_BYTE_LENGTH = "invalid_byte_length";
    public const string INVALID_CHOICE = "invalid_choice";
    public const string INVALID_AMOUNT_PRECISION = "invalid_amount_precision";
    public const string INVALID_DATE_ORDER = "invalid_date_order";
    public const string INVALID_FILTER_RANGE = "invalid_filter_range";
    public const string DURATION_INCOMPLETE = "duration_incomplete";
    public const string DURATION_NOT_POSITIVE = "duration_not_positive";
    public const string DURATION_EXCEEDS_DATE_RANGE = "duration_exceeds_date_range";
    public const string DURATION_DIFFERENCE_EXCEEDED = "duration_difference_exceeded";
    public const string REFERENCE_NOT_FOUND = "reference_not_found";
    public const string INVALID_PLACES_FOR_COUNTRY = "invalid_places_for_country";
    public const string INVALID_BULK_DELETE_IDS = "invalid_bulk_delete_ids";
}
