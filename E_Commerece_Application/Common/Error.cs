using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace E_Commerece_Application.Common
{


    public class Error
    {
        public string Code { get; }
        public string Description { get; }
        public ErrorType ErrorType { get; }

        public Error(string code, string description, ErrorType errorType)
        {
            Code = code;
            Description = description;
            ErrorType = errorType;
        }



        public static Error Failure(string code = "General.Failure", string description = "A general failure has occurred.")
          => new(code, description, ErrorType.Failure);

        public static Error Validation(string code = "General. Validation", string description = "A validation error has occurred.")
           => new(code, description, ErrorType.Validation);

        public static Error NotFound(string code = "General. NotFound", string description = "The requested resource was not found.")
            => new(code, description, ErrorType.NotFound);

        public static Error Conflict(string code = "General. Conflict", string description = "A conflict occurred with the current state")
            => new(code, description, ErrorType.Conflict);

        public static Error Unauthorized(string code = "General. Unauthorized", string description = "Access is denied due to lack of authorization")
           => new(code, description, ErrorType.Unauthorized);

        public static Error Forbidden(string code = "General.Forbidden", string description = "The operation is forbidden.")
          => new(code, description, ErrorType.Forbidden);

        public static Error InvalidCredentials(string code = "General. InvalidCredentials", string description = "The provided credentials")
         => new(code, description, ErrorType.InvalidCredintials);

        public static implicit operator int(Error v)
        {
            throw new NotImplementedException();
        }
    }

    public enum ErrorType
    {
        Failure = 0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        Unauthorized = 4,
        Forbidden = 5,
        InvalidCredintials = 6,
    }
}
