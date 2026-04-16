 using EclipseLearning.Controllers;
  using EclipseLearning.DTOs;
  using EclipseLearning.Services.Interfaces;
  using Microsoft.AspNetCore.Mvc;
  using Moq;
  using Xunit;
   
  namespace EclipseLearning.Tests
  {
      // REQ 4: API response — status code + data
      public class ResultsControllerTests
      {
          private readonly Mock<IResultService> _svcMock   = new();
          private readonly ResultsController    _controller;
   
          public ResultsControllerTests()
          {
              _controller = new ResultsController(_svcMock.Object);
          }
   
          [Fact]
          public async Task GetByUser_Returns200WithData()
          {
              _svcMock.Setup(s => s.GetByUserAsync(1)).ReturnsAsync(new List<ResultDto>
              {
                  new ResultDto
                  {
                      ResultId       = 1,
                      UserId         = 1,
                      Score          = 3,
                      TotalQuestions = 3,
                      Percent        = 100,
                      Grade          = "A"
                  }
              });
   
              var result = await _controller.GetByUser(1) as OkObjectResult;
   
              Assert.NotNull(result);
              Assert.Equal(200, result!.StatusCode);
          }
   
          [Fact]
          public async Task GetByUser_ReturnsEmptyList_WhenNoResults()
          {
              _svcMock.Setup(s => s.GetByUserAsync(2))
                      .ReturnsAsync(new List<ResultDto>());
   
              var result = await _controller.GetByUser(2) as OkObjectResult;
              var list   = result!.Value as IEnumerable<ResultDto>;
   
              // Still 200 OK with empty list — not 404
              Assert.Equal(200, result.StatusCode);
              Assert.Empty(list!);
          }
   
          [Fact]
          public async Task GetByUser_ResponseContainsCorrectGrade()
          {
              _svcMock.Setup(s => s.GetByUserAsync(1)).ReturnsAsync(new List<ResultDto>
              {
                  new ResultDto { ResultId = 1, Score = 5, TotalQuestions = 5, Percent = 100, Grade = "A" }
              });
   
              var actionResult = await _controller.GetByUser(1) as OkObjectResult;
              var data         = (actionResult!.Value as IEnumerable<ResultDto>)!.First();
   
              Assert.Equal("A",  data.Grade);
              Assert.Equal(100,  data.Percent);
          }
      }
  }
