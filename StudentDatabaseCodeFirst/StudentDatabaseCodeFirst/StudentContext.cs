using System.Data.Entity;

namespace StudentDatabaseCodeFirst
{
    public class StudentContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
    }
}