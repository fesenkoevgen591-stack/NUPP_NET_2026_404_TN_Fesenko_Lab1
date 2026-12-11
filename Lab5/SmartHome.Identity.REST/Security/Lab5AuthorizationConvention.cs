using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using SmartHome.REST.Controllers;

namespace SmartHome.Identity.REST.Security;

public sealed class Lab5AuthorizationConvention : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        var controllerType = controller.ControllerType.AsType();
        if (controllerType != typeof(RoomsController) && controllerType != typeof(DevicesController))
        {
            return;
        }

        foreach (var action in controller.Actions)
        {
            var methods = action.Attributes.OfType<IActionHttpMethodProvider>()
                .SelectMany(attribute => attribute.HttpMethods).ToArray();
            if (methods.Length > 0 && methods.All(method => method == HttpMethods.Get))
            {
                continue;
            }

            var roles = controllerType == typeof(DevicesController) && !methods.Contains(HttpMethods.Delete)
                ? $"{Lab5Roles.Operator},{Lab5Roles.Administrator}"
                : Lab5Roles.Administrator;
            action.Filters.Add(new AuthorizeFilter(new[] { new AuthorizeAttribute
            {
                AuthenticationSchemes = IdentityConstants.BearerScheme,
                Roles = roles
            } }));
        }
    }
}
