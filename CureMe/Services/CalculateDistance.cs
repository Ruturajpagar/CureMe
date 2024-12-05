namespace CureMe.Services
{
    /// <summary>
    /// Provides methods for calculating geographical distance between two points using the Haversine formula.
    /// </summary>
    public class CalculateDistance
    {
        /// <summary>
        /// The radius of the Earth in kilometers.
        /// </summary>
        const double EarthRadiusKm = 6371.0;

        /// <summary>
        /// Converts an angle in degrees to radians.
        /// </summary>
        /// <param name="degrees">The angle in degrees.</param>
        /// <returns>The angle in radians.</returns>
        public double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }

        /// <summary>
        /// Calculates the geographical distance between the user's location and a doctor's location.
        /// The distance is computed using the Haversine formula.
        /// </summary>
        /// <param name="userLat">The latitude of the user's location.</param>
        /// <param name="userLong">The longitude of the user's location.</param>
        /// <param name="doctorGeolocation">A string representing the doctor's geolocation in the format "latitude,longitude".</param>
        /// <returns>The distance in kilometers between the user and the doctor, or <see cref="double.MaxValue"/> if the geolocation is invalid or missing.</returns>
        public double CalculateGeoDistance(double userLat, double userLong, string doctorGeolocation)
        {
            if (string.IsNullOrEmpty(doctorGeolocation))
            {
                return double.MaxValue;
            }

            var geolocationParts = doctorGeolocation.Split(',');
            if (geolocationParts.Length != 2)
            {
                return double.MaxValue;
            }

            string doctorLatStr = geolocationParts[0].Trim();
            string doctorLongStr = geolocationParts[1].Trim();

            if (string.IsNullOrEmpty(doctorLatStr) || string.IsNullOrEmpty(doctorLongStr))
            {
                return double.MaxValue;
            }

            double doctorLat = double.Parse(doctorLatStr);
            double doctorLong = double.Parse(doctorLongStr);

            double dLat = ToRadians(doctorLat - userLat);
            double dLong = ToRadians(doctorLong - userLong);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(userLat)) * Math.Cos(ToRadians(doctorLat)) *
                       Math.Sin(dLong / 2) * Math.Sin(dLong / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            double distance = EarthRadiusKm * c;
            return distance;
        }

    }
}
