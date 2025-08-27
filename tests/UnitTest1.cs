using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using mywebapp;
using mywebapp.Controllers;

namespace tests;

public class UnitTest1
{
    [Fact]
    public void WhenInsertingPet_AShortName_ShouldTriggerException()
    {
        //Arrange / Given
        var service = new PetService();
        var testPet = new Pet()
        {
            Id = 1,
            Name = "a"
        };

        Assert.ThrowsAny<Exception>(() => service.AddPet(testPet));
    }
    
    [Fact]
    public void WhenInsertingPet_WithNoValidationProbelems_ShouldReturnSamePet()
    {
        //Arrange / Given
        var service = new PetService();
        var testPet = new Pet()
        {
            Id = 1,
            Name = "aaa"
        };

        var result = service.AddPet(testPet);

        Assert.Equal(testPet, result);
    }
}
