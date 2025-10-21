
namespace Routing.Constraints
{
    public class EvenNumberRouteConstrains : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if(!values.TryGetValue(routeKey, out var routeValue)) 
                return false;

            if(int.TryParse(routeValue?.ToString(),out int number))
                return number %2 == 0;

            return false;

        }
    }
}
