using Microsoft.AspNetCore.Mvc;

namespace CMSUserService.Exceptions
{
    public class ProblemDetailException : System.Exception
    {
        public ProblemDetails Problem { get; }

        public ProblemDetailException(ProblemDetails problem)
        {
            Problem = problem;
        }
    }
}
