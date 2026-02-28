# Codex Shop (ASP.NET Core + Vue)

Минимальный интернет-магазин:
- backend: ASP.NET Core Web API;
- frontend: Vue 3 (CDN, в `wwwroot/index.html`);
- БД через EF Core: SQL Server **или** PostgreSQL (переключение по конфигу).

## Запуск

1. Настройте строку подключения в `src/Shop.Api/appsettings.json`.
2. Выберите провайдер:
   - `DatabaseProvider: sqlserver`
   - `DatabaseProvider: postgres`
3. Запустите:

```bash
cd src/Shop.Api
 dotnet run
```

Приложение автоматически создаёт БД (EnsureCreated) и наполняет тестовыми товарами.

## API

- `GET /api/products` — список товаров
- `POST /api/orders` — создать заказ
- `GET /api/orders/{id}` — получить заказ

## Примечания

- Swagger доступен в Development-режиме.
- Для production лучше использовать миграции EF Core вместо `EnsureCreated()`.
