using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Data;
using OnlineStoreApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();


builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
       
        options.AssumeDefaultVersionWhenUnspecified = false;
       
        options.ReportApiVersions = true;
        options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";     
        options.SubstituteApiVersionInUrl = false;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithJwt();

builder.Services.AddDbContext<OnlineStoreApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddApplicationServices();


builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAppAuthorization();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddLoginRateLimiting(builder.Configuration);

var app = builder.Build();

await DbInitializer.InitializeAsync(app.Services, app.Configuration);

app.UseSwagger();
app.UseSwaggerUI(options =>
{
   
    options.SwaggerEndpoint($"/swagger/{SwaggerExtensions.DocumentName}/swagger.json", "Online Store API (1.0 + 2.0)");
    options.DisplayRequestDuration();
});


app.UseRouting();
app.UseCors(CorsPolicies.Frontend);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
