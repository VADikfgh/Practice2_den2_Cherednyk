using System.ComponentModel.DataAnnotations;

namespace DormitoryRecords.Models;

public enum RequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public class HousingRequest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    public string OwnerUserId { get; set; } = string.Empty;

    [Display(Name = "ПІБ заявника")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Поле {0} повинно містити від {2} до {1} символів.")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Гуртожиток")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть гуртожиток.")]
    public int DormitoryId { get; set; }

    public Dormitory? Dormitory { get; set; }

    [Display(Name = "Номер кімнати")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [Range(1, 999, ErrorMessage = "Поле {0} повинно бути в межах від {1} до {2}.")]
    public int RoomNumber { get; set; }

    [Display(Name = "Бажана дата поселення")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [DataType(DataType.Date)]
    [NotInFuture]
    public DateTime DesiredCheckInDate { get; set; } = DateTime.Today;

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Поле {0} має відповідати формату +380XXXXXXXXX.")]
    public string Phone { get; set; } = string.Empty;

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    [StringLength(250)]
    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}