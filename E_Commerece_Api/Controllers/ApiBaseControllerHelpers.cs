using E_Commerece_Application.Common;
using Microsoft.AspNetCore.Mvc;
using MyErrorType = E_Commerece_Application.Common.ErrorType;

namespace E_Commerece_Api.Controllers
{
    internal static class ApiBaseControllerHelpers
    {
        public static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firsterror = errors[0];
            int statuscode = firsterror.ErrorType switch
            {
                    E_Commerece_Application.Common.ErrorType.NotFound => StatusCodes.Status404NotFound,
                    E_Commerece_Application.Common.ErrorType.Validation => StatusCodes.Status400BadRequest,
                    E_Commerece_Application.Common.ErrorType.Conflict => StatusCodes.Status409Conflict,
                    E_Commerece_Application.Common.ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                    E_Commerece_Application.Common.ErrorType.Forbidden => StatusCodes.Status403Forbidden,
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