namespace NewKundali.Components.Services
{
    public class FormDetails
    {
        public string? Name { get; set; }
        public string? Gender { get; set; }

        public int? DateOfBirth { get; set; }
        public int? MonthOfBirth { get; set; }
        public int? YearOfBirth { get; set; }

        public int? HourOfBirth { get; set; }
        public int? MinOfBirth { get; set; }
        public int? SecOfBirth { get; set; }

        public int? hr { get; set; }
        public int? min { get; set; }

        public string selectedState { get; set; } = string.Empty;
        public string selectedLat { get; set; } = string.Empty;
        public string selectedLong { get; set; } = string.Empty;
        public string selectedZone { get; set; } = string.Empty;
        public string selectedTimeZone { get; set; } = string.Empty;
        public string? selectedPlace { get; set; } = string.Empty;
        public string? selectedCountry { get; set; } = string.Empty;



        public int WarTimeHour { get; set; } = 0;

        public int WarTimeMinute { get; set; } = 0;

        public string? ayanmasa { get; set; } = "lahiri";

        public string? truerahuketu { get; set; }
    }
}
