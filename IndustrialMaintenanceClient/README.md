# Лабораторная работа № 3 — клиентская часть

**Дисциплина:** Технологии кроссплатформенной разработки

**Тема:** Разработка приложения для планирования и обслуживания промышленного оборудования с динамически изменяемым приоритетом.

Клиент на Angular 20.3 взаимодействует с уже реализованным Web API (ЛР № 2) через HTTP. Данные не дублируются в браузере: Angular отправляет запросы серверу, ASP.NET Core выполняет бизнес-правила и сохраняет изменения в SQLite. Приоритет вычисляется сервером, а клиент отображает полученные значения.

## Требования

- .NET 10 SDK для существующей серверной части.
- Node.js 22.12+ (ветка 22) или Node.js 24 LTS; npm включён в Node.js.
- Visual Studio Code. Рекомендуемое расширение Angular Essentials: https://marketplace.visualstudio.com/items?itemName=johnpapa.angular-essentials.

Проверка:

```bash
node -v
npm -v
dotnet --version
```

Если Node.js ещё не установлен: https://nodejs.org/en/download/. Глобально устанавливать Angular CLI не требуется: в проекте есть локальная версия CLI, которая запускается через npm.

## Запуск на MacBook

Распакуйте архив: папка IndustrialMaintenanceClient должна находиться рядом с папкой IndustrialMaintenanceApi. Серверный проект уже есть в вашей лабораторной № 2. Серверные файлы в этот архив не дублируются, поскольку изменения в API не нужны.

Терминал № 1:

```bash
cd "/Users/romansluncenko/Desktop/кроссплатформы/crossplatform/IndustrialMaintenanceApi"
dotnet run
```

Дождитесь `Now listening on: http://localhost:5080`. Swagger остаётся доступен по http://localhost:5080/swagger.

Терминал № 2 (если архив распакован непосредственно в папку кроссплатформы):

```bash
cd "/Users/romansluncenko/Desktop/кроссплатформы/IndustrialMaintenanceClient"
npm ci
npm start
```

Откройте http://localhost:4200. Оба терминала должны продолжать работать. Использовать другой терминал для команд или остановить сервер сочетанием Ctrl+C.

### Учебная авторизация

Логин: `operator@maintenance.local`

Пароль: `Demo1234!`

Можно нажать «Заполнить тестовые данные», затем «Войти». Форма проверяет email, обязательные поля, длину пароля и соответствие учебной учётной записи. AuthGuard блокирует маршруты до входа. Состояние учебной сессии сохраняется в sessionStorage; выход удаляет его.

**Важно:** это демонстрационная авторизация интерфейса для выполнения требования учебного задания. Существующий Web API из ЛР № 2 не имеет эндпоинта аутентификации. Клиентский AuthGuard не защищает сам API, учётная запись не является секретом. Для производственной системы нужно реализовать серверную аутентификацию и авторизацию, например ASP.NET Core Identity / токены и серверные политики доступа. Реальные пароли в этом проекте не используются.

### HTTP-прокси

Angular использует относительные URL /api/... и встроенный прокси dev-server (proxy.conf.json), который перенаправляет запросы на http://localhost:5080. Поэтому изменения CORS в серверном проекте не требуются. Для отдельного production-развёртывания нужно настроить обратный прокси /api на серверную часть и fallback маршрутов SPA.

### Сборка

```bash
npm ci
npm run build
```

Результат сборки: dist/industrial-maintenance-client/browser. Установленные зависимости, кэш и результаты сборки в Git не добавляются.

## Выполнение задания

| Требование | Реализация |
|---|---|
| Header, SVG-логотип, footer, menu | AppComponent, встроенный векторный логотип |
| Форма авторизации и валидация | LoginComponent, Reactive Forms, AuthService, AuthGuard |
| Таблица с сортировкой и карточки | DataListComponent, переключение вида, сортировка по столбцам |
| Фильтрация и поиск | Поиск по значениям полей, статус/доступность, сброс фильтров |
| Добавление и редактирование с валидацией | EntityEditorComponent, отдельные FormGroup, проверка обязательных полей, диапазонов и дат |
| Роутинг | Angular Router, routerLink, routerLinkActive, router-outlet, canActivate |
| Связь с серверной частью | HttpClient, типизированный ApiService, 23 операции |
| Динамический приоритет | Значения priorityScore и priority из Web API, обновление после изменения состояния/задачи |

## Покрытие API

| HTTP | Маршрут | Интерфейс |
|---|---|---|
| GET | /api/equipment | Список оборудования |
| GET | /api/equipment/{id} | Просмотр, загрузка формы |
| POST | /api/equipment | Добавить оборудование |
| PUT | /api/equipment/{id} | Изменить |
| PUT | /api/equipment/{id}/condition | Состояние |
| DELETE | /api/equipment/{id} | Удалить |
| GET | /api/technicians | Список специалистов |
| GET | /api/technicians/{id} | Просмотр, загрузка формы |
| POST | /api/technicians | Добавить специалиста |
| PUT | /api/technicians/{id} | Изменить |
| DELETE | /api/technicians/{id} | Удалить |
| GET | /api/tasks | Список задач |
| GET | /api/tasks/{id} | Просмотр, загрузка формы |
| POST | /api/tasks | Добавить задачу |
| PUT | /api/tasks/{id} | Изменить запланированную задачу |
| POST | /api/tasks/{id}/start | Начать |
| POST | /api/tasks/{id}/complete | Завершить |
| POST | /api/tasks/{id}/cancel | Отменить запланированную задачу |
| DELETE | /api/tasks/{id} | Удалить задачу, если не в работе |
| GET | /api/reports/schedule | План обслуживания |
| GET | /api/reports/critical | Критические задачи |
| GET | /api/reports/equipment-summary | Сводка оборудования |
| GET | /api/reports/technician-workload | Загрузка специалистов |

При ошибках HTTP клиент показывает сообщение сервера (ProblemDetails), а не выдаёт ложное сообщение об успехе. Ограничения на удаление связанных сущностей, нагрузку специалистов и переходы статусов остаются в доменной модели/сервисах Web API.

## Структура

```text
src/app/
  core/
    api.service.ts
    auth.service.ts
    models.ts
  pages/
    entity-page.component.ts/.html
    login.component.ts/.html
    reports.component.ts/.html
  shared/
    data-list.component.ts/.html
    entity-editor.component.ts/.html
    presentation.ts
  app.component.ts/.html
  app.config.ts
  app.routes.ts
src/styles.css
proxy.conf.json
package.json
package-lock.json
angular.json
```

## Демонстрация

1. Попытаться войти с пустыми полями; показать валидацию и корректный вход.
2. Открыть оборудование. Переключать «Таблица» / «Карточки», менять сортировку, фильтр состояния и вводить поиск.
3. Создать оборудование; открыть данные по ID; изменить название или расположение.
4. Создать доступного специалиста с лимитом задач.
5. Создать задачу для этого оборудования и специалиста. Открыть её, изменить описание.
6. В оборудовании нажать «Состояние», установить «Неисправно» и простой 24 часа. Вернуться к задачам и увидеть возросший приоритет (если он уже равен 100, дальнейший рост невозможен). Для демонстрации используйте новое оборудование с критичностью 4.
7. Начать задачу, затем завершить. Создать ещё одну и отменить.
8. Открыть четыре отчёта, проверить значения.
9. Удалить созданные задачи, затем оборудование и специалиста. Если объект связан с другой записью, сервер может запретить удаление.
10. Выйти, попытаться перейти к защищённому маршруту.

## Вопросы для защиты

**Что отвечает за взаимодействие с сервером?** ApiService (HttpClient). Компонент не обращается к базе данных и не вычисляет бизнес-приоритет.

**Что такое Reactive Forms?** Формы с моделью FormGroup/FormControl в TypeScript и синхронной проверкой Validators; перед сохранением проверяется valid/invalid.

**Что такое dependency injection?** Angular создаёт сервисы с providedIn: 'root', компонент получает их через inject(). ASP.NET Core использует DI для сервисов и DbContext.

**Для чего router-outlet?** Это место, куда Angular Router подставляет компонент выбранного маршрута без полного обновления страницы.

**Что такое DTO?** TypeScript-интерфейсы описывают точные структуры запросов и ответов API. Интерфейс проверяет типы при сборке, а сервер валидирует фактический JSON.

**Как работает сортировка?** Массив отображаемых строк фильтруется через filter и сортируется через sort. Числа и даты сортируются по исходным числовым значениям, а строки через localeCompare.

**Где рассчитывается приоритет?** На сервере, с учётом критичности оборудования, поломки, простоя, срока и статуса работ. Клиент отображает priority и priorityScore.

**Зачем прокси?** Браузер отправляет запрос на тот же origin Angular dev-server; прокси передаёт его API. Не требуется ослаблять ограничения CORS.

## GitHub

Из папки с распакованным клиентом:

```bash
cd "/Users/romansluncenko/Desktop/кроссплатформы"
rsync -av --exclude=node_modules/ --exclude=dist/ --exclude=.angular/ --exclude=out-tsc/ --exclude=.git/ --exclude=.DS_Store IndustrialMaintenanceClient/ crossplatform/IndustrialMaintenanceClient/
cd crossplatform
git status
git add IndustrialMaintenanceClient/
git --no-pager diff --cached --stat
git commit -m "Lab 3: Implement Angular maintenance client"
git push origin main
```

Предыдущие проекты MvcMovie и IndustrialMaintenanceApi остаются в репозитории. Изменять сервер или переинициализировать Git не нужно.
