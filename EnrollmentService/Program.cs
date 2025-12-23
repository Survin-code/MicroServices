using EnrollmentService.Data;
using EnrollmentService.Services;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using MassTransit;
using MassTransit.RabbitMqTransport;
using CourseService.Events;
using EnrollmentService.Consumers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<EnrollmentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EnrollmentDbConnection")));

builder.Services.AddScoped<IEnrollmentService, EnrollmentService.Services.EnrollmentService>();

builder.Services.AddHttpClient<ICourseApiClient, CourseApiClient>(client =>
{
    client.BaseAddress = new Uri("http://courseservice"); // Use Docker DNS for CourseService
});

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<CourseCreatedConsumer>(); // Register the consumer
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("rabbitmq://rabbitmq"); // Connect to RabbitMQ container
        // Configure a receive endpoint for CourseCreatedEvent
        cfg.ReceiveEndpoint("enrollment-service-course-created-event-queue", e =>
        {
            e.ConfigureConsumer<CourseCreatedConsumer>(context); // Link consumer to endpoint
        });
    });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
