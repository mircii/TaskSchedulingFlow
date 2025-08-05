using TaskScheduler.Grpc;
using Grpc.Net.ClientFactory;

var builder = WebApplication.CreateBuilder(args);

// Add REST controllers
builder.Services.AddControllers();

// Add Swagger / OpenAPI support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<TaskPublisher>(provider => 
    TaskPublisher.CreateAsync().GetAwaiter().GetResult());

// Add gRPC client to call SchedulerService
builder.Services.AddGrpcClient<TaskScheduler.Grpc.TaskScheduler.TaskSchedulerClient>(o =>
{
    o.Address = new Uri("http://localhost:5001");
});

// Add RabbitMQ publisher
// builder.Services.AddSingleton<RabbitMqPublisher>();

var app = builder.Build();

// Use Swagger in dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers(); // Enable REST endpoints

app.Run();
