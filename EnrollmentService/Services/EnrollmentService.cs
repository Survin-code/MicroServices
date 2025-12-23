using EnrollmentService.Data;
using EnrollmentService.Dtos;
using EnrollmentService.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EnrollmentService.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly EnrollmentDbContext _context;
        private readonly ICourseApiClient _courseApiClient;

        public EnrollmentService(EnrollmentDbContext context, ICourseApiClient courseApiClient)
        {
            _context = context;
            _courseApiClient = courseApiClient;
        }

        public async Task<Enrollment> CreateEnrollmentAsync(CreateEnrollmentDto enrollmentDto)
        {
            // Validate if the course exists
            var course = await _courseApiClient.GetCourseByIdAsync(enrollmentDto.CourseId);
            if (course == null)
            {
                throw new ArgumentException($"Course with ID {enrollmentDto.CourseId} not found.");
            }

            var enrollment = new Enrollment
            {
                Id = Guid.NewGuid(),
                UserId = enrollmentDto.UserId,
                CourseId = enrollmentDto.CourseId,
                EnrollmentDate = DateTime.UtcNow
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByUserIdAsync(Guid userId)
        {
            return await _context.Enrollments
                                     .Where(e => e.UserId == userId)
                                     .ToListAsync();
        }
    }
}
