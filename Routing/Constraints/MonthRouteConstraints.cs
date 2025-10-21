
namespace Routing.Constraints
{
    public class MonthRouteConstraints : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if(!values.TryGetValue(routeKey,out var value))
                return false;

            if(int.TryParse(value?.ToString(),out int month))
                return month>=1 && month<=12;
            
            return false;
        }
    }
}
