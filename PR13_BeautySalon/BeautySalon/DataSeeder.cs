using BeautySalon.Models;

namespace BeautySalon
{
    public static class DataSeeder
    {
        public static void Run(BeautyContext db)
        {
            if (!db.Roles.Any())
            {
                db.Roles.Add(new Role { Name = "Клиент" });
                db.Roles.Add(new Role { Name = "Мастер" });
                db.Roles.Add(new Role { Name = "Менеджер" });
                db.Roles.Add(new Role { Name = "Администратор" });
                db.SaveChanges();
            }

            if (!db.Users.Any())
            {
                int client = db.Roles.First(r => r.Name == "Клиент").Id;
                int master = db.Roles.First(r => r.Name == "Мастер").Id;
                int manager = db.Roles.First(r => r.Name == "Менеджер").Id;
                int admin = db.Roles.First(r => r.Name == "Администратор").Id;

                db.Users.Add(new User { Login = "admin", Password = User.Hash("admin123"), FullName = "Администратор Системы", Phone = "89990000001", RoleId = admin });
                db.Users.Add(new User { Login = "manager", Password = User.Hash("manager123"), FullName = "Светлана Менеджерова", Phone = "89990000002", RoleId = manager });
                db.Users.Add(new User { Login = "master1", Password = User.Hash("master123"), FullName = "Анна Королёва", Phone = "89990000003", RoleId = master });
                db.Users.Add(new User { Login = "master2", Password = User.Hash("master123"), FullName = "Мария Лунина", Phone = "89990000004", RoleId = master });
                db.Users.Add(new User { Login = "master3", Password = User.Hash("master123"), FullName = "Елена Звёздная", Phone = "89990000005", RoleId = master });
                db.Users.Add(new User { Login = "client", Password = User.Hash("client123"), FullName = "Ольга Иванова", Phone = "89991112233", RoleId = client });
                db.Users.Add(new User { Login = "client2", Password = User.Hash("client123"), FullName = "Ирина Петрова", Phone = "89995556677", RoleId = client });
                db.SaveChanges();
            }

            if (!db.ServiceTypes.Any())
            {
                db.ServiceTypes.Add(new ServiceType { Name = "Стрижка", Price = 1500 });
                db.ServiceTypes.Add(new ServiceType { Name = "Окрашивание", Price = 3500 });
                db.ServiceTypes.Add(new ServiceType { Name = "Маникюр", Price = 1800 });
                db.ServiceTypes.Add(new ServiceType { Name = "Педикюр", Price = 2200 });
                db.ServiceTypes.Add(new ServiceType { Name = "Массаж лица", Price = 2500 });
                db.ServiceTypes.Add(new ServiceType { Name = "Макияж", Price = 2000 });
                db.SaveChanges();

                AddMasterServices(db, "master1", "Стрижка", "Окрашивание", "Макияж");
                AddMasterServices(db, "master2", "Маникюр", "Педикюр");
                AddMasterServices(db, "master3", "Массаж лица", "Макияж", "Маникюр");
                db.SaveChanges();
            }

            if (!db.ProductTypes.Any())
            {
                db.ProductTypes.Add(new ProductType { Name = "Макияж" });
                db.ProductTypes.Add(new ProductType { Name = "Уход за кожей" });
                db.ProductTypes.Add(new ProductType { Name = "Ногти" });
                db.ProductTypes.Add(new ProductType { Name = "Ароматы" });
                db.SaveChanges();
            }

            if (!db.Manufacturers.Any())
            {
                db.Manufacturers.Add(new Manufacturer { Name = "Cosmic Glow" });
                db.Manufacturers.Add(new Manufacturer { Name = "Лунная Орхидея" });
                db.Manufacturers.Add(new Manufacturer { Name = "Звёздный Бриз" });
                db.Manufacturers.Add(new Manufacturer { Name = "Nebula Beauty" });
                db.SaveChanges();
            }

            if (!db.Products.Any())
            {
                AddProduct(db, "Помада «Галактика»", "Стойкая помада насыщенного цвета", 890, 0, 4.5, "Макияж", "Cosmic Glow", "lipstick");
                AddProduct(db, "Лак для ногтей «Комета»", "Быстросохнущий лак с блёстками", 450, 20, 4.2, "Ногти", "Nebula Beauty", "polish");
                AddProduct(db, "Крем для лица «Рассвет»", "Увлажняющий крем на каждый день", 1290, 10, 4.8, "Уход за кожей", "Лунная Орхидея", "cream");
                AddProduct(db, "Мыло «Млечный путь»", "Натуральное мыло с маслом ши", 250, 0, 3.9, "Уход за кожей", "Звёздный Бриз", "soap");
                AddProduct(db, "Спонж для макияжа", "Мягкий спонж для тона", 320, 25, 4.1, "Макияж", "Cosmic Glow", "sponge");
                AddProduct(db, "Зеркало «Орион»", "Карманное зеркало с подсветкой", 690, 0, 4.4, "Макияж", "Nebula Beauty", "mirror");
                AddProduct(db, "Духи «Туманность»", "Цветочный аромат", 3200, 15, 4.9, "Ароматы", "Лунная Орхидея", "perfume");
                AddProduct(db, "Маска для лица «Сатурн»", "Глубоко очищающая маска", 780, 30, 4.0, "Уход за кожей", "Звёздный Бриз", "mask");
                AddProduct(db, "Помада «Нова»", "Матовая помада", 920, 5, 4.3, "Макияж", "Nebula Beauty", "lipstick");
                AddProduct(db, "Лак для ногтей «Метеор»", "Глянцевый лак", 480, 0, 3.8, "Ногти", "Cosmic Glow", "polish");
                AddProduct(db, "Крем для рук «Космос»", "Питательный крем для рук", 540, 18, 4.6, "Уход за кожей", "Звёздный Бриз", "cream");
                AddProduct(db, "Духи «Аврора»", "Свежий аромат цитруса", 2800, 0, 4.7, "Ароматы", "Cosmic Glow", "perfume");
                db.SaveChanges();
            }

            if (!db.Appointments.Any(a => a.Date > DateTime.Now))
            {
                bool first = !db.Appointments.Any();
                var masters = db.Users.Where(u => u.Role.Name == "Мастер").ToList();

                foreach (var master in masters)
                {
                    for (int day = 0; day < 7; day++)
                    {
                        for (int hour = 10; hour <= 17; hour++)
                        {
                            var date = DateTime.Today.AddDays(day).AddHours(hour);
                            if (date > DateTime.Now)
                            {
                                db.Appointments.Add(new Appointment { MasterId = master.Id, Date = date, Status = "Свободна" });
                            }
                        }
                    }
                }
                db.SaveChanges();

                if (first)
                {
                    int client = db.Users.First(u => u.Login == "client").Id;
                    int client2 = db.Users.First(u => u.Login == "client2").Id;
                    var tomorrow = DateTime.Today.AddDays(1);

                    Book(db, "master1", tomorrow.AddHours(10), client, "Стрижка", "Картой");
                    Book(db, "master2", tomorrow.AddHours(12), client, "Маникюр", "Наличными");
                    Book(db, "master3", tomorrow.AddHours(11), client2, "Макияж", "Картой");

                    db.Appointments.Add(new Appointment
                    {
                        MasterId = db.Users.First(u => u.Login == "master1").Id,
                        ClientId = client,
                        ServiceTypeId = db.ServiceTypes.First(s => s.Name == "Окрашивание").Id,
                        Date = DateTime.Today.AddDays(-1).AddHours(15),
                        PaymentMethod = "Картой",
                        Status = "Выполнена"
                    });
                    db.SaveChanges();
                }
            }
        }

        private static void AddMasterServices(BeautyContext db, string login, params string[] services)
        {
            int masterId = db.Users.First(u => u.Login == login).Id;
            foreach (string name in services)
            {
                int serviceId = db.ServiceTypes.First(s => s.Name == name).Id;
                db.MasterServices.Add(new MasterService { MasterId = masterId, ServiceTypeId = serviceId });
            }
        }

        private static void AddProduct(BeautyContext db, string name, string description, decimal price, int discount, double rating, string type, string manufacturer, string image)
        {
            var product = new Product();
            product.Name = name;
            product.Description = description;
            product.Price = price;
            product.Discount = discount;
            product.Rating = rating;
            product.ProductTypeId = db.ProductTypes.First(t => t.Name == type).Id;
            product.ManufacturerId = db.Manufacturers.First(m => m.Name == manufacturer).Id;
            product.ImagePath = "/Images/" + image + ".png";
            db.Products.Add(product);
        }

        private static void Book(BeautyContext db, string masterLogin, DateTime date, int clientId, string service, string payment)
        {
            int masterId = db.Users.First(u => u.Login == masterLogin).Id;
            var slot = db.Appointments.First(a => a.MasterId == masterId && a.Date == date);
            slot.ClientId = clientId;
            slot.ServiceTypeId = db.ServiceTypes.First(s => s.Name == service).Id;
            slot.PaymentMethod = payment;
            slot.Status = "Записан";
            db.SaveChanges();
        }
    }
}
