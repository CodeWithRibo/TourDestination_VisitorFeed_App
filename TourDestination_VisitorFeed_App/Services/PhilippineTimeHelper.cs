using System;

namespace TourDestination_VisitorFeed_App.Services
{
    public static class PhilippineTimeHelper
    {
        private static readonly TimeZoneInfo PhilippineTimeZone = ResolvePhilippineTimeZone();

        private static TimeZoneInfo ResolvePhilippineTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.CreateCustomTimeZone(
                    "PST",
                    TimeSpan.FromHours(8),
                    "Philippine Standard Time",
                    "PST");
            }
            catch (InvalidTimeZoneException)
            {
                return TimeZoneInfo.CreateCustomTimeZone(
                    "PST",
                    TimeSpan.FromHours(8),
                    "Philippine Standard Time",
                    "PST");
            }
        }

        public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, PhilippineTimeZone);

        public static DateTime Today => Now.Date;

        public static DateTime ToPhilippineTime(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Local)
            {
                return TimeZoneInfo.ConvertTimeFromUtc(dt.ToUniversalTime(), PhilippineTimeZone);
            }

            var utc = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
            return TimeZoneInfo.ConvertTimeFromUtc(utc, PhilippineTimeZone);
        }
    }
}
