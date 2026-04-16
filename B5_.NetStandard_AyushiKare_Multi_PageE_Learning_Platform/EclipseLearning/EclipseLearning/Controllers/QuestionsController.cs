 // This controller is intentionally minimal; question routes
   
  // are handled inside QuizzesController for the required routing.
   
  // Keep this file if you want standalone question management.
   
  using Microsoft.AspNetCore.Mvc;
   
  namespace EclipseLearning.Controllers
   
  {
   
  [ApiController]
   
  [Route("api/questions")]
   
  public class QuestionsController : ControllerBase { }
   
  }
