using System.Threading.Tasks;
using CourseService.Events;
using MassTransit;
using Microsoft.Extensions.Logging; // For logging purposes

namespace EnrollmentService.Consumers
{
    public class CourseCreatedConsumer : IConsumer<CourseCreatedEvent>
    {
        private readonly ILogger<CourseCreatedConsumer> _logger;

        public CourseCreatedConsumer(ILogger<CourseCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<CourseCreatedEvent> context)
        {
            _logger.LogInformation($"CourseCreatedEvent received: CourseId = {context.Message.CourseId}, Title = {context.Message.Title}, CreatedAt = {context.Message.CreatedAt}");

            // Here you would add your business logic to react to the event.
            // For example, update a local cache, log to a database, etc.

            return Task.CompletedTask;
        }
    }
}