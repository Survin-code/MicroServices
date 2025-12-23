using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using EnrollmentService.Dtos;

namespace EnrollmentService.Services
{
    public class CourseApiClient : ICourseApiClient
    {
        private readonly HttpClient _httpClient;

        public CourseApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CourseDto?> GetCourseByIdAsync(Guid courseId)
        {
            var response = await _httpClient.GetAsync($"/api/Courses/{courseId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<CourseDto>();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            else
            {
                // Log error or throw a more specific exception
                response.EnsureSuccessStatusCode(); // Throws for non-success status codes
                return null; // Should not be reached
            }
        }
    }
}