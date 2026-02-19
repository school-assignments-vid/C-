using GameApi.Controller;

var builder = WebApplication.CreateBuilder(args);

var url = "http://localhost:5212";
if (!string.IsNullOrEmpty(url))
{
    builder.WebHost.UseUrls(url);
}


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<GameApi.Repositories.IUserRepository,
GameApi.Repositories.UserRepository>();
builder.Services.AddScoped<GameApi.Services.UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapUserEndpoints(); 

app.Run();