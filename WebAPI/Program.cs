using System.Text.Json.Serialization;
using Application.Common;
using Application.Interfaces;
using Application.Services;
using FluentValidation;
using Infrastructure;
using Infrastructure.Repositories;
using WebAPI.Extensions;
using WebAPI.Filters;
using WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(o => o.Filters.Add<ValidationFilter>())
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .AddApiResponseForInvalidModel();

builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerWithJwt();
builder.Services.AddValidatorsFromAssemblyContaining(typeof(GenericResponse<>));
builder.Services.AddMemoryCache();
builder.Services.AddFrontendCors(builder.Configuration);

builder.Services.AddAuthModule();
builder.Services.AddStudentModule();
builder.Services.AddCourseModule();
builder.Services.AddGroupModule();
builder.Services.AddMentorModule();
builder.Services.AddStudentGroupModule();


var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    await app.MigrateAndSeedAsync();
}

app.UseRouting();
app.UseCors(CorsPolicies.Frontend);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
