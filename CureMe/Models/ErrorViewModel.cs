namespace CureMe.Models
{
    /// <summary>
    /// Represents the model for error details in the application.
    /// This model is used to display error information to the user, including an optional request identifier.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Gets or sets the unique request identifier associated with the error.
        /// </summary>
        /// <value>The request identifier for the error, or <c>null</c> if not available.</value>
        public string? RequestId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the request identifier should be shown.
        /// </summary>
        /// <value><c>true</c> if the request identifier is not <c>null</c> or empty; otherwise, <c>false</c>.</value>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
