using System;
using System.Linq;
using System.Text;
using System.Text.Json;
using ExoApi.Data;
using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ExoApi
{
    public class Startup
    {
        private readonly IConfiguration configuracao;

        public Startup(IConfiguration configuracao) => this.configuracao = configuracao;

        public void ConfigureServices(IServiceCollection services)
        {
            var textoChave = configuracao["Jwt:Chave"] ?? "";
            if (Encoding.UTF8.GetByteCount(textoChave) < 32)
                throw new InvalidOperationException("Configure Jwt:Chave com pelo menos 32 bytes.");

            var conexao = configuracao.GetConnectionString("ExoApi");
            if (string.IsNullOrWhiteSpace(conexao))
                throw new InvalidOperationException("Configure ConnectionStrings:ExoApi.");

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(textoChave));
            services.AddSingleton(new SigningCredentials(chave, SecurityAlgorithms.HmacSha256));
            services.AddDbContext<ExoDb>(options => options.UseSqlServer(conexao));
            services.AddScoped<ProjetoService>();
            services.AddScoped<AuthService>();
            services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.IncludeErrorDetails = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = chave,
                        ValidateIssuer = true,
                        ValidIssuer = "ExoApi",
                        ValidateAudience = true,
                        ValidAudience = "ExoApi",
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        RoleClaimType = "perfil"
                    };
                });

            services.AddAuthorization();
            services.AddControllers();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "ExoApi", Version = "v1", Description = "API de gerenciamento de projetos." });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Cole o accessToken retornado no login."
                });
                options.OperationFilter<AutorizacaoSwagger>();
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment ambiente)
        {
            app.UseExceptionHandler(handler => handler.Run(async contexto =>
            {
                var erro = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;
                var conflito = erro is DbUpdateConcurrencyException;
                var status = conflito ? 409 : 500;
                contexto.Response.StatusCode = status;
                contexto.Response.ContentType = "application/problem+json";
                var problema = new ProblemDetails
                {
                    Status = status,
                    Title = conflito ? "O projeto mudou durante a operação." : "Erro interno ao processar a solicitação."
                };
                await JsonSerializer.SerializeAsync(contexto.Response.Body, problema,
                    new JsonSerializerOptions(JsonSerializerDefaults.Web), contexto.RequestAborted);
            }));

            app.UseHttpsRedirection();
            if (ambiente.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "ExoApi v1"));
            }
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }
    }

    public class AutorizacaoSwagger : IOperationFilter
    {
        public void Apply(OpenApiOperation operacao, OperationFilterContext contexto)
        {
            var protegida = contexto.ApiDescription.ActionDescriptor.EndpointMetadata.OfType<AuthorizeAttribute>().Any();
            if (!protegida)
                return;

            var esquema = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            };
            operacao.Security.Add(new OpenApiSecurityRequirement { [esquema] = Array.Empty<string>() });
        }
    }
}
