using MesureDisciplinaire.Autorization;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Hubs;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Configuration;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;


var builder = WebApplication.CreateBuilder(args);



// inject IWebHostEnvironment
builder.Services.AddControllersWithViews();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// it's kind of mapping and linking configured settings in "AppSettings.json" and dependency injection
builder.Services.Configure<JwtToken>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddDbContext<DataDbContext>( option =>
    option.UseSqlServer( builder.Configuration.GetConnectionString("AppConnectionString"))
);
// inject service of Authentication
builder.Services.AddScoped<IAuthService, AuthService>();
//inject service of User
builder.Services.AddScoped<IUserService, UserService>();
//inject service of Employee 
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
//inject service of statistics 
builder.Services.AddScoped<IStatisticsService, StatisticsService>();

// inject service of handling jwtToken
builder.Services.AddScoped<IJwtService, JwtService>();
// inject Notification email 
builder.Services.AddScoped<INotificationService, NotificationService>();
//inject request sanction service 
builder.Services.AddScoped<ISanctionRequestService, SanctionRequestService>();

// inject timer
builder.Services.AddSingleton<TimerManager>();
// add Automapper
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddControllers().AddJsonOptions(
    options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles );
//** serialization 
/*builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
    });
*/

// Configure background service for tracking request:
builder.Services.AddHostedService<RequestTrackerService>();



// include signalR for realtime communication 
builder.Services.AddSignalR();


// configure authentication schemes for all app 
// setting up in details who has the right to access the APIs 
builder.Services.AddAuthentication( option =>
    {
        option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }).AddJwtBearer( opt =>
    {
        opt.RequireHttpsMetadata = true;
        opt.SaveToken = false;
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true, 
            ValidateIssuer = true , // validate the provider service
            ValidateAudience = true , // validate who gonna use the service
            ValidateLifetime = true , // validate duration of tokens valiadation 
            // map data from configuration "appSettings.json"
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))

        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("admin", policy => policy.RequireRole("admin"));
});
builder.Services.AddControllers().AddNewtonsoftJson();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseCors(options =>
    options.WithOrigins("http://localhost:4200")
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials());

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.MapHub<NotificationHub>("/notification");



app.Run();
