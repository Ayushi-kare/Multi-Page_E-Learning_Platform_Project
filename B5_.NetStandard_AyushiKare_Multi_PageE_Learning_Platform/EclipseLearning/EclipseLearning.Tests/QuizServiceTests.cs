using AutoMapper;
  using EclipseLearning.DTOs;
  using EclipseLearning.Mappings;
  using EclipseLearning.Models;
  using EclipseLearning.Repositories.Interfaces;
  using EclipseLearning.Services;
  using Moq;
  using Xunit;
   
  namespace EclipseLearning.Tests
  {
      // REQ 2: Quiz submission scoring  |  REQ 5: Exception handling
      public class QuizServiceTests
      {
          private readonly QuizService             _service;
          private readonly Mock<IQuizRepository>   _quizMock   = new();
          private readonly Mock<IResultRepository> _resultMock = new();
   
          public QuizServiceTests()
          {
              var cfg    = new MapperConfiguration(c => c.AddProfile<MappingProfile>());
              var mapper = cfg.CreateMapper();
              _service   = new QuizService(_quizMock.Object, _resultMock.Object, mapper);
          }
   
          // ── REQ 2: Scoring ───────────────────────────────────────
   
          [Fact]
          public async Task SubmitAsync_CalculatesScoreCorrectly()
          {
              // 3 questions, student answers 2 correctly
              var questions = new List<Question>
              {
                  new Question { QuestionId = 1, QuizId = 1, QuestionText = "Q1",
                      OptionA="A", OptionB="B", OptionC="C", OptionD="D", CorrectAnswer = "A" },
                  new Question { QuestionId = 2, QuizId = 1, QuestionText = "Q2",
                      OptionA="A", OptionB="B", OptionC="C", OptionD="D", CorrectAnswer = "B" },
                  new Question { QuestionId = 3, QuizId = 1, QuestionText = "Q3",
                      OptionA="A", OptionB="B", OptionC="C", OptionD="D", CorrectAnswer = "C" }
              };
              _quizMock.Setup(r => r.GetQuestionsAsync(1)).ReturnsAsync(questions);
              _resultMock.Setup(r => r.CreateAsync(It.IsAny<QuizResult>())).ReturnsAsync(new QuizResult());
   
              var dto = new QuizSubmitDto
              {
                  UserId  = 1,
                  Answers = new Dictionary<int, string> { { 1,"A" }, { 2,"B" }, { 3,"D" } }
                  // Q1 correct, Q2 correct, Q3 wrong → score = 2
              };
   
              var result = await _service.SubmitAsync(1, dto);
   
              Assert.Equal(2,   result.Score);
              Assert.Equal(3,   result.Total);
              Assert.Equal(67,  result.Percent);
              Assert.Equal("B", result.Grade);
          }
   
          [Fact]
          public async Task SubmitAsync_PerfectScore_ReturnsGradeA()
          {
              var questions = new List<Question>
              {
                  new Question { QuestionId = 1, CorrectAnswer = "A",
                      OptionA="A", OptionB="B", OptionC="C", OptionD="D" },
                  new Question { QuestionId = 2, CorrectAnswer = "B",
                      OptionA="A", OptionB="B", OptionC="C", OptionD="D" }
              };
              _quizMock.Setup(r => r.GetQuestionsAsync(2)).ReturnsAsync(questions);
              _resultMock.Setup(r => r.CreateAsync(It.IsAny<QuizResult>())).ReturnsAsync(new QuizResult());
   
              var dto = new QuizSubmitDto
              {
                  UserId  = 1,
                  Answers = new Dictionary<int, string> { { 1,"A" }, { 2,"B" } }
              };
   
              var result = await _service.SubmitAsync(2, dto);
   
              Assert.Equal("A",  result.Grade);
              Assert.Equal(100,  result.Percent);
          }
   
          // ── REQ 5: Exception handling ────────────────────────────
   
          [Fact]
          public async Task SubmitAsync_ThrowsException_ForInvalidQuiz()
          {
              // Quiz has no questions — should throw ArgumentException
              _quizMock.Setup(r => r.GetQuestionsAsync(999))
                       .ReturnsAsync(new List<Question>());
   
              var dto = new QuizSubmitDto
              {
                  UserId  = 1,
                  Answers = new Dictionary<int, string>()
              };
   
              await Assert.ThrowsAsync<ArgumentException>(
                  () => _service.SubmitAsync(999, dto));
          }
   
          [Fact]
          public async Task SubmitAsync_DoesNotSaveResult_WhenQuizInvalid()
          {
              // If quiz is invalid, nothing should be written to the database
              _quizMock.Setup(r => r.GetQuestionsAsync(888))
                       .ReturnsAsync(new List<Question>());
   
              var dto = new QuizSubmitDto { UserId = 1, Answers = new Dictionary<int, string>() };
   
              try { await _service.SubmitAsync(888, dto); } catch (ArgumentException) { }
   
              _resultMock.Verify(r => r.CreateAsync(It.IsAny<QuizResult>()), Times.Never);
          }
      }
  }
