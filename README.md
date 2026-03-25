# ConsultingCRM.API

> Тестовое задание для позиции C#/.NET Backend Developer

Backend-ядро CRM-системы для управления проектами и задачами консалтинговой компании. Реализовано на ASP.NET Core 9 с использованием современных подходов к разработке.

---

## 📋 Оглавление

- [Технологии](#технологии)
- [Как запустить проект](#-как-запустить-проект)
- [База данных](#база-данных)
- [Документация (Swagger)](#-документация-swagger)
- [Архитектура](#архитектура)
---

## 🧩Технологии

| Технология | Назначение |
|------------|------------|
| ASP.NET Core 9 | Веб-фреймворк |
| Entity Framework Core | ORM |
| PostgreSQL | База данных |
| MediatR | CQRS |
| AutoMapper | Маппинг |
| FluentValidation | Валидация DTO |
| JWT Bearer | Аутентификация и авторизация |
| Hangfire | Фоновые задачи |
| Serilog |  Логирование |
| Swashbuckle Swagger | Документация |
| Docker | Контейнеризация |

---
## 🚀 Как запустить проект

### Требования

- **Docker Desktop**
- **Git**


### 1. Склонируйте репозиторий

```bash
git clone https://github.com/MeMaSyT/ConsultingCRM.API.git
```
### 2. Запустите контейнер в корне репозитория
```
docker compose up -d
```

---
## 💾База данных
<img width="531" height="501" alt="image" src="https://github.com/user-attachments/assets/c368c9f3-a920-4ebe-8a25-2cae01f6c192" />

- База данных запускается автоматически в docker.
- Миграции применяются автоматически при запуске API

Если в БД нет записей, то будут добавлены seed-данные.
### Seed-данные

| User | Email | Password | Role |
|------|-------|----------|------|
Admin | admin@test.ru| 123456 | Admin
Manager | manager@test.ru | 123456 | Manager
Executor | executor@test.ru | 123456 | Executor

| Project | 
|---------|
Тестовый проект 1
Проект N

| Task | Priority | Status | Deadline | Assignee | Creator | Project |
|------|----------|--------|----------|----------|---------|---------|
Сделать ... | Medium | InProgress | Сейчас + 1 день | Executor | Admin | Тестовый проект 1
Исправить ... | Critical | InProgress | Сейчас + 1 минута | Executor | Manager | Тестовый проект 1
Составить ... | Low | New | Сейчас + 10 дней | Executor | Manager | Проект N

> Сейчас - время добавления seed-данных (первый запуск API)

---
## 📖 Документация (Swagger)
Перейдите по адресу:
```
http://localhost:5000/swagger
```
<img width="1063" height="904" alt="image" src="https://github.com/user-attachments/assets/5b4f99d9-0f98-48d8-9568-19fb594a7451" />

### Аутентификация (на примере Admin)
1. Войдите в учетную запись
```json
  {
  "email": "admin@test.ru",
  "password": "123456"
  }
```
```json
{
  "success": true,
  "message": "Request completed",
  "data": {
    "userId": "11111111-1111-1111-1111-111111111111",
    "token": "TOKEN HERE",
    "role": "Admin"
  },
  "error": null
}
```
2. Скопируйте токен, нажмите зеленую кнопку Authorize, вставьте токен
<img width="648" height="286" alt="image" src="https://github.com/user-attachments/assets/b8bb2101-7967-44a6-b898-4c8a17ad05d6" />

3. Теперь можно пользоваться методами с авторизацией

### Вкладка Debug
Содержит метод <img width="543" height="47" alt="image" src="https://github.com/user-attachments/assets/c075d77f-9e4a-4371-a920-14ace65e1852" />

Позволяет быстро создать задачу, которая через 20 секунд будет считаться просроченной

### Консоль Hangfire
```
localhost:5000/hangfire
```

---
## 🧱Архитектура
Архитектура представляет собой многослойное решение (Clean Architecture). Api является лишь приёмником запросов, вся обработка информации происходит на слое Buisnes. Для бизнес логики был выбран CQRS подход.

### Почему был выбран CQRS: 
- Упрощение бизнес логики
- Разделение чтения и изменения данных (command / query)
- Легкость масштабирования
- Удобство добавления своих PipelineBehaviour
- Удобная структура кода

Реализована централизованная обработка ошибок с помощью Middleware.

Валидация происходит на уровне обработки команд MediatR.

Все ответы от API стандартизированы
```json
{
  "success": "true/false",
  "message": "...",
  "data": "...",
  "error": "..."
}
```

### Структура проекта: 
- API
  - Controllers (Эндпоинты API)
  - Extensions (Расширения API)
- Buisnes
  - Extensions (Расширения Buisnes)
  - Features (Бизнес логика каждой фичи)
    - Auth (Commands & Queries & Validators)
    - Project (Commands & Queries & Validators)
    - Task (Commands & Queries & Validators)
    - User (Commands & Queries & Validators)
  - Middlewares
  - PipelineBehaviours (Валидация command/query на ходу)
- Core
  - Abstractions
  - DTO (dto / requests / responces)
  - Entities
  - Enums
  - Results (MbResult / Кастомные ошибки)
  - Settings
- DataAccess
  - Configurations 
  - Extensions (Расширения DataAccess)
  - Migrations
  - Repositories
  - ConsultingCrmDbContext.cs
  - DbActivator.cs (Автомиграция + seed)
 
- Infrastructure (Дополнительные надстройки)
  - Auth
  - BackgroundServices
  - Extensions

### Компромисы при разработке
1. Облегченная аутентификация: Пароли хранятся в БД в незашифрованном виде
2. Одна БД для всего (данные / hangfire): Усложнение для MVP проекта
3. Отсутствие пагинации
4. Настроен только HTTP
5. Малое покрытие логирования

### Улучшения проекта в перспективе
1. Доработанная аутентификация
2. Разделение БД для разных нужд
3. Добавление пагинации
4. HTTPS подключение
5. Покрытие логами всего проекта
6. RabbitMQ для связи с другими сервисами
7. Тесты для проверки бизнес логики
8. Добавления кэширования через Redis для ускорения работы сервиса
9. Дополнительная бизнес логика
