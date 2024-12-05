namespace CureMe.Models.ViewModels
{
    /// <summary>
    /// Represents a view model containing detailed information about a doctor and their associated verification meeting.
    /// This model is used to display both the doctor's details and the meeting details for verification.
    /// </summary>
    public class DoctorDetailsAndMeetingDetails
    {
        /// <summary>
        /// Gets or sets the details of the doctor.
        /// </summary>
        /// <value>The details of the doctor, including personal information and qualifications.</value>
        public DoctorsDetails DoctorsDetails { get; set; }

        /// <summary>
        /// Gets or sets the details of the doctor's verification meeting.
        /// </summary>
        /// <value>The verification meeting details, including the scheduled date and time for verification.</value>
        public DoctorVerificationMeeting DoctorVerificationMeeting { get; set; }
    }
}
