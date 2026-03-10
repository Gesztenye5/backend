using GameStore.Data;
using GameStore.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("Hotel");
builder.Services.AddDbContext<BalneoContext>(options =>
    options.UseMySql(connString, ServerVersion.AutoDetect(connString)));
var app = builder.Build();

app.MapFoglalasokEndpoints(); 
app.MapFoglaloi_adatokEndpoints();
app.MapSzobaEndpoints();

await app.MigrateDB();

app.Run();
