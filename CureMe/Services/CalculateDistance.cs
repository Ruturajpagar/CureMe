namespace CureMe.Services
{
    public class CalculateDistance
    {
        const double EarthRadiusKm = 6371.0;

        public double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }

        //Haversine formula
        public double CalculateGeoDistance(double userLat, double userLong, string doctorGeolocation)
        {
            // Check if the doctor's geolocation is valid (not null or empty)
            if (string.IsNullOrEmpty(doctorGeolocation))
            {
                throw new ArgumentException("Doctor's geolocation is missing.");
            }

            var geolocationParts = doctorGeolocation.Split(',');
            if (geolocationParts.Length != 2)
            {
                throw new ArgumentException("Invalid geolocation format.");
            }

            string doctorLatStr = geolocationParts[0].Trim();
            string doctorLongStr = geolocationParts[1].Trim();

            // Use the optimized validity check
            if (string.IsNullOrEmpty(doctorLatStr) || string.IsNullOrEmpty(doctorLongStr))
            {
                throw new ArgumentException("Doctor's latitude or longitude is missing or invalid.");
            }

            // Convert latitude and longitude to double
            double doctorLat = double.Parse(doctorLatStr);
            double doctorLong = double.Parse(doctorLongStr);

            // Haversine formula to calculate the distance
            double dLat = ToRadians(doctorLat - userLat);
            double dLong = ToRadians(doctorLong - userLong);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(userLat)) * Math.Cos(ToRadians(doctorLat)) *
                       Math.Sin(dLong / 2) * Math.Sin(dLong / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            // Distance in kilometers
            double distance = EarthRadiusKm * c;
            return distance;
        }

    }
}
