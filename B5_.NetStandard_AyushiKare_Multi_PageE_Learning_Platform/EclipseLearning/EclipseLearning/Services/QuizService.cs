using AutoMapper;
using EclipseLearning.DTOs;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using EclipseLearning.Services.Interfaces;

namespace EclipseLearning.Services
{
    public class QuizService : IQuizService
    {
        private readonly IQuizRepository _quizRepo;
        private readonly IResultRepository _resultRepo;
        private readonly IMapper _mapper;

        public QuizService(IQuizRepository quizRepo, IResultRepository resultRepo, IMapper mapper)
        {
            _quizRepo = quizRepo;
            _resultRepo = resultRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<QuizDto>> GetByCourseAsync(int courseId)
        {
            var quizzes = await _quizRepo.GetByCourseAsync(courseId);
            return _mapper.Map<IEnumerable<QuizDto>>(quizzes);
        }

        public async Task<QuizDto> CreateAsync(CreateQuizDto dto)
        {
            var quiz = _mapper.Map<Quiz>(dto);
            var created = await _quizRepo.CreateAsync(quiz);
            return _mapper.Map<QuizDto>(created);
        }

        public async Task<IEnumerable<QuestionDto>> GetQuestionsAsync(int quizId)
        {
            var questions = await _quizRepo.GetQuestionsAsync(quizId);
            return _mapper.Map<IEnumerable<QuestionDto>>(questions);
        }

        public async Task<QuestionDto> AddQuestionAsync(CreateQuestionDto dto)
        {
            var question = _mapper.Map<Question>(dto);
            var created = await _quizRepo.AddQuestionAsync(question);
            return _mapper.Map<QuestionDto>(created);
        }

        public async Task<QuizResultDto> SubmitAsync(int quizId, QuizSubmitDto dto)
        {
            var questions = (await _quizRepo.GetQuestionsAsync(quizId)).ToList();

            if (!questions.Any())
                throw new ArgumentException("Quiz not found or has no questions.");

            int score = questions.Count(q =>
                dto.Answers.TryGetValue(q.QuestionId, out var ans) &&
                ans.Equals(q.CorrectAnswer, StringComparison.OrdinalIgnoreCase)
            );

            int pct = (int)Math.Round((double)score / questions.Count * 100);
            string grade = pct >= 80 ? "A" : pct >= 60 ? "B" : "C";

            await _resultRepo.CreateAsync(new QuizResult
            {
                UserId = dto.UserId,
                QuizId = quizId,
                Score = score,
                TotalQuestions = questions.Count,
                AttemptDate = DateTime.UtcNow
            });

            return new QuizResultDto
            {
                Score = score,
                Total = questions.Count,
                Percent = pct,
                Grade = grade
            };
        }
    }
}