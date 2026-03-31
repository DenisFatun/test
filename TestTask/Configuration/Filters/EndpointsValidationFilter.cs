using System.ComponentModel.DataAnnotations;

namespace TestTask.Configuration
{
    public static class EndpointsValidationFilter
    {
        public static RouteHandlerBuilder Validate<T>(this RouteHandlerBuilder builder)
        {
            builder.AddEndpointFilter(async delegate (EndpointFilterInvocationContext invocationContext, EndpointFilterDelegate next)
            {
                T argument = invocationContext.Arguments.OfType<T>().FirstOrDefault();
                if (argument != null)
                {
                    (List<ValidationResult> Results, bool IsValid) response = argument.DataAnnotationsValidate();
                    if (!response.IsValid)
                    {
                        invocationContext.HttpContext.Response.StatusCode = 400;
                        return response.Results.Select(x => x.ErrorMessage);
                    }
                }

                return await next(invocationContext);
            });
            return builder;
        }

        public static (List<ValidationResult> Results, bool IsValid) DataAnnotationsValidate(this object model)
        {
            List<ValidationResult> list = new List<ValidationResult>();
            ValidationContext validationContext = new ValidationContext(model);
            bool item = Validator.TryValidateObject(model, validationContext, list, validateAllProperties: true);
            return (Results: list, IsValid: item);
        }
    }
}
