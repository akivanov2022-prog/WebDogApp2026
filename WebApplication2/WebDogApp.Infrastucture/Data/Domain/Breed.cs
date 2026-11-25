using System.ComponentModel.DataAnnotations;

using WebDogApp.Infrastucture.Data.Domain;

namespace WebDogApp.Infrastructure.Data.Domain
{
    public class Breed
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public virtual IEnumerable<Dog> Dogs { get; set; } = new List<Dog>();
    }
}