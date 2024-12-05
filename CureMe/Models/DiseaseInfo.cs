namespace CureMe.Models
{
    /// <summary>
    /// Represents the information about a disease, including its possible names, symptoms, home remedies, and categories.
    /// </summary>
    public class DiseaseInfo
    {
        /// <summary>
        /// Gets or sets the list of possible disease names.
        /// </summary>
        /// <value>A list of disease names that might be associated with the symptoms.</value>
        public List<string> PossibleDiseaseName { get; set; }

        /// <summary>
        /// Gets or sets the list of symptoms associated with the disease.
        /// </summary>
        /// <value>A list of symptoms that are typically observed for the disease.</value>
        public List<string> Symptoms { get; set; }

        /// <summary>
        /// Gets or sets the list of home remedies for treating the disease.
        /// </summary>
        /// <value>A list of home remedies that can help alleviate the symptoms or treat the disease.</value>
        public List<string> HomeRemedies { get; set; }

        /// <summary>
        /// Gets or sets the list of categories that the disease falls under.
        /// </summary>
        /// <value>A list of categories such as 'General Practitioner', 'Neurologist', etc., that classify the disease.</value>
        public List<string> Category {  get; set; }
    }
}
