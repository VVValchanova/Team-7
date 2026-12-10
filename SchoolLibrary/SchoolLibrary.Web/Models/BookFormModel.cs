using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolLibrary.Web.Models;

public class BookFormModel : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Заглавие")]
    [Required(ErrorMessage = "Въведете заглавие.")]
    [StringLength(200, ErrorMessage = "Заглавието може да съдържа до 200 символа.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Автор")]
    [Required(ErrorMessage = "Въведете автор.")]
    [StringLength(100, ErrorMessage = "Името на автора може да съдържа до 100 символа.")]
    public string Author { get; set; } = string.Empty;

    [Display(Name = "Година на издаване")]
    [Required(ErrorMessage = "Въведете година на издаване.")]
    [Range(1450, int.MaxValue, ErrorMessage = "Годината трябва да е поне 1450.")]
    public int? Year { get; set; } = DateTime.Today.Year;

    [Display(Name = "Брой копия")]
    [Required(ErrorMessage = "Въведете брой копия.")]
    [Range(1, int.MaxValue, ErrorMessage = "Необходимо е поне едно копие.")]
    public int? TotalCopies { get; set; } = 1;

    [Display(Name = "Жанр")]
    [Required(ErrorMessage = "Изберете жанр.")]
    [Range(1, int.MaxValue, ErrorMessage = "Изберете жанр.")]
    public int? GenreId { get; set; }

    public IEnumerable<SelectListItem> Genres { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Year > DateTime.Today.Year)
        {
            yield return new ValidationResult("Годината не може да е в бъдещето.", [nameof(Year)]);
        }
    }
}
