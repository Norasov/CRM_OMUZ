# Education CRM — Frontend

React 19 + Vite 6. Интерфейс на таджикском и русском (переключатель ТҶ / РУ вверху).

## Запуск

Нужен **Node.js 20 или новее** (`node -v`).

```powershell
cd frontend
npm install          # один раз
npm run dev          # http://localhost:5173
```

Backend должен работать на `http://localhost:5207` (`dotnet run` в папке `WebAPI`).
Адрес API меняется в файле `.env` (скопируйте `.env.example` → `.env`):

```
VITE_API_URL=http://localhost:5207/api
```

Порт `5173` уже разрешён в CORS (`WebAPI/appsettings.json → Cors:AllowedOrigins`).

Вход по умолчанию: `admin` / `admin123`.

## Структура

```
src/
  api/client.js        axios: адрес API, JWT в каждом запросе, 401 → выход
  api/endpoints.js     все запросы к backend (по модулям)
  auth/AuthContext.jsx вход/выход, текущий пользователь, роли
  i18n/                tg.js, ru.js — все тексты интерфейса
  components/          Layout (меню), Modal, Toast, таблица, пагинация, бейджи
  pages/               по одной странице на экран
  utils/               форматирование дат/денег, дни недели, хуки загрузки
```

## Экраны и роли

| Экран | Admin | Manager | Mentor |
|---|---|---|---|
| Панель (дашборд) | ✅ | ✅ | |
| Лиды, Студенты, профиль студента | ✅ | ✅ | |
| Курсы | ✅ | ✅ | просмотр |
| Устоды | ✅ | просмотр | |
| Группы, состав группы | ✅ | ✅ | просмотр |
| Расписание | ✅ | ✅ | ✅ |
| Посещаемость | ✅ отмечает | просмотр | ✅ отмечает свои группы |
| Оплаты, Должники | ✅ | ✅ | |
| Пользователи | ✅ | | |
| Профиль, смена пароля | ✅ | ✅ | ✅ |

Ссылка из письма «Забыли пароль» открывает `/reset-password?email=...&token=...`.

## Что ждёт backend

**`GET /api/dashboard`** (раунд 2, Ismatov) пока нет. Пока его нет, панель сама считает
цифры из других endpoint-ов и показывает об этом подсказку. Когда endpoint появится,
он должен вернуть `GenericResponse` с таким `data`:

```json
{
  "activeStudents": 12,
  "activeGroups": 4,
  "monthIncome": 2900,
  "debtorsCount": 8,
  "newLeadsThisMonth": 6
}
```

Тогда подсказка исчезнет сама, менять фронтенд не нужно.

## Сборка для продакшена

```powershell
npm run build        # результат в папке dist/
```
