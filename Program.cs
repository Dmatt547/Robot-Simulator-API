// This is the main program for the robot controller API.
// It is responsible for starting the API and listening for requests.   
//############################################################################################
//https://youtu.be/0D-qYthVxsA
//############################################################################################

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System.Reflection;
using robot_controller_api.Persistence;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace RobotControllerAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<IMapDataAccess, MapRepository>();
            builder.Services.AddScoped<IRobotCommandDataAccess, RobotCommandRepository>();
            builder.Services.AddScoped<IUserDataAccess, UserDataAccess>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Robot Controller API",
                    Description = "New backend service that provides resources for the Moon robot simulator.\n\nContact: s223377562@deakin.edu.au",
                    Contact = new OpenApiContact
                    {
                        Name = "Daniel Mattioli",
                        Url = new Uri("https://www.deakin.edu.au")
                    }
                });

                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

                options.AddSecurityDefinition("basic", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "basic",
                    In = ParameterLocation.Header,
                    Description = "Basic Authentication header"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "basic"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            builder.Services.AddAuthentication("BasicAuthentication")
                .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);
            
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireClaim(ClaimTypes.Role, "Admin"));
                options.AddPolicy("UserOnly", policy =>
                    policy.RequireRole("user"));
                options.AddPolicy("RobotDescriptionOnly", policy =>
                    policy.RequireAssertion(context =>
                        context.User.HasClaim(c => c.Type == "description" && c.Value.Contains("robot", StringComparison.OrdinalIgnoreCase))
                    ));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(setup =>
                {
                    setup.InjectStylesheet("/styles/theme-newspaper.css");
                    setup.InjectStylesheet("/styles/robot.css");
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.UseStaticFiles();

            app.Run();
        }
    }
}