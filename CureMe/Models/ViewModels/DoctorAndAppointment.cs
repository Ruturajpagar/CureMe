namespace CureMe.Models.ViewModels
{
    /// <summary>
    /// Represents a view model containing information about a doctor and their associated appointment.
    /// This model is used to display the details of a doctor and the appointment associated with them.
    /// </summary>
    public class DoctorAndAppointment
    {
        /// <summary>
        /// Gets or sets the unique identifier for the doctor.
        /// </summary>
        /// <value>The unique identifier for the doctor.</value>
        public int DoctorId { get; set; }

        /// <summary>
        /// Gets or sets the full name of the doctor.
        /// </summary>
        /// <value>The full name of the doctor.</value>
        public string DoctorName { get; set; }

        /// <summary>
        /// Gets or sets the email address of the doctor.
        /// </summary>
        /// <value>The email address of the doctor.</value>
        public string DoctorEmail { get; set; }

        /// <summary>
        /// Gets or sets the appointment details associated with the doctor.
        /// </summary>
        /// <value>The appointment associated with the doctor.</value>
        public Appointment Appointment { get; set; }
    }
}
