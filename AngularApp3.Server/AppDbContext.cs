using AngularApp3.Server.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace AngularApp3.Server
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Teacher>()
                .HasOne(e => e.Class)
                .WithOne(e => e.Tutor)
                .HasForeignKey<Class>(e => e.TutorId)
                .IsRequired(false);

            modelBuilder.Entity<Grade>()
            .Property(f => f.Id)
            .ValueGeneratedOnAdd();

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Recipient)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Schedule>()
              .HasMany(s => s.Lessons) 
              .WithOne(l => l.Schedule) 
              .HasForeignKey(l => l.ScheduleId); 

            modelBuilder.Entity<Lesson>();
            modelBuilder.Entity<Teacher>();
            modelBuilder.Entity<Subject>();
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Class)
                .WithOne(s => s.Schedule)
                .HasForeignKey<Class>(s => s.ScheduleId)
                .IsRequired();
            modelBuilder.Entity<User>()
                .HasOne(u => u.Student)
                .WithOne(u => u.User)
                .HasForeignKey<Student>(u => u.UserId);
            modelBuilder.Entity<User>()
                .HasOne(u=>u.Teacher)
                .WithOne(u=>u.User)
                .HasForeignKey<Teacher>(u=>u.UserId);
            modelBuilder.Entity<Teacher>()
                .HasMany(t => t.Subjects)
                .WithOne(t=>t.Teacher)
                .HasForeignKey(t => t.TeacherId);
            modelBuilder.Entity<Class>()
                .HasMany(c => c.Students)
                .WithOne(c => c.Class)
                .HasForeignKey(c => c.ClassId);
            modelBuilder.Entity<Student>()
                .HasMany(s=>s.Grades)
                .WithOne(s=>s.Student)
                .HasForeignKey(s=>s.StudentId);
            modelBuilder.Entity<Subject>()
                .HasMany(s => s.Grades)
                .WithOne(s => s.Subject)
                .HasForeignKey(s => s.SubjectId);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Attendances)
                .WithOne(a => a.Student)
                .HasForeignKey(a => a.StudentId)
                .IsRequired();
            modelBuilder.Entity<Subject>()
                .HasMany(s => s.Attendances)
                .WithOne(a => a.Subject)
                .HasForeignKey(a => a.SubjectId)
                .IsRequired();

        }
    }
}
