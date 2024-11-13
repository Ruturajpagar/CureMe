using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace CureMe.Models
{
    public class DoctorVerificationMeeting
    {
        public int Id { get; set; }

        [ValidateNever]
        public string StaffId { get; set; }

        public int DoctorId { get; set; }
        
        public DateOnly Date { get; set; }

        [Required(ErrorMessage = "Time is Required")]
        public TimeOnly Time { get; set; }
    }
}
