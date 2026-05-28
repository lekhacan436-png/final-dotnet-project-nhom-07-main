namespace Application.DTOs;
public record OwnerUpdateDto(
    string FullName, 
    string PhoneNumber, 
    string Address, 
    string Email
);