using System.ComponentModel.DataAnnotations;

namespace SchoolLibrary.Web.Models;

public class GenreFormModel
{
    public int Id { get; set; }

    [Display(Name = "Име на жанра")]
    [Required(ErrorMessage = "Въведете име на жанра.")]
    [StringLength(50, ErrorMessage = "Името може да съдържа до 50 символа.")]
    public string Name { get; set; } = string.Empty;
}
