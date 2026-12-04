# Практические работы №9 и №10 (WPF + Entity Framework + SQL Server)

Две простые программы на C# (WPF):

- **PR9_Shop** — интернет-магазин: товары → корзина → оформление заказа.
- **PR10_Cinema** — кинотеатр: фильмы, поиск, сортировка, вход/регистрация, сеансы, выбор места, билет, личная страница.

Все данные хранятся в базе данных SQL Server.

**Подготовка к защите (разбор всех файлов, методов, вопросы и ответы): [ЗАЩИТА.md](ЗАЩИТА.md)**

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

## Картинки

Фотографии взяты с Wikimedia Commons (свободные лицензии):

| Файл | Автор | Лицензия |
|---|---|---|
| headphones.png | Sprinno | CC0 |
| smartphone.png | Acabashi | CC BY-SA 4.0 |
| laptop.png | MayankMurthy0606 | CC BY-SA 4.0 |
| watch.png | Cvmontuy | CC BY-SA 4.0 |
| camera.png | Packer1028 | CC0 |
| keyboard.png | MichaelMaggs | CC BY-SA 3.0 |
| star_frontier.png | NASA / Terry White | общественное достояние |
| lighthouse.png | Marco Leiter | CC BY-SA 4.0 |
| city_cat.png | AdinaVoicu | CC0 |
| north_wind.png | Ali Sabbagh | CC0 |
| access_code.png | Markus Spiske | CC0 |
| dragon_valley.png | Guillaume Speurt | CC BY-SA 2.0 |
