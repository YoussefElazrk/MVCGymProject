using System.ComponentModel.DataAnnotations;

namespace MVCGymProject.BLL.ViewModels;

public class BookingCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a member.")]
    [Display(Name = "Member")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a session.")]
    [Display(Name = "Session")]
    public int SessionId { get; set; }
}
