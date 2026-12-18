using Microsoft.AspNetCore.Mvc;

namespace TradeApi.Infrastructure;

public static class ApiProblem
{
    public static ProblemDetails Details(int status, string code, string title)
    {
        var problem = new ProblemDetails { Status = status, Title = title };
        problem.Extensions["code"] = code;
        return problem;
    }

    public static ObjectResult Create(int status, string code, string title)
    {
        return new ObjectResult(Details(status, code, title))
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}
