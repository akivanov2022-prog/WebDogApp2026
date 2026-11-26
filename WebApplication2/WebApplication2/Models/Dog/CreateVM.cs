using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models.Dog
{ }
public class CreateVM
{
    public int Id { get; set; }

    
    public string Name { get; set; } = null!;

    
    [Display(Name = "Age")]
    public int Age { get; set; }

    [Display(Name = "Breed")]
    public int BreedId { get; set; }

    [Display(Name = "Dog Picture")]
    public string? Picture { get; set; }

    public virtual List<BreedPairViewModel> Breeds { get; set; } = new List<BreedPairViewModel>();
}
