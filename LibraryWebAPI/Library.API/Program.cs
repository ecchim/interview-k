using Library.API.EndPoints;
using Library.Application.Services;
using Library.Infrastructure.DataAccess;

var builder = WebApplication.CreateBuilder(args);

var xmlPath = builder.Configuration["Library:XmlFilePath"];

if (string.IsNullOrEmpty(xmlPath))
    throw new InvalidOperationException("Missing configuration: 'Library:XmlFilePath' must be set in appsettings.json.");

var allowedOrigin = builder.Configuration["AllowedOrigin"];
if (string.IsNullOrEmpty(allowedOrigin))
    throw new InvalidOperationException("Missing configuration: 'AllowedOrigin' must be set in appsettings.json.");

builder.Services.AddSingleton<ILibraryDataProvider>(_ => new LibraryXmlDataProvider(xmlPath));
builder.Services.AddSingleton<LibraryEvaluationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy
                .WithOrigins(allowedOrigin)
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


var app = builder.Build();



app.UseCors("AllowAngular");

app.UseSwagger();
app.UseSwaggerUI();

var api = app.MapGroup("/api");
api.MapLibraryEndpoints();
app.Run();
