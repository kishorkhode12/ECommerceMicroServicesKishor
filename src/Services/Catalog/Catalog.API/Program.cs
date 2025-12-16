using HealthChecks.NpgSql;

var builder = WebApplication.CreateBuilder(args);
//add services to the container
builder.Services.AddCarter();
builder.Services.AddMediatR(configure =>
{
    configure.RegisterServicesFromAssemblies(typeof(Program).Assembly);
});

builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("Database")!);
}).UseLightweightSessions();

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Database")!);
var app = builder.Build();
//configure the HTTP request pipeline
app.MapCarter();
app.Run();
