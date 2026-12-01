using EasyClinic.Domain.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EasyClinic.API.Extensions;

public static class ErrorExtensions
{
    //// للـ Controllers
    //public static ObjectResult ToProblem(this ControllerBase controller, Error error) =>
    //    controller.Problem(
    //        statusCode: error.Type.ToStatusCode(),
    //        title: error.Code,
    //        detail: error.Description);

    //// للـ Minimal APIs
    //public static IResult ToProblem(this Error error) =>
    //    Results.Problem(
    //        statusCode: error.Type.ToStatusCode(),
    //        title: error.Code,
    //        detail: error.Description);

    public static ActionResult ToProblem(this ControllerBase controller, Error error)
    {
        if (error.ValidationErrors is not null)
            return controller.ValidationProblem(new ValidationProblemDetails(
                error.ValidationErrors.ToDictionary(e => e.Key, e => e.Value)));

        return controller.Problem(
            statusCode: error.Type.ToStatusCode(), title: error.Code, detail: error.Description);
    }

    public static IResult ToProblem(this Error error) =>
        error.ValidationErrors is not null
            ? Results.ValidationProblem(error.ValidationErrors.ToDictionary(e => e.Key, e => e.Value))
            : Results.Problem(statusCode: error.Type.ToStatusCode(), title: error.Code, detail: error.Description);

    public static IActionResult NoContentOrProblem(this ControllerBase controller, Result result) =>
    result.IsFailure ? controller.ToProblem(result.Error) : controller.NoContent();

    public static IActionResult OkOrProblem<T>(this ControllerBase controller, Result<T> result) =>
        result.IsFailure ? controller.ToProblem(result.Error) : controller.Ok(result.Value);
}