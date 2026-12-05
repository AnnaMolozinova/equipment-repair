# Система заявок на ремонт оборудования участка

**Студент:** Молозинова Анна
**Группа:** ТРИС-3-23

**Стек:** Vue 3 + ASP.NET Core + PostgreSQL

## Документы
- Заявка на тему: docs/project-proposal.md
- Требования: docs/lab-01-requirements.md
- Архитектура: docs/architecture.md
- Модель данных: docs/data-model.md
- API-контракт: docs/api-contract.md
- Матрица требований: docs/requirements-matrix.md

## Что нужно для запуска
- Установленный PostgreSQL (база данных course_tickets).
- .NET SDK 8.0 или новее.
- Node.js (LTS версия).

## Настройка бэкенда
Перед первым запуском нужно прописать пароль от базы в user-secrets (чтобы он не попал в Git):
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Database=course_tickets;Username=postgres;Password=твой_пароль"

Потом применяем миграции (создаем таблицы и добавляем пользователей):
dotnet ef database update

## Как запустить
Открываем два терминала.

В первом (бэкенд):
cd backend
dotnet run
Сервер будет на http://localhost:5000. Документация (Scalar) — http://localhost:5000/scalar/v1.

Во втором (фронтенд):
cd frontend
npm install
npm run dev
Открываем http://localhost:5173.

## Учебные логины
- Диспетчер: dispatcher / Passw0rd!
- Инженер: engineer / Passw0rd!

Пароли в базе лежат в виде хеша BCrypt, в открытом виде их нет.

## API
- POST /api/tickets — создать заявку
- GET /api/tickets — список
- GET /api/tickets/{id} — одна заявка
- PATCH /api/tickets/{id}/assignee — назначить исполнителя
- PATCH /api/tickets/{id}/status — сменить статус