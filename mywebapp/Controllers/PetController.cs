using Microsoft.AspNetCore.Mvc;

namespace mywebapp.Controllers;

[ApiController]
[ResponseCache(NoStore = true, Duration = 0)]
public class PetController(PetService service) : ControllerBase
{
    
    [Route("/api/pets")]
    [HttpGet]
    public List<Pet> GetAllPets()
    {
        return service.MyFakePetDatabase.ToList();
    }

    [HttpPost(nameof(CreatePet))]
    public Pet CreatePet([FromBody]Pet pet)
    {
        return service.AddPet(pet);
    }

    [HttpDelete]
    [Route("pet/{id}")]
    public Pet DeletePet([FromRoute]int id)
    {
        var pet = service.MyFakePetDatabase.First(p => p.Id == id);
        service.MyFakePetDatabase.Remove(pet);
        return pet;
    }

    [HttpPut]
    [Route("pet/{id}")]
    public Pet UpdatePet([FromRoute] int id, [FromBody] Pet pet)
    {
        var existingPet = service.MyFakePetDatabase.First(p => p.Id == id);
        existingPet.Name = pet.Name;
        return existingPet;
    }
    
}