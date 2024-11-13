using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CureMe.Models
{
    public class DoctorsDetails
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot be longer than 150 characters.")]
        public string Name { get; set; }

        [ValidateNever]
        public string Email { get; set; }

        [Required(ErrorMessage = "Qualification is required.")]
        [StringLength(100, ErrorMessage = "Qualification cannot be longer than 100 characters.")]
        public string Qualification { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(250, ErrorMessage = "Address cannot be longer than 250 characters.")]
        public string ShortAddress { get; set; }

        [Required(ErrorMessage = "GeoLocation is required.")]
        public string GeoLocation { get; set; }

        [Required(ErrorMessage = "Specialization category is required.")]
        public string Category { get; set; }

        [DefaultValue(false)]
        public bool Verified { get; set; }

        [DefaultValue(0)]
        public double Distance { get; set; }
    }
}
