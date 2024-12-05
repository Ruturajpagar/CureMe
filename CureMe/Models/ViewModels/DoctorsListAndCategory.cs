namespace CureMe.Models.ViewModels
{
    /// <summary>
    /// Represents a view model containing a list of doctors and their associated categories.
    /// This model is used to display the list of doctors along with the available specialization categories.
    /// </summary>
    public class DoctorsListAndCategory
    {
        /// <summary>
        /// Gets or sets the list of doctor details.
        /// </summary>
        /// <value>A list of <see cref="DoctorsDetails"/> objects representing the details of each doctor.</value>
        public List<DoctorsDetails> DoctorsDetails { get; set; }

        /// <summary>
        /// Gets or sets the list of categories.
        /// </summary>
        /// <value>A list of strings representing different specialization categories available for doctors.</value>
        public List<string> Category { get; set; }
    }
}
