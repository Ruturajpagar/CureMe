using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace CureMe.Models
{
    public class DoctorsDetails
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Qualification { get; set; }
        public string ShortAddress { get; set; }
        public string GeoLocation { get; set; }
        public string Category { get; set; }

        [DefaultValue(false)]
        public bool Verified { get; set; }
        [DefaultValue(0)]
        public double Distance { get; set; }
    }
}
