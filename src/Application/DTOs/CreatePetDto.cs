namespace Application.DTOs;
public record PetUpdateDto(
    string Name, 
    string Species, 
    string Breed, 
    DateTime DateOfBirth, 
    int OwnerId
);