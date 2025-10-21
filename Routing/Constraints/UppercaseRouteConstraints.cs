
namespace Routing.Constraints
{
    public class UppercaseRouteConstraints : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if(!values.TryGetValue(routeKey, out var routeValue)) 
                return false;

            if(!string.IsNullOrEmpty(routeValue?.ToString()) && char.IsUpper(routeValue.ToString()[0]))
                return true;
            return false;
        }
    }
}
