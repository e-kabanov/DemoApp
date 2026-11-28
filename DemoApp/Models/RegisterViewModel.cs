using System.ComponentModel.DataAnnotations;

namespace DemoApp.Models;
public class RegisterViewModel
{
    [Required(ErrorMessage = "Введите ФИО")]
    [StringLength(255, ErrorMessage = "ФИО не должно превышать 255 символов")]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "Введите логин")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 100 символов")]
    [Display(Name = "Логин")]
    public string Login { get; set; } = null!;

    [Required(ErrorMessage = "Введите пароль")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Подтвердите пароль")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    [Display(Name = "Подтверждение пароля")]
    public string ConfirmPassword { get; set; } = null!;
}