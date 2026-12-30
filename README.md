# rangatirahokohoko

Торговые стратегии в двух исполнениях:

- **Pine Script v6** — TradingView: прототип, индикаторы, бэктест;
- **cBots для cTrader** (C# / cAlgo API) — исполнение и оптимизация.

Принцип: одна логика — один источник правды (`strategies/<имя>/spec.md`) — две реализации (`pine/` и `ctrader/`).

## Структура

```
├── AGENTS.md                 # правила агентской разработки (начинать здесь)
├── docs/                     # конвенции, гайды по Pine и cTrader, workflow
├── strategies/<slug>/        # spec.md + backtests/ по каждой стратегии
├── pine/                     # strategies/ indicators/ libraries/
├── ctrader/                  # решение .NET: Robots/, Rangatira.Shared/, tests/
├── templates/                # шаблоны .pine / .cs / .csproj
└── tools/check_pine.py       # эвристический линтер Pine
```

## Быстрые команды

```bash
# dotnet может отсутствовать в PATH — он установлен в /usr/local/share/dotnet
export PATH="$PATH:/usr/local/share/dotnet"

python3 tools/check_pine.py --all     # линт всех Pine-файлов
dotnet build ctrader/cTrader.sln      # сборка cBots (.algo в bin/)
dotnet test  ctrader/cTrader.sln      # юнит-тесты общей математики
```

Pine Script локально не компилируется — финальная проверка компиляции выполняется вручную в TradingView (чеклист: [docs/pine-guide.md](docs/pine-guide.md)).

## Статус

- Обвязка агентской разработки создана; CI (GitHub Actions) — линт Pine + сборка/тесты .NET.
- Эталонная стратегия: **AV Sweep Scalp v1.13** — `pine/strategies/av-sweep-scalp.pine` (свип-стратегия; исходная настройка — золото M5, сейчас используется на BTC M15); спека — `strategies/av-sweep-scalp/spec.md`; cTrader — следующий шаг, причёсывание готового решения.

Для агентов: начать с [AGENTS.md](AGENTS.md). Конвенции: [docs/conventions.md](docs/conventions.md).

## Лицензия

Лицензия не выдана — **все права сохранены**. Код доступен для просмотра и изучения; использование, копирование и распространение — только с разрешения автора.
