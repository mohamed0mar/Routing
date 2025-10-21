
namespace Routing.Constraints
{
    public class DayRouteConstraints : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (!values.TryGetValue(routeKey, out var value))
                return false;
            if (int.TryParse(value?.ToString(), out int day))
                return day >= 1 && day <= 31;

            return false;
        }
    }
}