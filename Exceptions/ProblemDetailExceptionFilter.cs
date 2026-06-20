using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CMSUserService.Exceptions
{
    public class ProblemDetailExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            ProblemDetails problemDetails;

            if (context.Exception is ProblemDetailException exception)
            {
                context.Result = new ObjectResult(exception.Problem)
                {
                    StatusCode = exception.Problem?.Status
                };
            }
            else
            {
                context.Result = new ObjectResult(context.Exception)
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }

            context.ExceptionHandled = true;
        }
    }
}