using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CureMe.Models
{
    /// <summary>
    /// Represents the details of a doctor, including personal information, qualifications, location, specialization, and verification status.
    /// </summary>
    public class DoctorsDetails
    {
        /// <summary>
        /// Gets or sets the unique identifier of the doctor.
        /// </summary>
        /// <value>The unique identifier for the doctor.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the doctor.
        /// </summary>
        /// <value>The name of the doctor. The name cannot exceed 150 characters.</value>
        /// <exception cref="ArgumentException">Thrown when the name exceeds 150 characters.</exception>
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot be longer than 150 characters.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email address of the doctor.
        /// </summary>
        /// <value>The email address of the doctor.</value>
        [ValidateNever]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the qualifications of the doctor.
        /// </summary>
        /// <value>The qualifications of the doctor. The qualification cannot exceed 100 characters.</value>
        [Required(ErrorMessage = "Qualification is required.")]
        [StringLength(100, ErrorMessage = "Qualification cannot be longer than 100 characters.")]
        public string Qualification { get; set; }

        /// <summary>
        /// Gets or sets the short address of the doctor's location.
        /// </summary>
        /// <value>The short address of the doctor's location. The address cannot exceed 250 characters.</value>
        [Required(ErrorMessage = "Address is required.")]
        [StringLength(250, ErrorMessage = "Address cannot be longer than 250 characters.")]
        public string ShortAddress { get; set; }

        /// <summary>
        /// Gets or sets the geolocation of the doctor.
        /// </summary>
        /// <value>The geolocation of the doctor in the format of latitude and longitude coordinates.</value>
        [Required(ErrorMessage = "GeoLocation is required.")]
        public string GeoLocation { get; set; }

        /// <summary>
        /// Gets or sets the specialization category of the doctor.
        /// </summary>
        /// <value>The category or specialization of the doctor, such as cardiology, dermatology, etc.</value>
        [Required(ErrorMessage = "Specialization category is required.")]
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the doctor is verified.
        /// </summary>
        /// <value>True if the doctor is verified; otherwise, false.</value>
        [DefaultValue(false)]
        public bool Verified { get; set; }

        /// <summary>
        /// Gets or sets the distance between the user and the doctor.
        /// </summary>
        /// <value>The distance in kilometers between the user and the doctor. The default value is 0.</value>
        [DefaultValue(0)]
        public double Distance { get; set; }
    }
}
