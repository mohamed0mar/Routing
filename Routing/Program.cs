namespace Routing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            //builder.Services.AddControllers();

            var app = builder.Build();

            #region Routing Basics
            //Routing : A Core Commponent of ASP.NET Core
            //Routing : Is A part of framework that responsible for matching incoming HTTP requests to endpoints
            //Endpoints : its the final destination for the request to be processed

            /// http request [GET/Products]=====>Routing[will choose the endpoint to execute it] =====> Endpoint [minimal api,controller based api]


            //app.MapGet("/Products", () =>
            //{
            //    var products = new[]
            //    {
            //    new { Id = 4, Name = "Product 4",},
            //    new { Id = 5, Name = "Product 5",},
            //    new { Id = 6, Name = "Product 6",}
            //    };
            //    return Results.Ok(products);
            //});


            //This Mininmal API endpoint to get the endpoint Name

            //app.MapGet("/route-table", (IServiceProvider sp) =>
            //{
            //    //Get The Routing Table [all endpoint ]
            //    var endpoint = sp.GetRequiredService<EndpointDataSource>()
            //    .Endpoints.Select(ep => ep.DisplayName);
            //    return Results.Ok(endpoint);
            //});


            //app.MapControllers();
            #endregion


            #region Request Matching & Execution

            //if you will use [UseEndpoints] you should use [app.UseRouting();] with is 
            //or you can use top level routing 

            //top level routing 
            #region top level routing
            //app.MapGet("/products", () =>
            //  {
            //      var products = new[]
            //      {
            //        new { Id = 1, Name = "Product 1",},
            //        new { Id = 2, Name = "Product 2",},
            //        new { Id = 3, Name = "Product 3",}
            //      };
            //      return Results.Ok(products);
            //  });
            //app.MapControllers(); 
            #endregion

            #region Request Matching & Execution
            //app.UseRouting();


            //app.UseEndpoints(ep =>
            //{
            //    ep.MapControllers();
            //   var products = new[]
            //   {
            //        new { Id = 1, Name = "Product 1",},
            //        new { Id = 2, Name = "Product 2",},
            //        new { Id = 3, Name = "Product 3",}
            //    };
            //    Results.Ok(products);
            //}); 
            #endregion

            //app.MapControllers();

            #endregion


            #region UseRouting Order Matters

            #region Case 01
            //In This Case :
            ///I will Send http request [products minimal api] this request will
            ///1. web service will take this http request and convert to httpcontext 
            ///2. this httpcontext will move actoce middlewar one be one 
            ///3. after the httpcontext finshed the middleware will execute the endpoint [products]

            //the resule in the console
            /// this MW01 HTTP: GET /products
            // this MW02 HTTP: GET / products

            //*****this hpend without call [app.UseRouting() Middleware]
            //*****bec the modern (.NET 6.0+) ASP.NET Core Will Call it automatically
            //*****if we will use [app.UseRouting() Middleware] we should take care of the order 

            //Middleware 01
            //app.Use(async (context, next) =>
            //{
            //    var endpoint = context.GetEndpoint()?.DisplayName ?? "NV";
            //    Console.WriteLine($"this MW01 {endpoint}");
            //    await next();
            //});

            ////Middleware 02
            //app.Use(async (context, next) =>
            //{
            //    var endpoint = context.GetEndpoint()?.DisplayName ?? "NV";
            //    Console.WriteLine($"this MW02 {endpoint}");
            //    await next();
            //});

            ////minimal api
            //app.MapGet("/products", () =>
            //{
            //    var products = new[]
            //    {
            //    new { Id = 1, Name = "p01" },
            //    new { Id = 2, Name = "p02" },
            //    };
            //    return Results.Ok(products);
            //});

            #endregion

            #region Case 02

            //this will print this MW01 NV bec i called app.UseRouting(); after the this middleware
            //app.Use(async (context, next) =>
            //{
            //    var endpoint = context.GetEndpoint()?.DisplayName ?? "NV";
            //    Console.WriteLine($"this MW01 {endpoint}");
            //    await next();
            //});

            //app.UseRouting();

            //app.Use(async (context, next) =>
            //{
            //    var endpoint = context.GetEndpoint()?.DisplayName ?? "NV";
            //    Console.WriteLine($"this MW02 {endpoint}");
            //    await next();
            //});

            //app.Use(async (context, next) =>
            //{
            //    var endpoint = context.GetEndpoint()?.DisplayName ?? "NV";
            //    Console.WriteLine($"this MW03 {endpoint}");
            //    await next();
            //});

            //app.MapGet("/products", () =>
            //{
            //    var products = new[]
            //    {
            //    new { Id = 1, Name = "p01" },
            //    new { Id = 2, Name = "p02" },
            //    };
            //    return Results.Ok(products);
            //});



            #endregion

            #endregion

            #region Route Templates
            //Route Template : Is A Tokens within {....} in the route segment ["/Products/{id}/"]
            //define route parametars 

            //app.MapGet("/Products/{id}/", (int id ) =>
            //{
            //    return Results.Ok(id);
            //});

            //more than one route parametares can be defined in a route segment but must sperated by a [ literal value]
            //app.MapGet("/date/{year}-{month}-{day}", (int year, int month, int day) =>
            //    $"Date is {new DateOnly(year, month, day)}"
            //);

            //Defualt value 

            //app.MapGet("/{controller=Home}/{action=Index}/{id}", (string? controller) => controller);


            //Option Value 
            //app.MapGet("/users/{id?}", (int? id) => id is null ? "All Users" : $"User With Id : {id}");

            #endregion

            app.Run();
        }
    }
}
