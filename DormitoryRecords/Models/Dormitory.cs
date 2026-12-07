using System.ComponentModel.DataAnnotations;

namespace DormitoryRecords.Models;

public class Dormitory
{
    public int Id { get; set; }

    [Display(Name = "Номер гуртожитку")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [StringLength(20)]
    public string Number { get; set; } = string.Empty;

    [Display(Name = "Адреса")]
    [Required(ErrorMessage = "Поле {0} є обов'язковим.")]
    [StringLength(150)]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Місткість (місць)")]
    [Range(1, 2000, ErrorMessage = "Поле {0} повинно бути від {1} до {2}.")]
    public int Capacity { get; set; }

    public List<Resident> Residents { get; set; } = new();
}