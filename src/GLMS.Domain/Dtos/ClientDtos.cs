namespace GLMS.Domain.Dtos;

public record ClientDto(int Id, string Name, string ContactDetails, string Region);

public record CreateClientRequest(string Name, string ContactDetails, string Region);
