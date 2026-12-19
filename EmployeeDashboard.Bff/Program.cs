using EmployeeDashboard.Bff.DataLoaders;
using EmployeeDashboard.Bff.GraphQL.Employees;
using EmployeeDashboard.Bff.GraphQL.Tasks;
using EmployeeDashboard.Bff.GraphQL.Teams;
using EmployeeDashboard.Bff.Services;

var builder = WebApplication.CreateBuilder(args);

var apiBaseUrl = new Uri(builder.Configuration["DownstreamApi:BaseUrl"] ?? "https://localhost:7001/");

builder.Services.AddHttpClient<IEmployeeApiClient, EmployeeApiClient>(c => c.BaseAddress = apiBaseUrl);
builder.Services.AddHttpClient<ITeamApiClient, TeamApiClient>(c => c.BaseAddress = apiBaseUrl);
builder.Services.AddHttpClient<IEmployeeMetricsApiClient, EmployeeMetricsApiClient>(c => c.BaseAddress = apiBaseUrl);
builder.Services.AddHttpClient<ITaskApiClient, TaskApiClient>(c => c.BaseAddress = apiBaseUrl);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services
    .AddGraphQLServer()
    .AddQueryType(d => d.Name("Query"))
    .AddMutationType(d => d.Name("Mutation"))
    .AddTypeExtension<EmployeeQueries>()
    .AddTypeExtension<EmployeeMutations>()
    .AddTypeExtension<EmployeeResolvers>()
    .AddTypeExtension<TeamQueries>()
    .AddTypeExtension<TeamMutations>()
    .AddTypeExtension<TeamResolvers>()
    .AddTypeExtension<TaskMutations>()
    .AddDataLoader<TeamByTeamIdDataLoader>()
    .AddDataLoader<EmployeeMetricsByEmployeeIdDataLoader>()
    .AddDataLoader<TasksByEmployeeIdDataLoader>();

var app = builder.Build();

app.UseCors();
app.MapGraphQL();

app.Run("https://localhost:7000");
