using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;
using System.Security.Claims;

namespace Framework.Infrastructure.Api;

public class RequestOwnerBinder : IActionFilter, IEndpointFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.HttpContext.User.Claims.Any())
            return;

        foreach (var parameter in context.ActionArguments.Where(a => a.Value != null))
        {
            var model = parameter.Value!;

            var userIdProp = model.GetType()
                .GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .SingleOrDefault(prop => Attribute.IsDefined(prop, typeof(RequestOwnerAttribute)));

            if (userIdProp != null && userIdProp.CanWrite)
            {
                var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                    userIdProp.SetValue(model, new Guid(userId));
                break;
            }
        }
    }
    public void OnActionExecuted(ActionExecutedContext context) { }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var httpContext = context.HttpContext;

        if (!httpContext.User.Claims.Any())
            return await next(context);

        foreach (var argument in context.Arguments)
        {
            if (argument == null)
                continue;

            var model = argument;

            var userIdProp = model.GetType()
                .GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .SingleOrDefault(prop => Attribute.IsDefined(prop, typeof(RequestOwnerAttribute)));

            if (userIdProp != null && userIdProp.CanWrite)
            {
                var userId = httpContext.User.FindFirstValue("sub");
                if (!string.IsNullOrEmpty(userId))
                    userIdProp.SetValue(model, new Guid(userId));
            }

            var userNameProp = model.GetType()
                .GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .SingleOrDefault(prop => Attribute.IsDefined(prop, typeof(RequestOwnerUserNameAttribute)));

            if (userNameProp != null && userNameProp.CanWrite)
            {
                var userName = httpContext.User.FindFirstValue("unique_name");
                if (!string.IsNullOrEmpty(userName))
                    userNameProp.SetValue(model, userName);
            }

            var groupIdProp = model.GetType()
                .GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .SingleOrDefault(prop => Attribute.IsDefined(prop, typeof(RequestOwnerGroupAttribute)));

            if (groupIdProp != null && groupIdProp.CanWrite)
            {
                var groupId = httpContext.User.FindFirstValue("group");
                if (!string.IsNullOrEmpty(groupId))
                    groupIdProp.SetValue(model, new Guid(groupId));
            }
        }

        return await next(context);
    }
}