using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WebDogApp.Infrastructure.Data.Domain;

namespace WebDogApp.Infrastucture.Data.Domain;
  public class Dog
{
    public int Id { get; set; }


    public string Name { get; set; } = null!;

    public virtual IEnumerable<Breed> Breeds { get; set; } = new List<Breed>();
    public int BreedId { get; set; }
}
