using System.Text.Json;
using System.Text.Json.Serialization;
using Fiap.FinancialManagement.Api.Endpoints;
using Fiap.FinancialManagement.Api.GraphQL;
using Fiap.FinancialManagement.Api.Grpc;
using Fiap.FinancialManagement.Api.Middlewares;
using Fiap.FinancialManagement.Api.Services;
using Fiap.FinancialManagement.Api.Swagger;
using Fiap.FinancialManagement.Application.DependencyInjection;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Infrastructure.DependencyInjection;
using Fiap.FinancialManagement.Infrastructure.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(configuration => configuration.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddControllers()
    .AddJsonOptions(options => ConfigureJson(options.JsonSerializerOptions));

builder.Services.ConfigureHttpJsonOptions(options => ConfigureJson(options.SerializerOptions));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSwagger();

builder.Services.AddGrpc(options => options.Interceptors.Add<GrpcExceptionInterceptor>());

builder.Services.AddGraphQLServer()
    .AddAuthorization()
    .AddQueryType<Query>()
    .AddApplicationService<ILogger<GraphQLErrorFilter>>()
    .AddErrorFilter<GraphQLErrorFilter>();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeDatabaseAsync();

    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Financial Management API v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapAuthEndpoints();
app.MapReportEndpoints();
app.MapGrpcService<FinancialSummaryService>();
app.MapGraphQL();
app.MapHealthChecks("/health");

app.Run();

static void ConfigureJson(JsonSerializerOptions options)
{
    options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.WriteIndented = true;
    options.Converters.Add(new JsonStringEnumConverter());
}
