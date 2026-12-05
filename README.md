# Warehouse Management API

REST API для керування складами, товарами та категоріями. Проєкт побудований на ASP.NET Core 10, PostgreSQL та EF Core за принципами Clean Architecture.

## Предметна область та відповідність вимогам

Основна сутність — **товар на складі**. Кожен товар належить одному складу, але може одночасно належати до кількох категорій. Категорії можуть використовуватися багатьма товарами.

| Роль із завдання | Реалізація в проєкті | Призначення |
|---|---|---|
| Main entity | `Item` | Товар із назвою, описом, датами, складом і характеристиками |
| Group entity | `Category` | Категорія товарів, наприклад «Електроніка» |
| Link entity | `ItemCategory` | Зв'язок товару з категорією; складений PK `ItemId + CategoryId`, без окремого Id |
| Attachment entity | `ItemAttachment` | Завантажений файл/зображення товару |
| Attributes value object | `ItemAttributes` | Необов'язкові SKU, одиниця виміру, вага та виробник; зберігаються одним `jsonb` стовпцем |
| Додаткова сутність | `Warehouse` | Склад із назвою й адресою; один склад містить багато товарів |

Таким чином у базі є п'ять persisted entities: `Warehouse`, `Item`, `Category`, `ItemCategory` та `ItemAttachment`. Для всіх сутностей застосовуються strongly-typed IDs на базі `Guid`. Усі дати зберігаються в UTC.

## Технології

- .NET 10, ASP.NET Core Controllers;
- Clean Architecture: `Domain`, `Application`, `Infrastructure`, `Api`;
- MediatR 12.x для CQRS;
- FluentValidation із MediatR pipeline behaviour;
- LanguageExt (`Option<T>`, `Either<L, R>`);
- EF Core 10, Npgsql та PostgreSQL;
- `jsonb` для `ItemAttributes` через `OwnsOne(...).ToJson(...)`;
- Swagger UI у Development;
- xUnit, WebApplicationFactory, Testcontainers.PostgreSql та FluentAssertions для інтеграційних тестів.

MediatR використано у версії 12.4.1, щоб не вимагати ліцензійний ключ для версій 13+.

## API endpoints

| Метод | Маршрут | Призначення |
|---|---|---|
| `POST` | `/warehouses` | Створити склад |
| `GET` | `/warehouses` | Отримати всі склади |
| `GET` | `/warehouses/{id}` | Отримати склад за Id |
| `POST` | `/categories` | Створити категорію |
| `GET` | `/categories` | Отримати всі категорії |
| `GET` | `/categories/{id}` | Отримати категорію за Id |
| `GET` | `/items` | Список товарів зі складами, категоріями, характеристиками та вкладеннями; підтримує `?warehouseId={id}` |
| `POST` | `/items` | Створити товар із переліком Id категорій і необов'язковими характеристиками |
| `PUT` | `/items` | Оновити товар (Id передається в body) та синхронізувати категорії в транзакції |
| `PUT` | `/items/{id}` | Та сама операція з Id у маршруті |
| `DELETE` | `/items/{id}` | Видалити товар, зв'язки та вкладення |
| `POST` | `/items/{id}/images` | Завантажити зображення товару (`multipart/form-data`, поле `file`) |

### Приклад створення складу

```http
POST /warehouses
Content-Type: application/json

{
  "name": "Центральний склад",
  "address": "м. Київ, вул. Промислова, 1"
}
```

### Приклад створення категорії

```http
POST /categories
Content-Type: application/json

{
  "name": "Електроніка"
}
```

### Приклад створення товару

```http
POST /items
Content-Type: application/json

{
  "title": "Ноутбук Lenovo ThinkPad",
  "description": "Робочий ноутбук для офісу",
  "warehouseId": "00000000-0000-0000-0000-000000000000",
  "categoryIds": ["00000000-0000-0000-0000-000000000000"],
  "quantity": 12.5,
  "attributes": {
    "sku": "LAP-001",
    "unit": "шт.",
    "weight": 1.45,
    "manufacturer": "Lenovo"
  }
}
```

У прикладах UUID — це Id, які потрібно підставити з відповідей API на створення складу та категорії.

## Запуск локально

Потрібні .NET 10 SDK та Docker.

1. Запустити PostgreSQL:

```bash
docker compose up -d database
docker compose ps
```

Перед запуском API переконайтеся, що контейнер `warehouse-postgres` має стан `healthy`.

Або еквівалентною командою:

```bash
docker run --name warehouse-postgres -p 5432:5432 \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=4321 \
  -e POSTGRES_DB=warehouse_db -d postgres:17-alpine
```

2. Запустити API з кореня репозиторію:

```bash
dotnet restore warehouse-management-api.sln
dotnet run --project src/Api/Api.csproj
```

Міграції EF Core застосовуються автоматично під час старту застосунку. У Development Swagger UI доступний за адресою `https://localhost:7100/swagger` або `http://localhost:5100/swagger`.

Рядок підключення та шлях для файлів задаються в `src/Api/appsettings.json`. Для локальної розробки там є тестові значення за замовчуванням; реальні production-секрети в репозиторій додавати не потрібно.

## Запуск тестів

Для інтеграційних тестів Docker має бути запущений. Тести самостійно піднімають окремий PostgreSQL-контейнер через Testcontainers і не використовують локальну базу даних.

```bash
dotnet test warehouse-management-api.sln
```

Тестова фабрика підміняє реальний сервіс сповіщень in-memory реалізацією. Перед/після кожного тесту дані очищаються, тому тести не залежать один від одного.

## Публікація у GitHub

Після розпакування проєкту створи порожній репозиторій на GitHub, а потім виконай із кореня проєкту:

```bash
git remote add origin https://github.com/<your-account>/<your-repository>.git
git push -u origin main
```

У локальній історії вже є окремі коміти за шарами реалізації. Поточні коміти створені під нейтральним автором `Project Author <project-author@example.com>`. `git config user.name` та `git config user.email` змінюють автора лише для нових комітів; щоб прив'язати вже створену історію до власного акаунта, її потрібно переписати до публікації (наприклад, через interactive rebase).

## Архітектура

- `src/Domain` — сутності, strongly-typed IDs та value object;
- `src/Application` — MediatR commands/handlers, FluentValidation validators, LanguageExt errors та інтерфейси репозиторіїв/сервісів;
- `src/Infrastructure` — EF Core DbContext, configurations, міграції, репозиторії, транзакції, файлове сховище та stub notification service;
- `src/Api` — controllers, DTO, middleware для `ValidationProblemDetails`, конфігурація DI, CORS та Swagger;
- `tests/Api.Tests.Integration` — інтеграційні сценарії;
- `tests/Tests.Common` — WebApplicationFactory, базовий клас тестів і test doubles;
- `tests/Tests.Data` — фабрики тестових даних.
