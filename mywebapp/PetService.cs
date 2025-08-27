using System.ComponentModel.DataAnnotations;
using mywebapp.Controllers;

namespace mywebapp;

public class PetService
{
    public PetService()
    {
        
    }
    
    public List<Pet> MyFakePetDatabase { get; set; } = new List<Pet>();

    public Pet AddPet(Pet pet)
    {
     
            if (pet.Name.Length < 2)
                throw new ValidationException("Too short name"); //not happy path
            MyFakePetDatabase.Add(pet);
            return pet; //happy path
            
    }
}