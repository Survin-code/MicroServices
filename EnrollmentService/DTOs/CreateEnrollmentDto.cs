namespace EnrollmentService.Dtos
{
    public class CreateEnrollmentDto
    {
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
    }
}
