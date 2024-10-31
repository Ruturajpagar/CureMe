namespace CureMe.Models
{
    public class DoctorVerificationMeeting
    {
        public int Id { get; set; }
        public string StaffId { get; set; }
        public int DoctorId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
    }
}
