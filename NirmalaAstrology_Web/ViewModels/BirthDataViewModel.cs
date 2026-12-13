using System;
using System.ComponentModel.DataAnnotations;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.ViewModels
{
    public sealed class BirthDataViewModel
    {
        public int? NativeId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(150)]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Nick Name")]
        [StringLength(80)]
        public string NickName { get; set; }

        [Display(Name = "Father's Name")]
        [StringLength(150)]
        public string FatherName { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Birth hour is required.")]
        [Range(1, 12)]
        public int Hour { get; set; }

        [Required]
        [Range(0, 59)]
        public int Minute { get; set; }

        public int Second { get; set; }

        [Required]
        public string Meridiem { get; set; }

        public int? PlaceId { get; set; }
        public string PlaceName { get; set; }
        public string CountryName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public double Timezone { get; set; }

        [Display(Name = "Reference / Address")]
        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(500)]
        public string Remarks { get; set; }

        [Display(Name = "Report")]
        public string ReportChoice { get; set; }

        public string Language { get; set; }
        public bool SaveRecord { get; set; }

        /// <summary>When true, client may refresh place from browser geolocation.</summary>
        public bool AllowGeoAutofill { get; set; }

        public BirthDataViewModel()
        {
            Gender = "M";
            Language = "en";
            Name = "Native";
            ReportChoice = "PRASHAN";
            ApplyNowClock(DateTime.Now);
            // Patiala fallback until portal location / GPS fills the form
            PlaceName = "PATIALA";
            CountryName = "INDIA";
            // Astrolog 32 Patiala: 30°19'37" N, 76°24'01" E.
            Latitude = 30.326944444444m;
            Longitude = 76.400277777778m;
            // Decimal hours IST (also accept packed 5.30 at calc boundary)
            Timezone = 5.5;
            AllowGeoAutofill = true;
        }

        public void ApplyNowClock(DateTime when)
        {
            DateOfBirth = when.Date;
            var hour24 = when.Hour;
            Meridiem = hour24 >= 12 ? "PM" : "AM";
            var hour12 = hour24 % 12;
            if (hour12 == 0) hour12 = 12;
            Hour = hour12;
            Minute = when.Minute;
            Second = when.Second;
        }

        public void ApplyPlace(PlaceModel place)
        {
            if (place == null) return;
            PlaceId = place.PlaceID > 0 ? place.PlaceID : (int?)null;
            PlaceName = place.PlaceName;
            CountryName = place.CountryName;
            Latitude = place.Latitude;
            Longitude = place.Longitude;
            if (!string.IsNullOrWhiteSpace(place.TimeZone))
            {
                // Accept "5.30" packed, "5.5" decimal, "5:30", "IST"
                Timezone = Services.CoreCalcAdapter.ParseTimeZoneToDecimal(place.TimeZone, 5.5);
            }
        }

        public TimeSpan To24HourTime()
        {
            var hour = Hour % 12;
            if (String.Equals(Meridiem, "PM", StringComparison.OrdinalIgnoreCase)) hour += 12;
            var second = Second;
            if (second < 0) { second = 0; }
            if (second > 59) { second = 59; }
            return new TimeSpan(hour, Minute, second);
        }
    }
}
