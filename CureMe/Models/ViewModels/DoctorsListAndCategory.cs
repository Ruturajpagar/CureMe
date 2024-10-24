using CureMe.Models;

namespace CureMe.Models.ViewModels
{
    public class DoctorsListAndCategory
    {
        public List<DoctorsDetails> DoctorsDetails { get; set; }
        public List<string> Category { get; set; }
    }
}
