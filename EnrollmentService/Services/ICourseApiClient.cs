using System;
using System.Threading.Tasks;
using EnrollmentService.Dtos;

namespace EnrollmentService.Services
{
    public interface ICourseApiClient
    {
        Task<CourseDto?> GetCourseByIdAsync(Guid courseId);
    }
}