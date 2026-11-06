using DiscountService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpcClient<DiscountEngine.DiscountEngineClient>(
    options =>
    {
        options.Address = new Uri(
            builder.Configuration["Services:DiscountService"]!);
    });

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();