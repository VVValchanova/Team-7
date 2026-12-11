using System.ComponentModel.DataAnnotations;

namespace SchoolLibrary.Web.Models;

public class ReaderFormModel
{
    public int Id { get; set; }

    [Display(Name = "Име")]
    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(50, ErrorMessage = "Името може да съдържа до 50 символа.")]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Фамилия")]
    [Required(ErrorMessage = "Въведете фамилия.")]
    [StringLength(50, ErrorMessage = "Фамилията може да съдържа до 50 символа.")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Клас")]
    [Required(ErrorMessage = "Въведете клас.")]
    [StringLength(5, ErrorMessage = "Класът може да съдържа до 5 символа.")]
    public string Grade { get; set; } = string.Empty;

    [Display(Name = "Имейл")]
    [EmailAddress(ErrorMessage = "Въведете валиден имейл.")]
    [StringLength(256, ErrorMessage = "Имейлът може да съдържа до 256 символа.")]
    public string? Email { get; set; }
}
