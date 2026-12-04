namespace DormitoryRecords.Models;

public class Resident
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string DormitoryName { get; set; } = string.Empty;
    public int RoomNumber { get; set; }
    public DateTime CheckInDate { get; set; }
    public string Phone { get; set; } = string.Empty;
    public bool IsCheckedOut { get; set; }
}