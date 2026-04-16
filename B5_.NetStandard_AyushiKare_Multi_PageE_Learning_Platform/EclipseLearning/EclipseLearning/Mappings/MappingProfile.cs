 using AutoMapper;
   
  using EclipseLearning.DTOs;
   
  using EclipseLearning.Models;
   
  namespace EclipseLearning.Mappings
   
  {
   
  public class MappingProfile : Profile
   
  {
   
  public MappingProfile()
   
  {
   
  CreateMap<User, UserDto>();
   
  CreateMap<RegisterUserDto, User>();
   
  CreateMap<Course, CourseDto>()
   
  .ForMember(d => d.CreatorName, o => o.MapFrom(s => s.Creator != null
  ? s.Creator.FullName : ""))
   
  .ForMember(d => d.LessonCount, o => o.MapFrom(s => s.Lessons.Count));
   
  CreateMap<CreateCourseDto, Course>();
   
  CreateMap<Lesson, LessonDto>();
   
  CreateMap<CreateLessonDto, Lesson>();
   
  CreateMap<Quiz, QuizDto>()
   
  .ForMember(d => d.QuestionCount, o => o.MapFrom(s =>
  s.Questions.Count));
   
  CreateMap<CreateQuizDto, Quiz>();
   
  CreateMap<Question, QuestionDto>();
   
  CreateMap<CreateQuestionDto, Question>();
   
  CreateMap<QuizResult, ResultDto>()
   
  .ForMember(d => d.QuizTitle, o => o.MapFrom(s => s.Quiz != null ?
  s.Quiz.Title : ""))
   
  .ForMember(d => d.Percent, o => o.MapFrom(s => s.TotalQuestions > 0
  ? (int)Math.Round((double)s.Score / s.TotalQuestions * 100) : 0))
   
  .ForMember(d => d.Grade, o => o.MapFrom(s => s.TotalQuestions > 0 ?
  GetGrade((int)Math.Round((double)s.Score / s.TotalQuestions * 100)) :
  "N/A"));
   
  }
   
  private static string GetGrade(int pct) => pct >= 80 ? "A" : pct >=
  60 ? "B" : "C";
   
  }
   
  }
   
