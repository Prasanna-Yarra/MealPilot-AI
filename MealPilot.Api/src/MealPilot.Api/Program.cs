using MealPilot.Api.Extensions;
using MealPilot.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMealPilotServices(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MealPilot API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors(ServiceCollectionExtensions.CorsPolicyName);

app.UseAuthorization();

app.MapControllers();

app.Run();
