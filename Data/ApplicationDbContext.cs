using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Rattibly.Models;

namespace Rattibly.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<StudySession> StudySessions { get; set; }
        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<AssignmentItem> Assignments { get; set; }

    }
}
