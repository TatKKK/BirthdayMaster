using System.Reflection;
using BirthdayMaster.API.Middleware;
using BirthdayMaster.API.Models;
using BirthdayMaster.API.Serialization;
using BirthdayMaster.Application;
using BirthdayMaster.Infrastructure;
using BirthdayMaster.Infrastructure.Data;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var raw = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => string.IsNullOrEmpty(kvp.Key) ? "_" : kvp.Key,
                    kvp => kvp.Value!.Errors
                        .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage)
                        .ToArray());
            var details = ErrorDetailNormalizer.Normalize(raw);
            var body = new ApiErrorResponse
            {
                Error = "ValidationError",
                Message = "One or more validation errors occurred.",
                Details = details
            };
            return new BadRequestObjectResult(body);
        };
    })
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        o.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Birthday Master API",
        Version = "v1",
        Description =
            "MVP REST API for birthdays, gift ideas, and reminders. JSON uses camelCase for Angular clients."
    });
    var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xml);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

    c.CustomOperationIds(d =>
    {
        d.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller);
        d.ActionDescriptor.RouteValues.TryGetValue("action", out var action);
        return $"{controller}_{action}";
    });

    c.OrderActionsBy(d =>
    {
        d.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller);
        return $"{controller}_{d.RelativePath}";
    });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Birthday Master v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "Birthday Master — API";
    c.DisplayRequestDuration();
});

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.SeedAsync(db);
}

app.Run();
