using DormitoryRecords.Models;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Dormitory> Dormitories => Set<Dormitory>();
    public DbSet<Resident> Residents => Set<Resident>();
    public DbSet<HousingRequest> HousingRequests => Set<HousingRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Resident>()
            .HasIndex(r => r.Phone)
            .IsUnique();

        modelBuilder.Entity<Resident>()
            .HasOne(r => r.Dormitory)
            .WithMany(d => d.Residents)
            .HasForeignKey(r => r.DormitoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HousingRequest>()
            .HasOne(hr => hr.Dormitory)
            .WithMany()
            .HasForeignKey(hr => hr.DormitoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Dormitory>().HasData(
            new Dormitory { Id = 1, Number = "Гуртожиток №1", Address = "вул. Студентська, 10", Capacity = 320 },
            new Dormitory { Id = 2, Number = "Гуртожиток №2", Address = "вул. Студентська, 12", Capacity = 280 },
            new Dormitory { Id = 3, Number = "Гуртожиток №3", Address = "пр. Молодіжний, 5", Capacity = 400 }
        );

        modelBuilder.Entity<Resident>().HasData(
            new Resident { Id = 1, FullName = "Коваленко Іван Петрович", DormitoryId = 1, DormitoryName = "Гуртожиток №1", RoomNumber = 304, CheckInDate = new DateTime(2025, 9, 1), Phone = "+380671112233", Notes = "Староста поверху" },
            new Resident { Id = 2, FullName = "Шевченко Марія Олександрівна", DormitoryId = 2, DormitoryName = "Гуртожиток №2", RoomNumber = 112, CheckInDate = new DateTime(2026, 2, 15), Phone = "+380502223344" },
            new Resident { Id = 3, FullName = "Бондар Олег Сергійович", DormitoryId = 1, DormitoryName = "Гуртожиток №1", RoomNumber = 418, CheckInDate = new DateTime(2024, 9, 1), Phone = "+380933334455", Notes = "Потрібно продовжити договір" },
            new Resident { Id = 4, FullName = "Мельник Олена Ігорівна", DormitoryId = 3, DormitoryName = "Гуртожиток №3", RoomNumber = 205, CheckInDate = new DateTime(2026, 9, 1), Phone = "+380664445566" },
            new Resident { Id = 5, FullName = "Ткаченко Дмитро Андрійович", DormitoryId = 2, DormitoryName = "Гуртожиток №2", RoomNumber = 310, CheckInDate = new DateTime(2025, 3, 10), Phone = "+380975556677" },
            new Resident { Id = 6, FullName = "Савченко Анна Миколаївна", DormitoryId = 1, DormitoryName = "Гуртожиток №1", RoomNumber = 109, CheckInDate = new DateTime(2026, 5, 20), Phone = "+380636667788" },
            new Resident { Id = 7, FullName = "Кравченко Артем Вікторович", DormitoryId = 3, DormitoryName = "Гуртожиток №3", RoomNumber = 402, CheckInDate = new DateTime(2025, 10, 5), Phone = "+380957778899" },
            new Resident { Id = 8, FullName = "Поліщук Софія Русланівна", DormitoryId = 2, DormitoryName = "Гуртожиток №2", RoomNumber = 214, CheckInDate = new DateTime(2026, 9, 2), Phone = "+380688889900" },
            new Resident { Id = 9, FullName = "Лисенко Максим Юрійович", DormitoryId = 1, DormitoryName = "Гуртожиток №1", RoomNumber = 304, CheckInDate = new DateTime(2026, 9, 1), Phone = "+380991112200" },
            new Resident { Id = 10, FullName = "Гончаренко Дарина Василівна", DormitoryId = 3, DormitoryName = "Гуртожиток №3", RoomNumber = 118, CheckInDate = new DateTime(2026, 1, 15), Phone = "+380732223311" }
        );
    }
}