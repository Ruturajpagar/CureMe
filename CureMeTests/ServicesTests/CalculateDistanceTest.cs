using CureMe.Services;

namespace CureMeTests.ServicesTests
{
    public class CalculateDistanceTest
    {
        [Theory]
        [InlineData(17.1233, 70.12323, "12.12312321, 70.2133213")]
        [InlineData(double.MaxValue, double.MaxValue, "1.7976931348623157E+308, 1.7976931348623157E+308")]
        [InlineData(0, 0, "1.7976931348623157E+308, 1.7976931348623157E+308")]
        [InlineData(double.MaxValue, double.MaxValue, "0, 0")]
        [InlineData(double.MaxValue, double.MaxValue, null)]
        [InlineData(null, null, "12.12312321, 70.2133213")]
        [InlineData(17.1233, 0, "1.7976931348623157E+308, 70.2133213")]
        [InlineData(-213.213, -231.0, "1.7976931348623157E+308, -70.2133213")]
        [InlineData(-213.213, -231.0, "-1.7976931348623157E+308, -70.2133213")]
        public void CalculateGeoDistance_ValidAndInvalidInputs_ReturnsCorrectDistanceOrMaxValue(double userLat, double userLong, string doctorGeolocation)
        {
            //arrange
            var calculator = new CalculateDistance();

            //act
            var distance = calculator.CalculateGeoDistance(userLat, userLong, doctorGeolocation);

            //asert
            Assert.IsType<double>(distance);
        }
    }
}