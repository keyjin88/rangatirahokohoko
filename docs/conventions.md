# Конвенции

## Имена и структура

| Артефакт | Правило | Пример |
|---|---|---|
| Стратегия (slug) | kebab-case, латиница | `ema-cross-atr` |
| Папка стратегии | `strategies/<slug>/` | `strategies/ema-cross-atr/` |
| ТЗ | `strategies/<slug>/spec.md` | |
| Pine-файл | `pine/<тип>/<slug>.pine` | `pine/strategies/ema-cross-atr.pine` |
| cBot | проект `ctrader/src/Robots/<Slug>/<Slug>/`, класс = имя проекта | `EmaCrossAtr` |
| Отчёт бэктеста | `strategies/<slug>/backtests/YYYY-MM-DD-<platform>.md` | `2026-01-15-tradingview.md` |

Каталоги Pine по типу скрипта: `strategies` → `strategy(...)`, `indicators` → `indicator(...)`, `libraries` → `library(...)`. Линтер (`tools/check_pine.py`) проверяет соответствие.

## Версионирование стратегий

SemVer в шапке каждого `.pine` и в spec.md: `// Version: 1.2.0 (2026-01-15)`.

- **патч** — правки без изменения логики (рефакторинг, комментарии);
- **минор** — изменение параметров, фильтров, риск-настроек;
- **мажор** — изменение логики входа/выхода.

Changelog ведётся в шапке файла (список версий с датами и кратким описанием).

## Структура .pine-файла

1. Шапка-докблок: название, идея в 1–2 предложениях, версия, changelog.
2. Inputs: группы `group = "Риск"`, `group = "Вход"`, `group = "Выход"`; группа риска — первой.
3. Константы и хелперы.
4. Логика сигналов: булевы `longCondition` / `shortCondition`, считающиеся по закрытому бару.
5. Исполнение и сопровождение позиции.

## Структура cBot-проекта

- Один класс = один файл `<Имя>.cs`; имя класса = имя проекта = имя `.algo`.
- Переиспользуемая математика (риск, индикаторные расчёты без платформы) — в `ctrader/src/Rangatira.Shared/`: чистые функции без `cAlgo.API`, каждая покрыта юнит-тестами в `Rangatira.Shared.Tests`.
- Параметры — через `[Parameter(...)]` с `Group`; имена параметров совпадают с spec.md и Pine-версией.

## Коммиты и ветки

- Ветки: `<slug>-<кратко>` (например `ema-cross-atr-cbot-port`).
- Conventional commits с областью: `feat(pine):`, `feat(ctrader):`, `fix(ctrader):`, `docs:`, `test:`, `chore:`.
- spec.md изменяется в том же коммите, что и соответствующий код.

## Формат отчёта бэктеста

`strategies/<slug>/backtests/YYYY-MM-DD-<platform>.md`:

1. Условия: символ, таймфрейм, период, начальный депозит, комиссия/спред.
2. Метрики: Net Profit, Max Drawdown, Win Rate, Profit Factor, число сделок.
3. Выводы (1–3 пункта).
4. Ссылки на скрины/экспорты, если есть.
