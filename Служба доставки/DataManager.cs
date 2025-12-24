using System;
using System.Collections.Generic;
using System.Linq;

namespace DeliveryServiceApp
{
    public class EmployeeData
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Position { get; set; }
        public string Status { get; set; } = "Активен";
        public string FullName => $"{LastName} {FirstName} {MiddleName}";
    }

    public class OrderData
    {
        public int OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public string Address { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Готовится";
        public string Courier { get; set; }
    }

    public class ShiftData
    {
        public int ShiftNumber { get; set; }
        public DateTime Date { get; set; }
        public string Schedule { get; set; }
        public string ManagerName { get; set; }
    }

    public class DataManager
    {
        public List<EmployeeData> Employees { get; set; }
        public List<OrderData> Orders { get; set; }
        public List<ShiftData> Shifts { get; set; }

        public DataManager()
        {
            Employees = new List<EmployeeData>
            {
                new EmployeeData { Id = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович",
                                 Login = "admin", Password = "admin123", Position = "Администратор" },
                new EmployeeData { Id = 2, LastName = "Петров", FirstName = "Петр", MiddleName = "Петрович",
                                 Login = "manager", Password = "manager123", Position = "Менеджер" },
                new EmployeeData { Id = 3, LastName = "Сидоров", FirstName = "Алексей", MiddleName = "Сергеевич",
                                 Login = "courier", Password = "courier123", Position = "Курьер" }
            };

            Orders = new List<OrderData>
            {
                new OrderData { OrderNumber = 1, OrderDate = DateTime.Now.AddDays(-2),
                              Address = "ул. Ленина, 10", Amount = 12500, Status = "В пути" },
                new OrderData { OrderNumber = 2, OrderDate = DateTime.Now.AddDays(-1),
                              Address = "ул. Пушкина, 5", Amount = 3500, Status = "Доставлен" },
                new OrderData { OrderNumber = 3, OrderDate = DateTime.Now,
                              Address = "пр. Мира, 15", Amount = 6230, Status = "Готовится" }
            };

            Shifts = new List<ShiftData>
            {
                new ShiftData { ShiftNumber = 1, Date = DateTime.Now, Schedule = "9:00-18:00", ManagerName = "Петров П.П." }
            };
        }

        public EmployeeData Authenticate(string login, string password, string position)
        {
            return Employees.FirstOrDefault(e =>
                e.Login == login &&
                e.Password == password &&
                e.Position == position);
        }

        public int GetNextEmployeeId() => Employees.Any() ? Employees.Max(e => e.Id) + 1 : 1;
        public int GetNextOrderNumber() => Orders.Any() ? Orders.Max(o => o.OrderNumber) + 1 : 1;
        public int GetNextShiftNumber() => Shifts.Any() ? Shifts.Max(s => s.ShiftNumber) + 1 : 1;
    }
}