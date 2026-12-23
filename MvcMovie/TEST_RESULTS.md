# Проверка проекта

Среда проверки: Linux x64, .NET SDK 10.0.100, EF Core 10.0.16, SQLite.

- dotnet restore — успешно.
- dotnet ef migrations add InitialCreate — успешно, миграция сгенерирована инструментом EF Core.
- dotnet build --no-restore — успешно, 0 предупреждений, 0 ошибок.
- Приложение запущено; начальная миграция применена на новой временной БД.
- HTTP-проверки выполнены через настоящий ASP.NET Core сервер, используя Python только как вспомогательный тестовый клиент. Запуск приложения не требует Python.
- Проверены локальные JS/CSS ресурсы, необходимые для страницы и проверки форм.
- Подтверждено сохранение новой записи после остановки и повторного запуска процесса с той же базой данных.

## Проверки CRUD

- [x] Initial movies and display annotations
- [x] Home
- [x] Welcome query parameters
- [x] Missing record is 404
- [x] Reject POST without antiforgery token
- [x] GET /Movies/Create
- [x] Antiforgery token on /Movies/Create
- [x] Invalid form is redisplayed
- [x] Invalid form does not insert data
- [x] GET /Movies/Create
- [x] Antiforgery token on /Movies/Create
- [x] Create redirects to list
- [x] Created movie in list
- [x] Row has a details link
- [x] Read by ID
- [x] GET /Movies/Edit/4
- [x] Antiforgery token on /Movies/Edit/4
- [x] Mismatched route and form IDs rejected
- [x] GET /Movies/Edit/4
- [x] Antiforgery token on /Movies/Edit/4
- [x] Update redirects to list
- [x] Updated price
- [x] GET /Movies/Delete/4
- [x] Antiforgery token on /Movies/Delete/4
- [x] GET Delete leaves row intact
- [x] GET /Movies/Delete/4
- [x] Antiforgery token on /Movies/Delete/4
- [x] Confirmed delete redirects
- [x] Deleted record is gone
- [x] Seed record unchanged

## Дополнительные проверки

- [x] Получение формы и antiforgery-токена.
- [x] Создание записи перед остановкой сервера.
- [x] Локальный Bootstrap CSS (HTTP 200).
- [x] Локальный jQuery (HTTP 200).
- [x] Локальный jQuery Validation (HTTP 200).
- [x] Локальный jQuery Validation Unobtrusive (HTTP 200).
- [x] Сохранение созданной записи при повторном запуске.

Графическая проверка в браузере на macOS не выполнялась в этой среде.

## Повторная проверка исправленной версии

- Сборка: 0 ошибок, 0 предупреждений.
- Сервер: LANG=ru_RU.utf8, LC_ALL=ru_RU.utf8, заголовок Accept-Language: ru-RU.
- Повторно пройдены все 30 проверок CRUD, валидации и маршрутизации.
- Граница 0.01 и 100000.00 принимается, 0.00 и 100000.01 отклоняются.
- Проверено, что некорректные цены не попадают в базу.
- Русская региональная настройка больше не вызывает исключение при обработке формы.
