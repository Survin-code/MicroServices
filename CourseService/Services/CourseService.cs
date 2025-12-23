using CourseService.Data;
using CourseService.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MassTransit;
using CourseService.Events;

namespace CourseService.Services
{
    public class CourseService : ICourseService
    {
        private readonly CourseDbContext _context;
        private readonly IPublishEndpoint _publishEndpoint;

        public CourseService(CourseDbContext context, IPublishEndpoint publishEndpoint)
        {
            _context = context;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            // Publish CourseCreatedEvent
            await _publishEndpoint.Publish(new CourseCreatedEvent
            {
                CourseId = course.Id,
                Title = course.Title,
                CreatedAt = DateTime.UtcNow
            });

            return course;
        }

        public async Task DeleteCourseAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        public async Task<Course> GetCourseByIdAsync(Guid id)
        {
            return await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateCourseAsync(Course course)
        {
            _context.Entry(course).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
