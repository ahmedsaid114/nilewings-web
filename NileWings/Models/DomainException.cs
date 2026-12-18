namespace NileWings.Models
{
    /// <summary>Thrown when a business rule is violated. Mapped to HTTP 400/409 by the API.</summary>
    public class DomainException(string message, int statusCode = 400) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;

        public static DomainException NotFound(string what) => new($"{what} was not found.", 404);
        public static DomainException Conflict(string message) => new(message, 409);
        public static DomainException Forbidden(string message) => new(message, 403);
    }
}
