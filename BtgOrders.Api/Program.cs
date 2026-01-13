using BtgOrders.Application.Abstractions;
using BtgOrders.Infrastructure.Messaging;
using BtgOrders.Infrastructure.Persistence.Mongo;
using MassTransit;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Mongo settings
var mongoSection = builder.Configuration.GetSection("Mongo");
var mongoSettings = mongoSection.Get<MongoSettings>() ?? new MongoSettings();
builder.Services.AddSingleton(mongoSettings);

builder.Services.AddSingleton<IMongoClient>(_ =>
    new MongoClient(mongoSettings.ConnectionString));

// Repo
builder.Services.AddScoped<IOrdersRepository, MongoOrdersRepository>();

// MassTransit + RabbitMQ
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<OrderCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitHost = builder.Configuration["Rabbit:Host"] ?? "rabbitmq";
        var rabbitUser = builder.Configuration["Rabbit:User"] ?? "guest";
        var rabbitPass = builder.Configuration["Rabbit:Pass"] ?? "guest";
        var queueName = builder.Configuration["Rabbit:Queue"] ?? "orders.created";

        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPass);
        });

        cfg.ReceiveEndpoint(queueName, e =>
        {
            cfg.UseDelayedRedelivery(r => r.Intervals(
                TimeSpan.FromSeconds(5),
                TimeSpan.FromSeconds(10),
                TimeSpan.FromSeconds(20)));

            cfg.UseMessageRetry(r => r.Intervals(
                TimeSpan.FromSeconds(2),
                TimeSpan.FromSeconds(5),
                TimeSpan.FromSeconds(10)));

            // IMPORTANT: limpa configurações herdadas e força JSON cru
            e.ClearSerialization();

            // aceita JSON cru
            e.UseRawJsonSerializer();

            // opcional: se quiser também aceitar o envelope massTransit em outros casos
            // e.UseRawJsonDeserializer();  // (não precisa agora)

            e.ConfigureConsumer<OrderCreatedConsumer>(context);
        });

    });
});

// Health básico (API limpa)
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
