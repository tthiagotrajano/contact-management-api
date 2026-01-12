using ContactManagement.Exceptions;
using ContactManagement.Responses;
using AuthenticationException = ContactManagement.Exceptions.AuthenticationException;
using ValidationException = ContactManagement.Exceptions.ValidationException;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        ApiErrorResponse error;
        response.StatusCode = ex switch
        {
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            ForbiddenException => StatusCodes.Status403Forbidden,
            NotFoundException => StatusCodes.Status404NotFound,

            BadRequestException => StatusCodes.Status400BadRequest,
            ValidationException => StatusCodes.Status400BadRequest,
            AuthenticationException => StatusCodes.Status401Unauthorized,
            HttpContextUnavailableException => StatusCodes.Status500InternalServerError,
            InternalServerErrorException => StatusCodes.Status500InternalServerError,

            ArgumentException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        error = new ApiErrorResponse
        {
            StatusCode = response.StatusCode,
            Error = ex.GetType().Name,
            Message = ex.Message
        };

        return response.WriteAsJsonAsync(error);
    }
}
