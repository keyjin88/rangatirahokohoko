# AGENTS.md — правила агентской разработки

Проект **rangatirahokohoko** содержит торговые стратегии в двух исполнениях:

- **Pine Script v6** (`pine/`) — TradingView: прототипирование, индикаторы, бэктесты;
- **cBots для cTrader** (`ctrader/`) — C# / cAlgo API: исполнение, бэктест и оптимизация в cTrader.

Главный принцип: **одна логика — одна спека — две реализации.**

## Карта репозитория

| Путь | Назначение |
|---|---|
| `strategies/<slug>/spec.md` | ТЗ стратегии — единый источник правды |
| `strategies/<slug>/backtests/` | Отчёты бэктестов (`YYYY-MM-DD-<platform>.md`) |
| `pine/strategies/` | Стратегии Pine (`strategy(...)`) |
| `pine/indicators/` | Индикаторы Pine (`indicator(...)`) |
| `pine/libraries/` | Библиотеки Pine (`library(...)`) |
| `ctrader/src/Robots/<Name>/<Name>/` | cBots: проект вложен в одноимённую папку — она задаёт имя `.algo` |
| `ctrader/src/Rangatira.Shared/` | Чистая математика без cAlgo.API (+ юнит-тесты) |
| `templates/` | Шаблоны `.pine` / `.cs` / `.csproj` |
| `tools/check_pine.py` | Эвристический линтер Pine |
| `docs/` | Конвенции, гайды по платформам, workflow |

Приоритет источников при конфликте: `spec.md` → этот файл → `docs/*`.

## Команды проверки (обязательны перед завершением любой задачи)

| Что | Команда |
|---|---|
| Линт Pine | `python3 tools/check_pine.py --all` |
| Сборка cBots (→ `.algo`) | `dotnet build ctrader/cTrader.sln` |
| Тесты C# | `dotnet test ctrader/cTrader.sln` |

- `dotnet` может отсутствовать в PATH: он установлен в `/usr/local/share/dotnet/dotnet`; версия SDK зафиксирована в `ctrader/global.json`.
- Pine **локально не компилируется**: линтер — только эвристики; финальная проверка компиляции — вручную в TradingView Pine Editor (чеклист в `docs/pine-guide.md`).

## Чеклист новой стратегии

1. `strategies/<slug>/spec.md` из шаблона `docs/strategy-spec.template.md` (slug — kebab-case).
2. `pine/strategies/<slug>.pine` по шаблону `templates/pine-strategy.template.pine`; правила — `docs/pine-guide.md`.
3. `python3 tools/check_pine.py --all` — ошибок нет; каждый оставленный warning объяснён.
4. Пользователь компилирует и бэктестит в TradingView → отчёт в `strategies/<slug>/backtests/`.
5. Порт в `ctrader/src/Robots/<Slug>/` по `templates/robot.template.*` и `docs/ctrader-guide.md`; общая математика — в `Rangatira.Shared` + юнит-тесты.
6. `dotnet build` и `dotnet test` — зелёные.
7. Пользователь бэктестит в cTrader → отчёт сверки с TradingView (`docs/workflow.md`, допуск ±5% по ключевым метрикам).

Правки логики существующей стратегии проходят тот же круг: спека → Pine → cBot → сверка. Правка кода без обновления spec.md считается багом.

## Жёсткие правила

1. Pine — всегда `//@version=6`.
2. Риск-параметры обязательны в обеих реализациях: риск на сделку (%), SL, TP (или RR). Объём позиции считается от риска и дистанции стопа, не фиксированный.
3. Никаких секретов в репо: ключей API, токенов, паролей. `.env*` в gitignore.
4. По умолчанию — только бэктест и демо-счёт. Код для live-исполнения — только по явному заданию пользователя.
5. cBot: `AccessRights = AccessRights.None` по умолчанию; повышенные права — с обоснованием в комментарии.
6. NuGet-зависимости: только `cTrader.Automate` и тестовый стек (xunit). Новые — после явного обсуждения.
7. Результаты бэктестов не выдумывать: метрики — только из отчётов пользователя или артефактов бэктеста.
8. Git: не переписывать историю, не пушить без явной команды; коммиты — по конвенции `docs/conventions.md`.

## Стиль

- Файлы `.pine` — kebab-case; C# — PascalCase; комментарии на русском, идентификаторы на английском.
- Имена параметров стратегии совпадают во всех трёх местах: spec.md ↔ Pine inputs ↔ `[Parameter]` cBot.
- Подробности: `docs/conventions.md`.
