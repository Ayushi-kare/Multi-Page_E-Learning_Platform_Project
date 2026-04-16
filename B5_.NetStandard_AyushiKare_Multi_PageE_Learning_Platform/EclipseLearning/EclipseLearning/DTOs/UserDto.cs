using System.ComponentModel.DataAnnotations;
   
  namespace EclipseLearning.DTOs
   
  {
   
  public class UserDto
   
  {
   
  public int UserId { get; set; }
   
  public string FullName { get; set; } = string.Empty;
   
  public string Email { get; set; } = string.Empty;
   
  public DateTime CreatedAt { get; set; }
   
  }
   
  public class RegisterUserDto
   
  {
   
  [Required, MaxLength(100)]
   
  public string FullName { get; set; } = string.Empty;
   
  [Required, EmailAddress]
   
  public string Email { get; set; } = string.Empty;
   
  [Required, MinLength(6)]
   
  public string Password { get; set; } = string.Empty;
   
  }
   
  public class LoginUserDto
   
  {
   
  [Required, EmailAddress]
   
  public string Email { get; set; } = string.Empty;
   
  [Required]
   
  public string Password { get; set; } = string.Empty;
   
  }
   
  public class UpdateUserDto
   
  {
   
  [MaxLength(100)]
   
  public string? FullName { get; set; }
   
  [EmailAddress]
   
  public string? Email { get; set; }
   
  }
   
  }
