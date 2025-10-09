namespace ToDoList_Assignment3.Models;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

    public class ToDoTask:IValidatableObject
    {
    [Key]
    public int TaskId { get; set; }
    [Required,StringLength(200)]
    public string Description { get; set; }=string.Empty;
    [Required, StringLength(200)]
    public string Prioity { get; set; }
    [Required,DataType(DataType.Date)]
    public DateTime StartDate { get; set; }
    [Required,DataType(DataType.Date)]
    //[CustomValidation(typeof(ToDoTask), nameof(ValidateEndDate))]
    public DateTime EndDate { get; set; }
    [Required,StringLength(20)]
    public string Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
        {
            yield return new ValidationResult(
                "EndDate must be greater than or equal to StartDate.",
                new[] { nameof(EndDate) });
        }
    }
}

