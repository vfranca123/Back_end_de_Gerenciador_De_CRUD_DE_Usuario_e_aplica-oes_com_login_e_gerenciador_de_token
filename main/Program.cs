using Api.Config;
using Api.service.CRUDs;
using Api.Service;
using Api.Service.CRUDs;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<ConfigDb>();
builder.Services.AddSingleton<UserCrudService>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<ApplicationService>();



// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
