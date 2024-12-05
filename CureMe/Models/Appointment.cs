namespace CureMe.Models
{
    /// <summary>
    /// Represents an appointment between a user (patient) and a doctor.
    /// </summary>
    public class Appointment
    {
        /// <summary>
        /// Gets or sets the unique identifier for the appointment.
        /// </summary>
        /// <value>The unique identifier for the appointment.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user (patient) identifier associated with the appointment.
        /// </summary>
        /// <value>The unique identifier of the user (patient).</value>
        public string UserId { get; set; }

        /// <summary>
        /// Gets or sets the user (patient) name associated with the appointment.
        /// </summary>
        /// <value>The name of the user (patient).</value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the doctor identifier associated with the appointment.
        /// </summary>
        /// <value>The unique identifier of the doctor.</value>
        public int DoctorId { get; set; }

        /// <summary>
        /// Gets or sets the doctor’s name associated with the appointment.
        /// </summary>
        /// <value>The name of the doctor.</value>
        public string DoctorName { get; set; }

        /// <summary>
        /// Gets or sets the date of the appointment.
        /// </summary>
        /// <value>The date of the appointment.</value>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Gets or sets the time of the appointment.
        /// </summary>
        /// <value>The time of the appointment.</value>
        public TimeOnly Time { get; set; }

        /// <summary>
        /// Gets or sets the status of the appointment.
        /// </summary>
        /// <value>The status of the appointment, e.g., 'Pending', 'Approved', 'Cancelled'.</value>
        public string Status { get; set; }
    }
}
