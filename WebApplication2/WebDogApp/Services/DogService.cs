using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WebApplication2.Data;

using WebDogApp.Contracts;
using WebDogApp.Infrastucture.Data.Domain;

namespace WebDogApp.Services;


public class DogService : IDogService
{
    private readonly ApplicationDbContext _context;

    public DogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public bool Create(string name, int age, int breedId, string picture)
    {
        Dog item = new Dog
        {
            Name = name,
            Age = age,
            Breed = _context.Breeds.Find(breedId),
            Picture = picture,
        };

        _context.Dogs.Add(item);
        return _context.SaveChanges() != 0;
    }

    public Dog GetDogById(int dogId)
    {
        return _context.Dogs.Find(dogId);
    }

    public List<Dog> GetDogs(string searchStringBreed, string searchStringName)
    {
        List<Dog> dogs = _context.Dogs.ToList();
        if (!String.IsNullOrEmpty(searchStringBreed) && !String.IsNullOrEmpty(searchStringName))
        {
            dogs = dogs.Where(d => d.Breed.Name.Contains(searchStringBreed) && d.Name.Contains(searchStringName)).ToList();
        }
        else if (!String.IsNullOrEmpty(searchStringBreed))
        {
            dogs = dogs.Where(d => d.Breed.Name.Contains(searchStringBreed)).ToList();
        }
        else if (!String.IsNullOrEmpty(searchStringName))
        {
            dogs = dogs.Where(d => d.Name.Contains(searchStringName)).ToList();
        }
        return dogs;
    }

    public List<Dog> GetDogs()
    {
        throw new NotImplementedException();
    }

    public bool RemoveById(int dogId)
    {
        throw new NotImplementedException();
    }

    public bool UpdateDog(int dogId, string name, int age, int breedId, string picture)
    {
        throw new NotImplementedException();
    }
}
