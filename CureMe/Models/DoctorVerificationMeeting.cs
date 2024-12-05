using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace CureMe.Models
{
    /// <summary>
    /// Represents a meeting for the verification of a doctor, including the doctor, staff involved, date, and time.
    /// </summary>
    public class DoctorVerificationMeeting
    {
        /// <summary>
        /// Gets or sets the unique identifier for the verification meeting.
        /// </summary>
        /// <value>The unique identifier for the meeting.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the staff member responsible for the verification meeting.
        /// </summary>
        /// <value>The ID of the staff member involved in the meeting.</value>
        /// <remarks>This field is not validated.</remarks>
        [ValidateNever]
        public string StaffId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the doctor being verified.
        /// </summary>
        /// <value>The ID of the doctor.</value>
        public int DoctorId { get; set; }

        /// <summary>
        /// Gets or sets the date of the doctor verification meeting.
        /// </summary>
        /// <value>The date of the meeting.</value>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Gets or sets the time of the doctor verification meeting.
        /// </summary>
        /// <value>The time of the meeting. This field is required.</value>
        /// <exception cref="ArgumentNullException">Thrown when the time is not provided.</exception>
        [Required(ErrorMessage = "Time is Required")]
        public TimeOnly Time { get; set; }
    }
}
