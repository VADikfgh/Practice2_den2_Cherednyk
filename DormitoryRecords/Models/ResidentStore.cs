namespace DormitoryRecords.Models;

public static class ResidentStore
{
    private static readonly List<Resident> _residents =
    [
        new() { Id = 1, FullName = "Коваленко Іван Петрович", DormitoryName = "Гуртожиток №1", RoomNumber = 304, CheckInDate = new DateTime(2025, 9, 1), Phone = "+380671112233" },
        new() { Id = 2, FullName = "Шевченко Марія Олександрівна", DormitoryName = "Гуртожиток №2", RoomNumber = 112, CheckInDate = new DateTime(2026, 2, 15), Phone = "+380502223344" },
        new() { Id = 3, FullName = "Бондар Олег Сергійович", DormitoryName = "Гуртожиток №1", RoomNumber = 418, CheckInDate = new DateTime(2024, 9, 1), Phone = "+380933334455" },
        new() { Id = 4, FullName = "Мельник Олена Ігорівна", DormitoryName = "Гуртожиток №3", RoomNumber = 205, CheckInDate = new DateTime(2026, 9, 1), Phone = "+380664445566" },
        new() { Id = 5, FullName = "Ткаченко Дмитро Андрійович", DormitoryName = "Гуртожиток №2", RoomNumber = 310, CheckInDate = new DateTime(2025, 3, 10), Phone = "+380975556677" },
        new() { Id = 6, FullName = "Савченко Анна Миколаївна", DormitoryName = "Гуртожиток №1", RoomNumber = 109, CheckInDate = new DateTime(2026, 5, 20), Phone = "+380636667788" },
        new() { Id = 7, FullName = "Кравченко Артем Вікторович", DormitoryName = "Гуртожиток №3", RoomNumber = 402, CheckInDate = new DateTime(2025, 10, 5), Phone = "+380957778899" }
    ];

    public static IReadOnlyList<Resident> GetAll() => _residents;

    public static Resident? Find(int id) => _residents.FirstOrDefault(r => r.Id == id);

    public static void Add(Resident resident)
    {
        var nextId = _residents.Count == 0 ? 1 : _residents.Max(r => r.Id) + 1;
        resident.Id = nextId;
        _residents.Add(resident);
    }

    public static bool Remove(int id)
    {
        var resident = Find(id);
        if (resident is null) return false;
        return _residents.Remove(resident);
    }

    public static bool MarkCheckedOut(int id)
    {
        var resident = Find(id);
        if (resident is null) return false;
        resident.IsCheckedOut = true;
        return true;
    }
}