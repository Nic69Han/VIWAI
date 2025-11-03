using QCSupervisor.Api.Hubs;
using QCSupervisor.Application.Interfaces;
using QCSupervisor.Application.Services;
using QCSupervisor.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Dependency Injection ---
// Register application services
builder.Services.AddSingleton<IImageAcquisition, CameraSimulator>();
builder.Services.AddScoped<IImageProcessor, DummyImageProcessor>();
builder.Services.AddScoped<IDecisionEngine, ThresholdDecisionEngine>();

// Register the main inspection service as a hosted service
builder.Services.AddHostedService<InspectionService>();

// --- Add services to the container ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

// --- Configure CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


var app = builder.Build();

// --- Configure the HTTP request pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll"); // Enable CORS
app.UseAuthorization();

app.MapControllers();
app.MapHub<KpiHub>("/kpihub"); // Map the SignalR hub

app.Run();
