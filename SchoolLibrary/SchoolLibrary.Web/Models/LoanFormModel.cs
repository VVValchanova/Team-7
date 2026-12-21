using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolLibrary.Web.Models;

public class LoanFormModel
{
    [Display(Name = "Книга")]
    [Required(ErrorMessage = "Изберете книга.")]
    [Range(1, int.MaxValue, ErrorMessage = "Изберете книга.")]
    public int? BookId { get; set; }

    [Display(Name = "Читател")]
    [Required(ErrorMessage = "Изберете читател.")]
    [Range(1, int.MaxValue, ErrorMessage = "Изберете читател.")]
    public int? ReaderId { get; set; }

    [BindNever]
    public List<SelectListItem> Books { get; set; } = [];

    [BindNever]
    public List<SelectListItem> Readers { get; set; } = [];
}
