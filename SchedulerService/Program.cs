
using TaskScheduler.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddSingleton<InMemoryTaskStore>();
builder.Services.AddSingleton<TaskSchedulerConsumer>();
builder.Services.AddHostedService(provider => provider.GetRequiredService<TaskSchedulerConsumer>());

var app = builder.Build();

app.MapGrpcService<TaskSchedulerService>();
app.Run();