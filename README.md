# Планировщик походов (HikePlanner)

Итоговый проект 4 курса: кроссплатформенное приложение на **.NET MAUI** для подготовки походов —
маршрут, снаряжение и команда в одном месте. Данные в прототипе **фейковые** (в памяти),
сеть не требуется.

| | |
|---|---|
| **Стек** | .NET 8, .NET MAUI 8, C# 12, XAML, MVVM, Shell-навигация, DI |
| **Платформы** | Windows · Android · iOS · Mac Catalyst |
| **Экраны** | 10 страниц, 14 экранов/состояний из макета |
| **Демо-доступ** | `lisbycuny98@outlook.com` / `pohod123` |

## Что реализовано

- **Аккаунт:** вход и регистрация с валидацией, баннер ошибки, «глаз» для пароля, выход.
- **Походы:** список карточек со статусом, датами, участниками и полосой готовности; пустое состояние; pull-to-refresh.
- **Поход:** обложка, статус, район и три блока — маршрут, снаряжение, участники.
- **Снаряжение:** чек-лист из 24 предметов (общее/личное), отметка пересчитывает прогресс, добавление предмета.
- **Команда:** роли, статусы «Подтверждён / Приглашён», приглашение по ссылке, отзыв приглашения.
- **Создание похода:** мастер из трёх шагов (основное → маршрут → команда и чек-лист) и экран успеха.
- **Профиль:** статистика, настройки-заглушки, демо-режим пустого списка, выход.

## Скриншоты

| Главный экран | Поход | Снаряжение |
|---|---|---|
| ![Мои походы](Docs/screens/05_trips.png) | ![Поход](Docs/screens/07_trip_details.png) | ![Снаряжение](Docs/screens/08_gear.png) |

Ещё скриншоты — в папке [`Docs/screens`](Docs/screens), макеты 14 экранов — в [`Docs/prototype`](Docs/prototype).

## Как запустить

```bash
# Windows
dotnet build -f net8.0-windows10.0.19041.0
dotnet run   -f net8.0-windows10.0.19041.0

# Android (эмулятор или устройство)
dotnet build -f net8.0-android
dotnet run   -f net8.0-android

# iOS / Mac Catalyst — на macOS
dotnet build -f net8.0-maccatalyst
```

Требуется .NET SDK 8 и рабочая нагрузка MAUI: `dotnet workload install maui`.

> На Windows проект собирается как self-contained и запускается без MSIX-пакета
> (`WindowsPackageType=None`), поэтому Windows App Runtime устанавливать не нужно.

## Структура

```
HikePlanner/
├── Models/        Trip, GearItem, TripMember, RoutePoint, User, GearTemplates, Ru
├── Services/      FakeAuthService, TripStore, AppSession, ValidationRules
├── ViewModels/    10 ViewModel'ей (MVVM, ObservableObject + RelayCommand)
├── Views/         10 XAML-страниц (Welcome, Login, Register, Trips, TripDetails, Gear, Members, CreateTrip, Success, Profile)
├── Controls/      InputField, ProgressTrack, BottomNav, SettingsRow
├── Mvvm/          ObservableObject, RelayCommand, AsyncRelayCommand, BaseViewModel, ServiceHelper
├── Handlers/      BorderlessControls — стилизация нативных полей ввода
├── Resources/     Colors.xaml, Styles.xaml, шрифты, иконка, сплэш
└── Docs/          паспорт проекта, презентация, скриншоты, макеты
```

Навигация: корневые маршруты Shell `//welcome`, `//login`, `//trips`, `//create`, `//profile`
и push-маршруты `TripDetailsPage`, `GearPage`, `MembersPage`, `SuccessPage`, `RegisterPage`.
Параметры передаются через `IQueryAttributable` (`tripId`).

## Документы проекта

| Документ | Файл |
|---|---|
| Паспорт проекта (Word) | [`Docs/Паспорт_проекта.docx`](Docs/Паспорт_проекта.docx) |
| Паспорт проекта (PDF) | [`Docs/Паспорт_проекта.pdf`](Docs/Паспорт_проекта.pdf) |
| Паспорт проекта (Markdown) | [`Docs/Паспорт_проекта.md`](Docs/Паспорт_проекта.md) |
| Презентация (14 слайдов) | [`Docs/Презентация_проекта.pptx`](Docs/Презентация_проекта.pptx) |
| Кликабельный прототип (макеты) | [`Docs/prototype`](Docs/prototype) |

PDF презентации экспортируется из PowerPoint: «Файл → Экспорт → Создать PDF».

## Ограничения прототипа

Нет серверной части и БД (данные в памяти и сбрасываются при перезапуске), настоящей авторизации,
карт и push-уведомлений. Google-вход, карта маршрута и настройки профиля — заглушки.
