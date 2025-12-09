using MedClinic_gRPCService.Services;
using MedClinic.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

builder.Services.AddDbContext<MedClinicContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MedClinicContext")));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<PatientGrpcService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
