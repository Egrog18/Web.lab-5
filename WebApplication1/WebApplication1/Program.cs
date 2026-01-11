using WebApi.Repositories;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<ICarEventPublisher, RabbitMqCarEventPublisher>();
builder.Services.AddSingleton<ICarRepository>(sp =>
{
    var db = sp.GetRequiredService<DatabaseService>();
    var publisher = sp.GetRequiredService<ICarEventPublisher>();
    return new CarEventsRepositoryDecorator(db, publisher);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
