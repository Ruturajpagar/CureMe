using System.ComponentModel.DataAnnotations;

namespace CureMe.Models
{
    /// <summary>
    /// Represents the registration model for a staff member.
    /// This model is used to capture the required information for registering a new staff member, including their name, email, password, and role.
    /// </summary>
    public class StaffRegistration
    {
        /// <summary>
        /// Gets or sets the full name of the staff member.
        /// The name is required and cannot be longer than 150 characters.
        /// </summary>
        /// <value>The full name of the staff member.</value>
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot be longer than 150 characters.")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email address of the staff member.
        /// The email is required, must be in a valid email format, and cannot exceed 150 characters.
        /// </summary>
        /// <value>The email address of the staff member.</value>
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email cannot be longer than 150 characters.")]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the password for the staff member.
        /// The password is required, must be at least 6 characters long, and cannot exceed 100 characters.
        /// </summary>
        /// <value>The password for the staff member.</value>
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the confirmation password for the staff member.
        /// The confirmation password is required and must match the entered password.
        /// </summary>
        /// <value>The confirmation password for the staff member.</value>
        [Required(ErrorMessage = "Please confirm your password.")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the staff member has administrative privileges.
        /// This property is optional and is set to <c>false</c> by default.
        /// </summary>
        /// <value><c>true</c> if the staff member is an admin; otherwise, <c>false</c>.</value>
        public bool IsAdmin { get; set; }
    }
}
