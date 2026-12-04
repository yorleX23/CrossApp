# CrossApp
Наскрізний проєкт з крос-платформного програмування.


## Предметна область: Склад
- **Сутності:** Product (товар).
- **Призначення:** Облік товарів на складі, реєстрація приходу та видачі, контроль залишків.
## Запуск
```bash
dotnet build
dotnet run --project src/Cli


## Лабораторна робота 2

### Порівняння режимів публікації
| RID | Режим | Розмір publish | Потрібен runtime |
| :--- | :--- | :--- | :--- |
| win-x64 | Self-contained | 72 МБ | Ні |
| win-x64 | Framework-dependent | 0.185 МБ| Так (.NET 10) |

- **Self-contained**: пакує застосунок разом із віртуальною машиною .NET Runtime та базовими бібліотеками. Застосунок повністю автономний, але займає багато місця на диску.
- **Framework-dependent**: містить лише скомпільований код застосунку та зовнішні залежності. Має компактний розмір, але потребує відповідної версії .NET Runtime на машині користувача.


## Лабораторна робота 3: Імпорт даних

### Формат файлу даних (`data/sample.csv`)
- **Кодування:** UTF-8
- **Роздільник колонок:** `;` (крапка з комою)
- **Заголовок:** присутній у першому рядку (`id;sku;name;unit;quantity`), ігнорується парсером
- **Коментарі:** рядки, що починаються з символу `#`, ігноруються

#### Структура колонок:
1. `Id` — текстовий ідентифікатор товару (наприклад, `P-001`)
2. `Sku` — артикул товару (обов'язкове поле)
3. `Name` — назва товару (обов'язкове поле)
4. `Unit` — одиниця вимірювання (`шт`, `кг`, `м` тощо)
5. `Quantity` — кількість, ціле невід'ємне число (`>= 0`)


## Лабораторна робота 4: Інваріанти
1. **Ідентифікатор, SKU та Назва не можуть бути порожніми.**
   - Метод: `Create`
   - Виняток: `ArgumentException`
2. **Кількість товару не може бути від'ємною при створенні.**
   - Метод: `Create`
   - Виняток: `ArgumentOutOfRangeException`
3. **Неможливо видати більше товару, ніж є на залишку.**
   - Метод: `Issue`
   - Виняток: `InvalidOperationException`

## Лабораторна робота 5: Сервісний шар
- **Інтерфейс сховища:** `ICatalogStore`
- **Реалізації сховища:** `InMemoryCatalogStore` (у пам'яті), `FileCatalogStore` (у файлі JSON)
- **Сервіс:** `CatalogService`
- **Запуск у пам'яті:** `dotnet run --project src/Cli`
- **Запуск із файлом:** `dotnet run --project src/Cli -- --file`


# Система управління складом (CrossApp) | Лабораторна робота №6

Консольний застосунок на C# .NET, який демонструє принципи багаторівневої архітектури, ізоляції доменної моделі та патерн Repository.

## Мета проєкту
Побудова надійного фундаменту програми, де бізнес-логіка повністю відділена від інтерфейсу користувача (консолі), а дані можуть зберігатися у різних джерелах без зміни основного коду.

## Основні компоненти
* **Доменна модель (`Product`):** Базова сутність, яка описує товар (Артикул, Назва, Одиниця виміру, Залишок).
* **Сховища даних (Stores):**
  * `InMemoryCatalogStore` — зберігає дані в оперативній пам'яті під час роботи програми.
  * `FileCatalogStore` — зберігає та читає дані з текстового файлу.
* **Розділення відповідальності:** Весь функціонал роботи з даними винесено в бібліотеку `Core`, а взаємодія з користувачем — у проєкт `Cli`.

## Структура проєкту
* **`src/Core/Domain/`** — Сутності (`Product`) та інтерфейси сховищ.
* **`src/Core/Stores/`** — Реалізація сховищ (`InMemoryCatalogStore`, `FileCatalogStore`).
* **`src/Core/SampleData.cs`** — Генерація базового набору товарів.
* **`src/Cli/Program.cs`** — Точка входу, клієнтська частина застосунку.

## Запуск
Перейдіть у корінь проєкту та виконайте команду:
dotnet run --project src/Cli


**README.md для Лабораторної роботи №7**

```markdown
# Аналітика складу (CrossApp) | Лабораторна робота №7

Розширення складської системи на C# .NET для генерації аналітичних звітів за допомогою технології LINQ to Objects.

## Мета проєкту
Реалізація аналізу списків товарів (фільтрація, сортування, групування) без використання ручних циклів, а також архітектурне відокремлення результатів звітів від доменної моделі.

## Основні компоненти
* **ReportService (LINQ):** Центральний сервіс у ядрі, що містить запити:
  * `Where` — фільтрація дефіцитних товарів.
  * `OrderBy/ThenBy` — стабільне сортування для топ-товарів.
  * `GroupBy` — групування за одиницею виміру.
  * `Sum/Average/Max` — агрегатні обчислення.
* **DTO (Data Transfer Object):** Класи `StockLine` та `GroupSummary`, які слугують безпечними "контейнерами" для передачі відфільтрованих даних у консоль, приховуючи справжню структуру `Product`.
* **Відкладене виконання (Lazy Evaluation):** Запити не виконуються до моменту їхньої матеріалізації (наприклад, виклику `ToList()`), що гарантує обробку найактуальніших даних.

## Структура проєкту
* **`src/Core/Reports/`** — DTO-моделі та сервіс генерації звітів `ReportService.cs`.
* **`src/Cli/Program.cs`** — Оновлений клієнт із меню (`switch`) для обробки різних команд звітів та форматованого виводу на екран.

## Інструкція із запуску (CLI)
Використовуйте наступні команди в корені проєкту для генерації конкретних звітів:

**Топ-5 товарів із найбільшими залишками:**
```bash
dotnet run --project src/Cli -- report-top


# Лабораторна робота №8: Асинхронне програмування та Unit-тестування (CrossApp)

Проєкт демонструє реалізацію асинхронного імпорту каталогу товарів із використанням концепцій `async/await`, підтримкою кооперативного скасування операцій через `CancellationToken`, розмежуванням технічних помилок і помилок бізнес-логіки (`DomainException`), а також повним покриттям доменної логіки модульними тестами на базі фреймворку `xUnit`.

---

## Реалізований функціонал

1. **Асинхронний імпорт товарів:**
   * Створено контракт `ICatalogImporter` та його реалізацію `JsonCatalogImporter`.
   * Читання файлу виконується через асинхронний потік (`FileStream` із прапорцем `useAsync: true`) та `JsonSerializer.DeserializeAsync`, що запобігає блокуванню потоків процесора під час операцій вводу-виводу (I/O).
2. **Кооперативне скасування операцій:**
   * Підтримка переривання імпорту за запитом через `CancellationToken`.
   * Перевірка токена скасування перед початком читання файлу та на кожній ітерації обробки записів (`ct.ThrowIfCancellationRequested()`).
3. **Обробка та розмежування помилок:**
   * Введено власний тип винятку `DomainException` для відхилення невалідних бізнес-даних або некоректного формату JSON без аварійного падіння застосунку.
   * Консольний застосунок окремо перехоплює `OperationCanceledException` (штатна відміна), `DomainException` (бізнес-помилки) та `FileNotFoundException` (технічні помилки файлової системи).
4. **Модульне тестування (xUnit):**
   * Створено окремий тестовий проєкт `tests/Core.Tests`, ізольований від консольного рівня.
   * Тести перевіряють інваріанти бізнес-логіки, коректність роботи звітів, збереження стану при помилках та поведінку системи при скасуванні операцій.

---

## Реалізовані додаткові завдання

* **Потоковий імпорт (`IAsyncEnumerable<Product>`):**
  У контракт `ICatalogImporter` та клас `JsonCatalogImporter` додано метод `LoadStreamAsync`. Метод повертає потік елементів через `yield return`, що дозволяє обробляти записи по черзі за допомогою конструкції `await foreach` у `CatalogService` без вивантаження всього масиву даних у оперативну пам'ять.
* **Зв'язані токени скасування (`CreateLinkedTokenSource`):**
  У `Program.cs` об'єднано сигнал скасування користувача (`Ctrl + C`) та локальний таймаут на 5 секунд. Операція переривається за першою з подій. Реалізовано юніт-тест `ImportAsync_Timeout_TriggersCancellation`, який перевіряє прапорці скасування й доводить спрацювання саме таймера.
* **Відображення прогресу (`IProgress<int>`):**
  Метод імпорту приймає опціональний інтерфейс `IProgress<int>`. Після валідації кожного товару відправляється відсоток завершеності (`progress.Report(percent)`), а шар CLI підписується на подію через екземпляр `Progress<int>` та виводить оновлення в консоль у реальному часі без порушення меж архітектури.
* **Збір метрик покриття коду тестами (Code Coverage):**
  Налаштовано генерацію звітів покриття через інструмент `XPlat Code Coverage`.

---

## Інструкція із запуску

### 1. Запуск модульних тестів
Щоб виконати всі модульні тести ядра:
```bash
dotnet test


2. Запуск імпорту в CLI
dotnet run --project src/Cli -- import


## Лабораторна робота №9: Конфігурація, кросплатформні шляхи та Secrets

У проєкті реалізовано завантаження налаштувань за допомогою `Microsoft.Extensions.Configuration` з підтримкою багатошарового перекриття (appsettings -> user-secrets -> environment variables -> CLI arguments), безпечне зберігання ключів та атомарний запис даних у форматі JSON.

### Таблиця конфігураційних ключів

| Ключ конфігурації | Значення за замовчуванням | Змінна середовища | Призначення |
| :--- | :--- | :--- | :--- |
| `EnvironmentName` | `Production` | `CROSSAPP_ENVIRONMENT` | Визначає профіль середовища для підвантаження `appsettings.{Env}.json` |
| `Storage:DataPath` | `data` | `CROSSAPP_Storage__DataPath` або `CROSSAPP_DATA_PATH` | Каталог для збереження файлу каталогу товарів |
| `Storage:FileName` | `items.json` | `CROSSAPP_Storage__FileName` | Назва файлу каталогу товарів |
| `Logging:LogLevel:Default`| `Information` | `CROSSAPP_Logging__LogLevel__Default` | Мінімальний рівень логування системи |
| `Warehouse:DefaultUnit` | `шт` | `CROSSAPP_Warehouse__DefaultUnit` | Базова одиниця вимірювання для новостворених товарів |
| `Integration:ApiKey` | *(відсутній у файлі)* | `CROSSAPP_Integration__ApiKey` | Секретний ключ інтеграції (читається з User Secrets або змінних ОС) |

### Приклади перевизначення конфігурації

* **Bash (Git Bash):**
  ```bash
  # Перевизначення каталогу даних
  CROSSAPP_DATA_PATH=custom_data dotnet run --project src/Cli -- export

  # Перевизначення вкладеного ключа через подвійне підкреслення
  CROSSAPP_Storage__FileName=custom_items.json dotnet run --project src/Cli -- export

  # Перевизначення секрету
  CROSSAPP_Integration__ApiKey=ci-test-key dotnet run --project src/Cli -- export


  ## Веб-API (Лабораторна робота №10)

RESTful веб-сервіс на базі **ASP.NET Core Minimal API** для управління каталогом товарів складу поверх доменного ядра `Core`.

### Запуск веб-сервера

dotnet run --project src/Api --urls http://localhost:5080

Після запуску в режимі Development доступні:

Інтерактивна документація (Scalar UI): http://localhost:5080/scalar/v1

Специфікація OpenAPI (JSON): http://localhost:5080/openapi/v1.json

Перевірка стану (Healthcheck): http://localhost:5080/health

Основні ендпоінти (/api/products)
GET /api/products?page=1&pageSize=20&search=... — отримання списку товарів із пагінацією та пошуком за назвою або артикулом ({ items, total }).

POST /api/products — створення нового товару (201 Created + заголовок Location, 400 Bad Request при помилках валідації FluentValidation, 409 Conflict при дублікаті SKU).

GET /api/products/low-stock?threshold=5 — отримання товарів із критичним залишком (quantity <= threshold).

GET /api/products/{id} — отримання товару за ідентифікатором (200 OK або 404 Not Found).

PUT /api/products/{id} — повне оновлення даних товару (200 OK, 400 Bad Request або 404 Not Found).

DELETE /api/products/{id} — видалення товару (204 No Content або 404 Not Found).

Приклади запитів (curl)
Створення товару (201 Created):


curl -i -X POST http://localhost:5080/api/products \
  -H "Content-Type: application/json" \
  -d '{"sku":"A-100","name":"Cement M400","unit":"bag","quantity":40}'


Перевірка валідації (400 Bad Request):
curl -i -X POST http://localhost:5080/api/products \
  -H "Content-Type: application/json" \
  -d '{"sku":"","name":"","unit":"","quantity":-1}'

Пагінація та пошук:
curl -i "http://localhost:5080/api/products?page=1&pageSize=10&search=Cement"

Запуск тестів (юніт-тести ядра та інтеграційні тести API)
dotnet test


## Постійне сховище на EF Core + SQLite (Лабораторна робота №11)

Веб-API переведено на збереження даних у реляційну базу даних **SQLite** за допомогою **Entity Framework Core** через окремий інфраструктурний шар `src/Infrastructure` (`EfCatalogStore`), без зміни наявних HTTP-маршрутів та доменного ядра `Core`.

### Конфігурація підключення до БД

Рядок підключення задається у файлі `src/Api/appsettings.json` (або через змінну оточення `ConnectionStrings__AppDb`):

```json
{
  "ConnectionStrings": {
    "AppDb": "Data Source=data/app.db"
  }
}
Відносний шлях до файлу БД автоматично перетворюється в абсолютний відносно ContentRootPath, а каталог data/ створюється автоматично при запуску. У режимі Development міграції застосовуються автоматично під час старту сервера (Database.Migrate()).

Команди для роботи з міграціями EF Core
Усі команди виконуються з кореневої директорії рішення:

Створення нової міграції:

Bash
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/Api
Застосування міграцій до бази даних (створення/оновлення таблиць):

Bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
Перегляд списку міграцій:

Bash
dotnet ef migrations list --project src/Infrastructure --startup-project src/Api
Як скинути базу даних
Щоб повністю очистити базу даних і перестворити схему з нуля:

Видалити БД через CLI-інструмент EF Core або вручну видалити файл src/Api/data/app.db (разом із тимчасовими файлами *.db-shm, *.db-wal, якщо вони існують):

Bash
dotnet ef database drop --force --project src/Infrastructure --startup-project src/Api
Заново застосувати міграції:

Bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api




# Лабораторна робота № 12 — Blazor-клієнт до власного API (Домен «Склад»)

Клієнтський вебзастосунок (`src/Web`) на базі **Blazor Web App (.NET 10)** для роботи з каталогом товарів складу через REST API (`src/Api`) без прямого доступу до бази даних SQLite та шару `Infrastructure`.

---

## 1. Режим виконання та архітектура (`src/Web`)

* **Обраний шаблон та режим:** Blazor Web App у режимі **Interactive Server** (`@rendermode InteractiveServer`).
* **Де виконується код:**
  * Увесь C#-код компонентів (`Products.razor`, `ProductEdit.razor`), логіка стану та HTTP-запити через типізований `ProductsApiClient` виконуються **на сервері `src/Web`** (порт `5090`).
  * Браузер виступає як тонкий клієнт і отримує точкові оновлення DOM у реальному часі через постійне WebSocket-з'єднання **SignalR**.
  * Оскільки запити до API (`http://localhost:5080`) виконуються між серверами (`server-to-server`), браузерний механізм CORS їх не блокує, проте політика CORS налаштована на боці `src/Api` для сумісності з Blazor WebAssembly та зовнішніми браузерними клієнтами.
* **Ізоляція шарів:** проєкт `src/Web` не містить посилань (`ProjectReference`) на `src/Infrastructure` та не має рядка підключення до БД — уся взаємодія відбувається виключно через HTTP/JSON-контракт.

---

## 2. Ключі конфігурації

У коді клієнта відсутні захардкоджені URL-адреси — усі адреси та дозволені джерела винесені в конфігураційні файли:

1. **`src/Web/appsettings.json`** — базова адреса REST API, яка зчитується під час реєстрації типізованого `AddHttpClient<ProductsApiClient>`:
   ```json
   {
     "Api": {
       "BaseUrl": "http://localhost:5080"
     }
   }
src/Api/appsettings.json — дозволений origin вебклієнта для політики CORS (AddCors + UseCors):

JSON
{
  "Cors": {
    "WebOrigin": "http://localhost:5090"
  }
}
3. Порядок запуску (два процеси та порти)
Для повноцінної роботи застосунку необхідно паралельно запустити два процеси у двох окремих терміналах із кореня рішення CrossApp:

Термінал 1 — запуск REST API (порт 5080):

Bash
dotnet run --project src/Api --urls http://localhost:5080
Термінал 2 — запуск Blazor-клієнта (порт 5090):

Bash
dotnet run --project src/Web --urls http://localhost:5090
Перевірка контракту API перед роботою в UI:

Bash
curl -s http://localhost:5080/api/products
Вебінтерфейс складу: http://localhost:5090/products

Документація API (Scalar UI): http://localhost:5080/scalar/v1

4. Реалізований основний функціонал (Варіант «Склад»)
Перегляд каталогу (/products):

Відображення стану завантаження (Завантаження...) та повідомлення при порожньому списку (Записів ще немає.).

Таблиця товарів складу (Артикул, Назва, Кількість, Од. виміру, Дії).

Особливість варіанта «Склад»: візуальне підсвічування рядків із критично малим залишком (Quantity <= 5) класом table-warning та бейджем Малий залишок.

Створення та редагування (/products/new, /products/{id}):

Єдина форма <EditForm> для додавання нового товару (POST /api/products) та редагування існуючого (PUT /api/products/{id}).

Клієнтська перевірка через DataAnnotationsValidator ([Required], [StringLength], [Range]) та відображення серверних помилок валідації (400 Bad Request / ValidationProblemDetails) біля відповідних полів.

Обробка збоїв та HTTP-статусів:

Коректне повідомлення користувачу при зупиненому або недоступному API (HttpRequestException).

Обробка 404 Not Found при переході на неіснуючий id та 409 Conflict при спробі створити дублікат артикула Sku.

5. Виконані додаткові завдання
У межах лабораторної роботи реалізовано 3 опційні завдання зі списку методичних вказівок:

Видалення записів із підтвердженням та динамічним оновленням списку (Завдання 1):

У Products.razor перед викликом DELETE /api/products/{id} викликається браузерне вікно підтвердження через JS Interop (IJSRuntime.InvokeAsync<bool>("confirm", ...)).

Після підтвердження запис видаляється на сервері, а таблиця оновлюється через SignalR без повного перезавантаження сторінки.

Пошук і сортування на стороні API (Завдання 2):

Пошук за назвою/артикулом (search) та вибір порядку сортування (sort: за артикулом, за назвою, за залишком за зростанням/спаданням) передаються з ProductsApiClient через query-параметри (GET /api/products?page=1&pageSize=100&search=...&sort=...).

Фільтрація та впорядкування виконуються безпосередньо в src/Api/Endpoints/ProductEndpoints.cs, а не в пам'яті браузера.

Скасування незавершених HTTP-запитів через CancellationTokenSource (Завдання 4):

У компоненті Products.razor реалізовано інтерфейс IDisposable та керування токеном CancellationTokenSource.

При кожному новому пошуку/сортуванні або при швидкому переході на іншу сторінку попередній незавершений HTTP-запит скасовується (cts?.Cancel()), що запобігає гонці запитів (race condition) і знімає зайве навантаження з API.


# CrossApp — Система складського обліку

Навчальний багатопроєктний застосунок на **.NET 8** для управління товарними запасами на складі (`Product`: артикул `Sku`, назва `Name`, одиниця виміру `Unit`, залишок `Quantity`).

---

## Архітектура та шари залежностей

Проєкт побудований за принципами чистої архітектури з однонапрямленими залежностями:


Web ──(HTTP/JSON)──▶ Api ──▶ Infrastructure ──▶ Core
                      │                          ▲
                      └──────────────────────────┤
Cli ─────────────────────────────────────────────┤
Core.Tests ──────────────────────────────────────┘
Api.Tests ───────────▶ Api

src/Core — ядро домену: сутність Product із бізнес-інваріантами, доменні винятки (DomainException), контракт сховища (ICatalogStore) та сервіси (CatalogService). Не має жодних залежностей від EF Core, ASP.NET чи інших шарів (захищено тестом-вартовим ArchitectureTests).

src/Infrastructure — шар доступу до даних: AppDbContext, міграції SQLite та реалізація EfCatalogStore. Залежить лише від Core.

src/Api — REST API (ASP.NET Core Minimal APIs): маршрути /api/v1/products, DTO та мапінг, валідація через FluentValidation, глобальна обробка помилок у форматі ProblemDetails (RFC 9457), документація OpenAPI / Scalar. Залежить від Core та Infrastructure.

src/Cli — консольний клієнт для роботи зі складом та експорту/звітів. Залежить від Core.

src/Web — клієнтський вебзастосунок на Blazor Interactive Server. Взаємодіє з бекендом виключно через типізований HTTP-клієнт (ProductsApiClient) без прямого доступу до БД.

tests/Core.Tests — модульні тести доменної логіки та архітектурний тест перевірки залежностей Core.

tests/Api.Tests — інтеграційні тести HTTP-контракту через WebApplicationFactory<Program>.

Структура репозиторію
Plaintext
CrossApp/
├── Directory.Build.props      # Глобальні налаштування компіляції, аналізатори та TreatWarningsAsErrors
├── .editorconfig              # Єдині правила форматування та стилю коду
├── CrossApp.sln               # Файл рішення
├── src/
│   ├── Core/                  # Доменна модель та інтерфейси
│   ├── Infrastructure/        # EF Core, SQLite, міграції
│   ├── Api/                   # Minimal API (/api/v1), ProblemDetails, валідація
│   ├── Cli/                   # Консольний клієнт
│   └── Web/                   # Blazor Web UI
└── tests/
    ├── Core.Tests/            # Модульні та архітектурні тести
    └── Api.Tests/             # Інтеграційні тести API
Запуск та перевірка
Вимоги
.NET 8 SDK

1. Збірка, стиль та тести

dotnet restore
dotnet format --verify-no-changes
dotnet build -warnaserror
dotnet test

2. Запуск Backend (API)

dotnet run --project src/Api
Базовий маршрут API: /api/v1/products

Health-check: GET /health

Інтерактивна документація (у режимі Development): /scalar/v1

3. Запуск Frontend (Web)
В окремому терміналі (при запущеному Api):


dotnet run --project src/Web
4. Запуск консольного клієнта (CLI)

dotnet run --project src/Cli -- report-top
Контракт API, помилки та версіонування
Формат помилок (ProblemDetails)
Усі помилки API повертаються в єдиному стандартному форматі application/problem+json (RFC 9457) із camelCase-іменуванням полів:

400 Bad Request — помилки валідації вхідних даних (ValidationProblemDetails із полем errors).

404 Not Found — сутність за вказаним ідентифікатором не знайдена.

409 Conflict — порушення доменних правил (наприклад, дублювання артикула Sku).

500 Internal Server Error — непередбачені збої (у Production без витоку StackTrace).

Політика версіонування (/api/v1)
Усі ендпоінти REST API мають префікс версії /api/v1/...:

Поточна версія v1 є стабільним контрактом для клієнтів (Web).

Зворотньо сумісні зміни (додавання необов'язкових полів або нових маршрутів) вносяться в межах v1.

При необхідності несумісних змін (breaking changes — видалення/перейменування полів DTO, зміна типів чи семантики відповідей) створюється нова гілка маршрутів /api/v2/..., а v1 позначається як застаріла (deprecated) і підтримується протягом перехідного періоду до повного переведення клієнтів.



# Запуск у Docker

Уся система (`Api` + `Web`) запакована у multi-stage Docker-образи на базі `mcr.microsoft.com/dotnet/aspnet:8.0` та запускається однією командою через Docker Compose.

### 1. Підготовка конфігурації
За замовчуванням використовуються стандартні порти та ім'я бази даних. За потреби скопіюйте шаблон `.env.example` у `.env` і змініть параметри:
```bash
cp .env.example .env
API_PORT — порт API на хості (за замовчуванням 8080).

WEB_PORT — порт Blazor-інтерфейсу на хості (за замовчуванням 5090).

DB_NAME — ім'я файлу SQLite у томі ./data (за замовчуванням app.db).

2. Основні команди керування
Збірка та запуск у фоновому режимі:

Bash
docker compose up --build -d
Перевірка стану контейнерів та перегляд логів:

Bash
docker compose ps
docker compose logs -f api
Зупинка контейнерів (дані БД у ./data зберігаються):

Bash
docker compose down
Повна зупинка з видаленням named volumes:

Bash
docker compose down -v
3. Доступ до сервісів та робота мережі
Web-інтерфейс (Blazor): http://localhost:5090

REST API: http://localhost:8080/api/v1/products

Health-check API: http://localhost:8080/health

Усередині мережі Docker Compose контейнер web звертається до бекенду за внутрішнім DNS-іменем сервісу http://api:8080 (передається через змінну середовища Api__BaseUrl).

Міграції БД: виконуються автоматично при старті контейнера api через Database.Migrate() у Program.cs, а сам файл SQLite зберігається на хості в каталозі ./data через bind mount (./data:/app/data).

Якщо порт зайнятий на хості: змініть значення API_PORT або WEB_PORT у файлі .env (або ліву частину мапінгу ports у docker-compose.yml, наприклад "8081:8080") без перезбирання образів.


---

### Крок 3. Перевір `.gitignore` і зафіксуй коміт у гілці `feature/lab14`

1. Виконай `git status` і переконайся, що у списку нових файлів **НЕМАЄ** `.env` та `data/app.db` (мають бути лише `Dockerfile`, `Dockerfile.web`, `.dockerignore`, `.env.example`, `docker-compose.yml`, `data/.gitkeep`, `src/Api/Program.cs`, `.gitignore`, `README.md`)[cite: 2, 6, 8].
2. Закоміть і запуш гілку на GitHub:
   ```bash
   git add .
   git commit -m "feat: containerize Api and Web with Docker Compose and persistent SQLite"
   git push -u origin feature/lab14
