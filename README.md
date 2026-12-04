# GenealogyTree

**GenealogyTree** — это RESTful Web API, разработанный на платформе **ASP.NET Core (.NET 10)** и предназначенный для ведения базы данных персоналий с возможностью установления и хранения родственных связей.

Проект реализует базовые операции CRUD для сущности «Человек» (`Person`), а также содержит встроенный механизм проверки циклов при обновлении родительских связей, что позволяет избежать появления некорректных генеалогических древ.

## Основные возможности

- **Управление персоналиями**: создание, чтение, обновление и удаление записей о людях.
- **Родственные связи**: хранение информации об отце и матери для каждого человека.
- **Защита от циклов**: при обновлении данных выполняется проверка, предотвращающая ситуацию, когда человек становится собственным предком (прямым или косвенным).
- **Swagger / OpenAPI**: интерактивная документация API, доступная в режиме разработки.
- **Автоматическое создание БД**: при запуске приложения база данных создаётся автоматически (при использовании `EnsureCreated()`).

## Технологический стек

- **Платформа**: .NET 10 (ASP.NET Core)
- **ORM**: Entity Framework Core
- **База данных**: SQL Server (LocalDB)
- **Документация API**: Swagger / OpenAPI
- **Тестирование**: MSTest

## Структура проекта

    GenealogyTree/
    ├── GenealogyTree/               # Основной проект Web API
    │   ├── Controllers/             # API-контроллеры
    │   │   └── GenealogyController.cs
    │   ├── DB/                      # Работа с базой данных
    │   │   ├── Models/              # Модели данных (PersonData)
    │   │   └── GenealogyDBContext.cs
    │   ├── DTO/                     # Объекты передачи данных (PersonDTO)
    │   ├── Services/                # Бизнес-логика (GenealogyDBRepositoryService)
    │   ├── Program.cs               # Точка входа и конфигурация приложения
    │   └── appsettings.json         # Настройки (строка подключения)
    ├── GenealogyTests/              # Проект модульных тестов
    │   └── Test1.cs
    └── GenealogyTree.slnx           # Файл решения

## Начало работы

### Требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (или более поздняя версия)
- SQL Server LocalDB (обычно устанавливается вместе с Visual Studio)

### Запуск приложения

1. **Клонируйте репозиторий**:

        git clone https://github.com/anatoliy266/GenealogyTree.git
        cd GenealogyTree

2. **Настройте строку подключения**:

   Откройте файл `GenealogyTree/appsettings.json` и при необходимости измените строку подключения `DefaultConnection`. По умолчанию используется:

        "Server=(localdb)\\mssqllocaldb;Database=GenealogyTreeDB;Trusted_Connection=True;MultipleActiveResultSets=true"

3. **Запустите приложение**:

        dotnet run --project GenealogyTree

   После запуска в режиме разработки Swagger UI будет доступен по корневому адресу приложения (например, `https://localhost:5001`).

## API Endpoints

Все методы контроллера `GenealogyController` используют маршрут `api/[controller]/[action]`.

| Метод | Endpoint | Описание |
| :--- | :--- | :--- |
| **GET** | `/api/Genealogy/GetAllPersons` | Получить список всех персоналий |
| **GET** | `/api/Genealogy/AddPerson` | Добавить нового человека (параметры передаются в query string) |
| **GET** | `/api/Genealogy/UpdatePerson` | Обновить данные человека (ID и новые данные в query string) |
| **DELETE** | `/api/Genealogy/DeletePerson` | Удалить человека по ID (ID в query string) |

### Примеры запросов

**Добавление человека (AddPerson)**

    GET /api/Genealogy/AddPerson?Name=Иван&Age=30&Sex=Male&Birthday=1995-01-01T00:00:00Z

**Обновление человека (UpdatePerson)**

    GET /api/Genealogy/UpdatePerson?id=1&Name=Иван&Age=31&Sex=Male&Father=2&Mother=3

> **Важно**: При обновлении связей `Father` и `Mother` сервис выполняет проверку `CycleCheck`. Если установление новой связи приведёт к циклу в генеалогическом древе, обновление соответствующего поля будет проигнорировано.

##  Тестирование
Проект содержит модульные тесты (`GenealogyTests/Test1.cs`), которые проверяют корректность работы сервиса `GenealogyDBRepositoryService`:

- Создание, удаление и чтение персоналий.
- Обновление данных без нарушения целостности.
- Защита от создания циклических связей (например, когда отец становится потомком своего ребёнка).

Для запуска тестов выполните:

    dotnet test
