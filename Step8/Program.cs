using Step8.Interfaces;
using Step8.Middleware;
using Step8.Services;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<IAuthenticationCookieService, AuthenticationCookieService>();
builder.Services.AddScoped<IAuthenticationJWTService , AuthenticationJWTService>();

// Discover API endpoint information.
builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddAuthentication().AddCookie();
builder.Services.AddAuthentication().AddJwtBearer();

// Register Swagger document generation services.
builder.Services.AddSwaggerGen();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapOpenApi();
//app.Use((HttpContext context, RequestDelegate next) =>
//{
//    //var user = context.User;
//    //string userName = context.Request.Headers["UserName"];
//    //if(userName == "Madan")
//    //{
//    //     var isAuthenticationBefore = context.User.Identity.IsAuthenticated;
//    //    //WE need to prepare the Identity
//    //    //Claims = userinfo
//    //    var claims = new List<Claim>()
//    //    {
//    //        new Claim(ClaimTypes.Name , "Madan"),
//    //        new Claim(ClaimTypes.HomePhone , "72041850##"),
//    //        new Claim(ClaimTypes.Email , "madan@gmail.com"),
//    //        new Claim(ClaimTypes.Country , "India")
//    //    };
//    //    var identity = new ClaimsIdentity(claims , "CustomAuthentication");
//    //    context.User = new ClaimsPrincipal(identity);

//    //    var isAuthenticationAfter = context.User.Identity.IsAuthenticated;
//    //}
//    //return next(context);
//});
 

// Enable Swagger JSON document generation.
app.UseSwagger();

// Enable Swagger UI to view and test APIs.
app.UseSwaggerUI();

app.UseHttpsRedirection();


//if
//if user is having the valid cookie i mean isauthetinatoin is true
app.UseAuthentication();   // isauthenticated = true


//else
//isauthenticated = false
//no need to again trigger this middleware.
//if the user isauthenticated no need to again trigger middleware
//app.UseWhen(
//    (context) => context.User.Identity?.IsAuthenticated != true, 
//    app => { 
//        app.UseMiddleware<CustomAutenticationMiddleware>(); 
//    });

app.UseWhen(
    (context) => context.User.Identity?.IsAuthenticated != true,
    app =>
    {
        app.UseMiddleware<CustomAutenticationJWTMiddleware>();
    });



//app.UseMiddleware<CustomAutenticationMiddleware>();



app.MapControllers();

app.Run();
