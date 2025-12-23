using EnrollmentService.Dtos;
using EnrollmentService.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EnrollmentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEnrollment(CreateEnrollmentDto enrollmentDto)
        {
            var enrollment = await _enrollmentService.CreateEnrollmentAsync(enrollmentDto);
            return Ok(enrollment);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetEnrollmentsForUser(Guid userId)
        {
            var enrollments = await _enrollmentService.GetEnrollmentsByUserIdAsync(userId);
            return Ok(enrollments);
        }
    }
}
