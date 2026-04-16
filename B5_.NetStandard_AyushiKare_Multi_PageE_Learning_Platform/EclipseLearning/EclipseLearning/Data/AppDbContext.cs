using EclipseLearning.Models;
   
  using Microsoft.EntityFrameworkCore;
   
  namespace EclipseLearning.Data
   
  {
   
  public class AppDbContext : DbContext
   
  {
   
  public AppDbContext(DbContextOptions<AppDbContext> options) :
  base(options) { }
   
  public DbSet<User> Users { get; set; }
   
  public DbSet<Course> Courses { get; set; }
   
  public DbSet<Lesson> Lessons { get; set; }
   
  public DbSet<Quiz> Quizzes { get; set; }
   
  public DbSet<Question> Questions { get; set; }
   
  public DbSet<QuizResult> Results { get; set; }
   
  protected override void OnModelCreating(ModelBuilder modelBuilder)
   
  {
   
  // Unique email
   
  modelBuilder.Entity<User>()
   
  .HasIndex(u => u.Email)
   
  .IsUnique();
   
  // User -> Courses
   
  modelBuilder.Entity<Course>()
   
  .HasOne(c => c.Creator)
   
  .WithMany(u => u.Courses)
   
  .HasForeignKey(c => c.CreatedBy)
   
  .OnDelete(DeleteBehavior.Restrict);
   
  // Course -> Lessons
   
  modelBuilder.Entity<Lesson>()
   
  .HasOne(l => l.Course)
   
  .WithMany(c => c.Lessons)
   
  .HasForeignKey(l => l.CourseId)
   
  .OnDelete(DeleteBehavior.Cascade);
   
  // Course -> Quizzes
   
  modelBuilder.Entity<Quiz>()
   
  .HasOne(q => q.Course)
   
  .WithMany(c => c.Quizzes)
   
  .HasForeignKey(q => q.CourseId)
   
  .OnDelete(DeleteBehavior.Cascade);
   
  // Quiz -> Questions
   
  modelBuilder.Entity<Question>()
   
  .HasOne(q => q.Quiz)
   
  .WithMany(qz => qz.Questions)
   
  .HasForeignKey(q => q.QuizId)
   
  .OnDelete(DeleteBehavior.Cascade);
   
  // User -> Results
   
  modelBuilder.Entity<QuizResult>()
   
  .HasOne(r => r.User)
   
  .WithMany(u => u.Results)
   
  .HasForeignKey(r => r.UserId)
   
  .OnDelete(DeleteBehavior.Restrict);
   
  modelBuilder.Entity<QuizResult>()
   
  .HasOne(r => r.Quiz)
   
  .WithMany()
   
  .HasForeignKey(r => r.QuizId)
   
  .OnDelete(DeleteBehavior.Cascade);
   
  }
   
  }
   
  }
