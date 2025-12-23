using EnrollmentService.Dtos;
using EnrollmentService.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EnrollmentService.Services
{
    public interface IEnrollmentService
    {
        Task<Enrollment> CreateEnrollmentAsync(CreateEnrollmentDto enrollmentDto);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByUserIdAsync(Guid userId);
    }
}
