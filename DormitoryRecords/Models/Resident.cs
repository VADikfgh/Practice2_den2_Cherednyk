using System.ComponentModel.DataAnnotations;

namespace DormitoryRecords.Models;

public class Resident
{
    public int Id { get; set; }

    [Display(Name = "ПІБ")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Поле {0} повинно містити від {2} до {1} символів.")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Гуртожиток")]
    public string DormitoryName { get; set; } = string.Empty;

    [Display(Name = "Номер кімнати")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [Range(1, 999, ErrorMessage = "Поле {0} повинно бути в межах від {1} до {2}.")]
    public int RoomNumber { get; set; }

    [Display(Name = "Дата поселення")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [DataType(DataType.Date)]
    [NotInFuture]
    public DateTime CheckInDate { get; set; } = DateTime.Today;

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [StringLength(13)]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Поле {0} має відповідати формату +380XXXXXXXXX.")]
    public string Phone { get; set; } = string.Empty;

    [Display(Name = "Примітка")]
    [StringLength(200, ErrorMessage = "Поле {0} не може перевищувати {1} символів.")]
    public string? Notes { get; set; }

    [Display(Name = "Виселено")]
    public bool IsCheckedOut { get; set; }

    [Display(Name = "Гуртожиток")]
    public int DormitoryId { get; set; }

    public Dormitory? Dormitory { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; }
}