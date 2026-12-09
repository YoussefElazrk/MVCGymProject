namespace MVCGymProject.BLL.DTOs;

public class HealthRecordDto
{
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string BloodType { get; set; } = default!;
    public string? Note { get; set; }
    public DateTime LastUpdate { get; set; }
}
