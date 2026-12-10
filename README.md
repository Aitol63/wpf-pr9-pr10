# Практические работы №9–12 (C#, WPF)

Четыре простые программы на C# (WPF):

- **PR9_Shop** — интернет-магазин: товары → корзина → оформление заказа.
- **PR10_Cinema** — кинотеатр: фильмы, поиск, сортировка, вход/регистрация, сеансы, выбор места, билет, личная страница.
- **PR11_BuilderPC** — «Собери сам»: сборка ПК из комплектующих, поиск, фильтр по производителю, проверка совместимости, сохранение сборок. Работает с **готовой базой** из выданного скрипта.
- **PR12_Roguelike** — roguelike-игра «Подземелье C#»: случайные этажи, пошаговый бой, сундуки, боссы, необратимая смерть. База данных не нужна.

В ПР9–11 данные хранятся в базе данных SQL Server. ПР12 работает без базы.

**Подготовка к защите (разбор всех файлов, методов, вопросы и ответы): [ЗАЩИТА.md](ЗАЩИТА.md)**

## ПР11: сначала создать базу

В ПР11 база **уже готова** (выдана скриптом), программа её не создаёт.

1. Откройте **SSMS** → подключитесь к `(localdb)\MSSQLLocalDB` (или к своему серверу).
2. **Файл → Открыть → Файл** → `PR11_BuilderPC\Database\BuilderPC.sql` → **Выполнить** (F5).
   Это выданный скрипт `BuilderPCScript.sql`, в начало добавлено только `CREATE DATABASE [BuilderPC]`.
3. Запустите `PR11_BuilderPC\BuilderPC.sln` (F5).

Строка подключения ПР11 — в файле `Models\BuilderPcContext.cs`, метод `OnConfiguring`.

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

**PR11_BuilderPC**

| Файл | Что делает |
|---|---|
| `Database/BuilderPC.sql` | выданный скрипт базы (+ создание базы BuilderPC) |
| `Models/*.cs` | классы, **сгенерированные Entity Framework** по готовой базе (Scaffold-DbContext) — не редактируются |
| `Models/Partial/*.cs` | **наши partial-классы**: характеристики, тип на русском, цена текстом, цена сборки, загрузка деталей со всеми связями |
| `Compatibility.cs` | проверка совместимости (сокет, форм-фактор, тип памяти, мощность БП) |
| `BuildPage` | «Моя сборка»: выбранные комплектующие, цена сбоку, проверка совместимости, сохранение |
| `SelectPartPage` | выбор комплектующего: поиск, фильтр по типу и производителю |
| `AssembliesPage` | сохранённые сборки и их состав |

**PR12_Roguelike** (база не нужна — просто открыть `PR12_Roguelike\Roguelike.sln` и нажать F5)

| Файл | Что делает |
|---|---|
| `Models/Character.cs` | базовый абстрактный класс персонажа: имя, HP, атака, защита |
| `Models/Player.cs` | игрок: оружие и доспех |
| `Models/Enemy.cs` | базовый класс врага: особые способности (крит, заморозка, игнор защиты) |
| `Models/Goblin.cs`, `Skeleton.cs`, `Mage.cs` | враги из таблицы задания |
| `Models/Boss.cs` | босс = раса врага × множители + бонусы |
| `Models/Item.cs`, `Weapon.cs`, `Armor.cs`, `HealthPotion.cs` | предметы |
| `Logic/Dice.cs` | генератор случайных чисел (все шансы) |
| `Logic/EnemyFactory.cs`, `ItemFactory.cs` | создание случайных врагов, боссов, предметов |
| `Logic/CombatService.cs` | расчёт урона в бою |
| `Logic/GameLog.cs` | журнал событий |
| `Logic/Game.cs` | ход игры: этажи, события, очерёдность ходов |
| `Pages/MenuPage`, `GamePage`, `GameOverPage` | меню, игра, конец игры |

## Картинки

Картинки в ПР12 — значки эмодзи (Noto Emoji, лицензия OFL). Фотографии в ПР9 и ПР10 взяты с Wikimedia Commons (свободные лицензии):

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
