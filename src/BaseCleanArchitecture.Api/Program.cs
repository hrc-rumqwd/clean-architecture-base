using Asp.Versioning;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApiVersioning(cfg =>
{
    cfg.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    cfg.ApiVersionReader = ApiVersionReader.Combine(
        new HeaderApiVersionReader(),
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader()
    );
    cfg.AssumeDefaultVersionWhenUnspecified = true;
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.MapScalarApiReference();    // Access scalar document at /scalar/v1
}
app.MapScalarApiReference();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
