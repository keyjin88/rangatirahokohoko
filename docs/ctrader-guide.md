# cTrader / cAlgo — правила

## Проект и сборка

- Официальный SDK — NuGet-пакет **`cTrader.Automate`** (Spotware); версия зафиксирована в `ctrader/Directory.Packages.props`. Целевая платформа — net10.0 (`ctrader/Directory.Build.props`); bundler пакета поддерживает только `net6.0` и `net10.0`.
- `dotnet build ctrader/cTrader.sln` → готовый `.algo` в `…/bin/Debug/net10.0/<Имя>.algo`. Установка в cTrader: открыть `.algo` (или Automate → импорт).
- `AlgoPublish=false` стоит глобально, чтобы сборка не копировала `.algo` в `~/Documents`; разовая публикация: `dotnet build … -p:AlgoPublish=true`.
- **Имя `.algo`** = имя папки-родителя проекта (bundler берёт его из `MSBuildProjectDirectory`; свойство `AlgoName` пакет 1.0.21 игнорирует). Поэтому каждый cBot кладём в одноимённую двойную папку: `ctrader/src/Robots/<Имя>/<Имя>/<Имя>.csproj` — как в официальном шаблоне cTrader для VS Code.
- **Важно:** библиотеки без алго-типов (`Rangatira.Shared`) обязаны иметь `<AlgoBuild>false</AlgoBuild>` — иначе сборка падает с «Assembly must contain algo type».
- Если встроенный компилятор cTrader ругается на сборку из SDK: Settings → Algo → выбрать .NET SDK compiler.

## Структура Robot

```csharp
[Robot(AccessRights = AccessRights.None)]
public class Name : Robot { … }
```

- Параметры: `[Parameter("Имя", DefaultValue = …, MinValue = …, MaxValue = …, Step = …, Group = "Риск")]` — имена как в spec.md.
- Жизненный цикл: `OnStart` — инициализация индикаторов; `OnBar` — торговая логика по закрытым барам; `OnTick` — только сопровождение (трейлинг, безубыток).
- `AccessRights.None` по умолчанию; полный доступ — с обоснованием в комментарии.

## Бары и индикаторы

- `OnBar` срабатывает на открытии нового бара → **последний закрытый бар — `Last(1)`**: `Bars.ClosePrices.Last(1)`, `_ema.Result.Last(1)`. `Last(0)` — формирующийся бар, в сигналах не использовать.
- Индикаторы: `Indicators.ExponentialMovingAverage(Bars.ClosePrices, period)` и т.п.
- Мультитаймфрейм: `MarketData.GetBars(TimeFrame.Hour)`; сигналы старшего ТФ — только на подтверждённых барах (аналог `expr[1]` в Pine).

## Исполнение и риск

- Объём — в юнитах актива, всегда нормализовать: `Symbol.NormalizeVolumeInUnits(rawVolume, RoundingMode.Down)`.
- Сырой объём от риска: `RiskMath.VolumeForRisk(Account.Balance, RiskPercent, slPips, Symbol.PipValue)`; `Symbol.PipValue` — стоимость 1 пипа для объёма 1 юнит в валюте счёта.
- Ордер: `ExecuteMarketOrder(TradeType.Buy, SymbolName, volume, label, slPips, tpPips)`; SL/TP — в пипах.
- Проверять `result.IsSuccessful`; ошибки — `Print(...)`.
- Контроль количества позиций: `Positions.FindAll(label, SymbolName)`.

## Бэктест в cTrader

- Automate → выбрать cBot → символ, ТФ, период → Run. В настройках бэктеста выставить спред и комиссию, эквивалентные Pine (`commission_value`), и тот же депозит.
- Оптимизация — вкладка Optimisation; диапазоны параметров брать из spec.md.

## Соответствие Pine → cTrader

| Pine | cTrader |
|---|---|
| закрытие бара | `OnBar` + `Last(1)` |
| `ta.ema(close, n)` | `Indicators.ExponentialMovingAverage(...).Result.Last(1)` |
| `strategy.equity` | `Account.Equity` (для риск-сайзинга — `Account.Balance`) |
| qty (контракты) | юниты + `NormalizeVolumeInUnits` |
| `strategy.exit` SL/TP | `slPips`/`tpPips` в `ExecuteMarketOrder` или `Position.Modify` |
| сессии `time(...)` | `Server.Time` + собственный фильтр |
