using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using server.Domain;

namespace server.Infrastructure
{
    /// <summary>Translates <see cref="DomainException"/>s into problem details responses.</summary>
    public sealed class DomainExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetails;

        public DomainExceptionHandler(IProblemDetailsService problemDetails)
        {
            _problemDetails = problemDetails;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not DomainException domain)
            {
                return false;
            }

            ProblemDetails problem = domain switch
            {
                ValidationException v => new ValidationProblemDetails(v.Errors.ToDictionary(e => e.Key, e => e.Value)),
                ConflictException c => new ValidationProblemDetails(new Dictionary<string, string[]> { [c.Field] = new[] { c.Message } }),
                _ => new ProblemDetails()
            };
            problem.Status = domain.StatusCode;
            problem.Title = domain.Title;
            problem.Detail = domain.Message;
            if (domain is AccountLockedException locked)
            {
                problem.Extensions["lockoutEnd"] = locked.LockoutEnd;
            }

            httpContext.Response.StatusCode = domain.StatusCode;
            return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });
        }
    }
}
