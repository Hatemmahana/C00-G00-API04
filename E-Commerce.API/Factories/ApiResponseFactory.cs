using Microsoft.AspNetCore.Mvc;
using static Shared.ErrorModels.ValidationErrorResponse;

namespace E_Commerce.API.Factories
{
    public class ApiResponseFactory
    {
        public static IActionResult CustomValidationErrorResponse(ActionContext context)
        {
           var errors = context.ModelState
                .Where(e => e.Value?.Errors.Any()==true)
                .Select(e => new ValidationError()
                {
                    Field = e.Key,
                    Errors = e.Value?.Errors.Select(er => er.ErrorMessage)??new List<string>()
                });
            var response = new Shared.ErrorModels.ValidationErrorResponse
            {
                Errors = errors,
                StatusCode = StatusCodes.Status400BadRequest,
                ErrorMessage ="One Or More Validation Happend"
            };
            return new BadRequestObjectResult(response);
        }
    }
}
