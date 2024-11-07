using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CureMe.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public string Status { get; set; }

    }
}
