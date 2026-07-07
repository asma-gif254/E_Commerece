using E_Commerece_Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerece_Api.Controllers
{
    internal static class ApiBaseControllerHelpers
    {
        public static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firsterror = errors[0];
            var statuscode = firsterror.ErrorType switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError,
               
            };

            var problem = new ProblemDetails()
            {
                Status = statuscode,
                Title = firsterror.Code,
                Detail = firsterror.Description,
                Extensions = { ["errors"] = errors }
            };
            return new ObjectResult(problem);

        }
    }
}