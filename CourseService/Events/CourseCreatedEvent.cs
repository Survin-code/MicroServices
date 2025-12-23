using System;

namespace CourseService.Events
{
    public record CourseCreatedEvent
    {
        public Guid CourseId { get; init; }
        public string Title { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}