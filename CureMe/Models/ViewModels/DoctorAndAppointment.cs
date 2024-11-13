namespace CureMe.Models.ViewModels
{
    public class DoctorAndAppointment
    {
        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        public string DoctorEmail { get; set; }

        public Appointment Appointment { get; set; }
    }
}
