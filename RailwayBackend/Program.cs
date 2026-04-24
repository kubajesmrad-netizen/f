using SMGBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string railwayDb = Environment.GetEnvironmentVariable("MYSQL_URL") 
                   ?? "Server=nozomi.proxy.rlwy.net;Port=56409;Database=railway;Uid=root;Pwd=bbSVLFPPgVtbNqwYYlrSUWqxcrlKmHBr;";

builder.Services.AddSingleton(new DatabaseService(railwayDb));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
