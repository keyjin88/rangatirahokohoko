// Шаблон cBot — скопировать в ctrader/src/Robots/<Имя>/<Имя>.cs и переименовать
// класс по названию стратегии (PascalCase). Правила: docs/ctrader-guide.md.
using cAlgo.API;
using cAlgo.API.Indicators;
using Rangatira.Shared;

namespace Rangatira.Robots;

// <Имя> = имя проекта = имя .algo. Имена параметров — как в spec.md.
[Robot(AccessRights = AccessRights.None)]
public class YourRobot : Robot
{
    // ── Риск (обязательная группа) ──
    [Parameter("Риск на сделку, %", DefaultValue = 1.0, MinValue = 0.1, MaxValue = 5.0, Step = 0.1, Group = "Риск")]
    public double RiskPercent { get; set; }

    [Parameter("Stop Loss, pips", DefaultValue = 50.0, MinValue = 1.0, Group = "Риск")]
    public double StopLossPips { get; set; }

    [Parameter("RR (TP = SL × RR)", DefaultValue = 2.0, MinValue = 0.5, Step = 0.1, Group = "Риск")]
    public double RewardRiskRatio { get; set; }

    [Parameter("Максимум позиций", DefaultValue = 1, MinValue = 1, Group = "Риск")]
    public int MaxOpenPositions { get; set; }

    // TODO: параметры группы «Вход»/«Выход» из spec.md.

    private const string Label = "YourRobot";
    private MovingAverage _fast = null!;
    private MovingAverage _slow = null!;

    protected override void OnStart()
    {
        // TODO: инициализация индикаторов стратегии, например:
        // _fast = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 12);
        // _slow = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 26);
    }

    protected override void OnBar()
    {
        // Сигналы — только по ЗАКРЫТЫМ барам (аналог последнего бара Pine):
        // var fastPrev = _fast.Result.Last(1);
        // var slowPrev = _slow.Result.Last(1);

        if (Positions.FindAll(Label, SymbolName).Length >= MaxOpenPositions)
            return;

        // TODO: условие входа из spec.md, затем вход с SL/TP (в пипах):
        // var volume = NormalizeVolume();
        // ExecuteMarketOrder(TradeType.Buy, SymbolName, volume, Label,
        //     StopLossPips, StopLossPips * RewardRiskRatio);
    }

    /// <summary>Объём от риска: чистая математика → нормализация вниз по шагу символа.</summary>
    private double NormalizeVolume()
    {
        var raw = RiskMath.VolumeForRisk(Account.Balance, RiskPercent, StopLossPips, Symbol.PipValue);
        return Symbol.NormalizeVolumeInUnits(raw, RoundingMode.Down);
    }
}
