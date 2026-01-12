namespace ContactManagement.Exceptions
{
    public class HttpContextUnavailableException : Exception
    {
        public HttpContextUnavailableException(string message) : base(message) { }
    }
}
