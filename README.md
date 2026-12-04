# Практические работы №9 и №10 (WPF + Entity Framework + SQL Server)

Две простые программы на C# (WPF):

- **PR9_Shop** — интернет-магазин: товары → корзина → оформление заказа.
- **PR10_Cinema** — кинотеатр: фильмы, поиск, сортировка, вход/регистрация, сеансы, выбор места, билет, личная страница.

Все данные хранятся в базе данных SQL Server.

## Как запустить

1. Нужна **Visual Studio 2022** с нагрузкой «Разработка классических приложений .NET».
2. Откройте `PR9_Shop\Shop.sln` или `PR10_Cinema\Cinema.sln`.
3. Нажмите **F5**.

База данных создаётся сама при первом запуске (`ShopDb` или `CinemaDb` на `(localdb)\MSSQLLocalDB`).

Если у вас другой SQL Server, поменяйте строку подключения в файле `ShopContext.cs` или `CinemaContext.cs`:

```csharp
optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ShopDb;Trusted_Connection=True;TrustServerCertificate=True");
```

Например, для SQL Express: `Server=.\SQLEXPRESS;...`

## Как посмотреть базу

В Visual Studio: **Вид → Обозреватель объектов SQL Server** → `(localdb)\MSSQLLocalDB` → **Базы данных** → `ShopDb` / `CinemaDb` → **Таблицы** → правой кнопкой → **Просмотр данных**.

## Из чего состоит проект

**PR9_Shop**

| Файл | Что делает |
|---|---|
| `Product.cs`, `CartItem.cs`, `Order.cs`, `OrderItem.cs` | таблицы базы данных |
| `ShopContext.cs` | подключение к базе (Entity Framework) |
| `MainWindow` | меню и создание базы с товарами |
| `ProductsPage` | товары: картинка, название, цена, кнопка «Добавить в корзину» |
| `CartPage` | корзина и кнопка «Оформить заказ» |
| `OrderPage` | ФИО, почта, адрес, список товаров, общая цена, кнопка «Заказать» |

**PR10_Cinema**

| Файл | Что делает |
|---|---|
| `User.cs`, `Movie.cs`, `Hall.cs`, `Session.cs`, `Ticket.cs` | таблицы базы данных |
| `CinemaContext.cs` | подключение к базе (Entity Framework) |
| `MainWindow` | меню (вход, регистрация, личная страница) и создание базы с фильмами |
| `MainPage` | фильмы сеткой, поиск, сортировка |
| `LoginPage`, `RegisterPage` | вход и регистрация |
| `MoviePage` | фильм и список сеансов (дата, время, зал с рейтингом) |
| `SessionPage` | места в зале, «Скрыть занятые места», «Оформить билет» |
| `TicketPage` | данные билета и кнопка «Подтвердить» |
| `ProfilePage` | данные аккаунта и все билеты |
