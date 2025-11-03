using StupidChat.API.Extensions;
using StupidChat.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddControllers();
builder.Services.AddSwaggerConfiguration();
builder.Services.AddCorsConfiguration();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(config =>
    {
        config.DocumentTitle = "StupidChat API Documentation";
        config.Path = "/swagger";
    });
}

app.MapControllers();

app.Run();
