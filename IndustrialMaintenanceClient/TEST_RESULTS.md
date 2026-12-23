# Результаты проверки ЛР № 3

Проверка выполнена в Linux x64 с Node.js 24.24.0, npm 11.21.3, Angular 20.3, .NET SDK 10.0.100 и Chromium. Серверный проект собран из предоставленного архива IndustrialMaintenanceApi(1).zip; его исходный код не изменялся. Все изменения в ходе теста сохранялись во временную SQLite, а не в пользовательскую базу.

- Восстановление зависимостей клиента: npm install — успешно, lock-файл создан для повторяемой установки через npm ci.
- Production-сборка npm run build — успешно; строгие проверки TypeScript и Angular templates пройдены.
- Сборка оригинального API — успешно, 0 предупреждений и 0 ошибок.
- Angular dev-server запущен, прокси /api передаёт запросы на запущенный сервер .NET.
- Полный браузерный сценарий — успешно, все 23 операции API вернули успешные HTTP-ответы.
- Скриптовых ошибок браузера не обнаружено.
- Проверены desktop 1440 px и мобильный viewport 390 px.
- Проверка непосредственно на MacBook M1 не выполнялась в этой среде.
- В npm при установке выводилось предупреждение о deprecated транзитивной зависимости glob и настройке окружения http-proxy; сборка и сценарии выполнены успешно.

## Сценарии

- [x] Login validation, denied route, successful login
- [x] Search, status filter, card/table switch, sort
- [x] Equipment create, GET by ID, edit, form validation
- [x] Technician create, GET by ID, edit
- [x] Server dynamic priority Средний · 50 -> Критический · 90
- [x] Task CRUD, start, complete, cancel and delete
- [x] All four reports
- [x] Equipment and technician deletion
- [x] Mobile, session restore, logout, no browser script errors

## Зафиксированные успешные вызовы API

```text
Successful API operations: 23
DELETE /api/equipment/{id}
DELETE /api/tasks/{id}
DELETE /api/technicians/{id}
GET /api/equipment
GET /api/equipment/{id}
GET /api/reports/critical
GET /api/reports/equipment-summary
GET /api/reports/schedule
GET /api/reports/technician-workload
GET /api/tasks
GET /api/tasks/{id}
GET /api/technicians
GET /api/technicians/{id}
POST /api/equipment
POST /api/tasks
POST /api/tasks/{id}/cancel
POST /api/tasks/{id}/complete
POST /api/tasks/{id}/start
POST /api/technicians
PUT /api/equipment/{id}
PUT /api/equipment/{id}/condition
PUT /api/tasks/{id}
PUT /api/technicians/{id}

```
