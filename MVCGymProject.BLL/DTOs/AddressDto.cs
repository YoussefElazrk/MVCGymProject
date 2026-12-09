namespace MVCGymProject.BLL.DTOs;

public class AddressDto
{
    public int BuildingNumber { get; set; }
    public string Street { get; set; } = default!;
    public string City { get; set; } = default!;

    public string FullAddress => $"{BuildingNumber} {Street}, {City}";
}
