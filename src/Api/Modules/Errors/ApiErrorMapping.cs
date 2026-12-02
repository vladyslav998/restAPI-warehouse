using Application.Common.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class ApiErrorMapping
{
    public static ObjectResult ToObjectResult(this WarehouseException error)
        => CreateProblem(error.Message, error switch
        {
            WarehouseAlreadyExistsException => StatusCodes.Status409Conflict,
            WarehouseNotFoundException => StatusCodes.Status404NotFound,
            WarehouseUnhandledException => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        });

    public static ObjectResult ToObjectResult(this CategoryException error)
        => CreateProblem(error.Message, error switch
        {
            CategoryAlreadyExistsException => StatusCodes.Status409Conflict,
            CategoryNotFoundException => StatusCodes.Status404NotFound,
            CategoryUnhandledException => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        });

    public static ObjectResult ToObjectResult(this ItemException error)
    {
        var result = CreateProblem(error.Message, error switch
        {
            ItemAlreadyExistsException => StatusCodes.Status409Conflict,
            ItemNotFoundException or ItemGroupsNotFoundException or ItemWarehouseNotFoundException
                => StatusCodes.Status404NotFound,
            ItemUnhandledException => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        });

        if (error is ItemGroupsNotFoundException groupsNotFound)
        {
            ((ProblemDetails)result.Value!).Extensions["missingCategoryIds"] = groupsNotFound.MissingGroupIds;
        }
        if (error is ItemWarehouseNotFoundException warehouseNotFound)
        {
            ((ProblemDetails)result.Value!).Extensions["warehouseId"] = warehouseNotFound.WarehouseId;
        }
        return result;
    }

    private static ObjectResult CreateProblem(string detail, int statusCode)
        => new(new ProblemDetails
        {
            Title = statusCode switch
            {
                StatusCodes.Status404NotFound => "Resource not found",
                StatusCodes.Status409Conflict => "Conflict",
                _ => "Unexpected error"
            },
            Detail = detail,
            Status = statusCode
        })
        {
            StatusCode = statusCode
        };
}
