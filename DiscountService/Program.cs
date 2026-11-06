using DiscountService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<DiscountEngineService>();

app.MapGet("/", () => "Discount Service is running. Use a gRPC client to call it.");

app.Run();