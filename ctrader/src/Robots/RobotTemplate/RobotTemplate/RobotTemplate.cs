using cAlgo.API;
using cAlgo.API.Indicators;
using Rangatira.Shared;

namespace Rangatira.Robots;

/// <summary>
/// Скелет cBot: риск-параметры + канонический паттерн работы по закрытым барам.
/// Торговая логики нет — заполняется по spec.md конкретной стратегии
/// (шаблон: templates/robot.template.cs, правила: docs/ctrader-guide.md).
/// </summary>
[Robot(AccessRights = AccessRights.None)]
public class RobotTemplate : Robot
{
    // Имена параметров должны совпадать со spec.md и Pine-версией (docs/workflow.md).
    // По умолчанию стратегия в этом классе не торгует: сигнальные блоки закомментированы.

    [Parameter("Риск на сделку, %", DefaultValue = 1.0, MinValue = 0.1, MaxValue = 5.0, Step = 0.1, Group = "Риск")]
    public double RiskPercent { get; set; }

    [Parameter("Stop Loss, pips", DefaultValue = 50.0, MinValue = 1.0, Group = "Риск")]
    public double StopLossPips { get; set; }

    [Parameter("RR (TP = SL × RR)", DefaultValue = 2.0, MinValue = 0.5, Step = 0.1, Group = "Риск")]
    public double RewardRiskRatio { get; set; }

    [Parameter("Максимум позиций", DefaultValue = 1, MinValue = 1, Group = "Риск")]
    public int MaxOpenPositions { get; set; }

    private const string Label = "RobotTemplate";

    protected override void OnStart()
    {
        // TODO: инициализация индикаторов конкретной стратегии, например:
        // _emaFast = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 12);
        // _emaSlow = Indicators.ExponentialMovingAverage(Bars.ClosePrices, 26);
    }

    protected override void OnBar()
    {
        // Сигналы — только по ЗАКРЫТЫМ барам: индексы Last(1), Last(2), …
        // Last(0) — формирующийся бар, в сигналах не используется (docs/ctrader-guide.md).

        if (Positions.FindAll(Label, SymbolName).Length >= MaxOpenPositions)
            return;

        // TODO: условие входа из spec.md, затем:
        // var volume = NormalizeVolume();
        // var result = ExecuteMarketOrder(TradeType.Buy, SymbolName, volume, Label,
        //     StopLossPips, StopLossPips * RewardRiskRatio);
        // if (!result.IsSuccessful)
        //     Print("Ошибка входа: {0}", result.Error);
    }

    /// <summary>Объём от риска: чистая математика → нормализация вниз по шагу символа.</summary>
    private double NormalizeVolume()
    {
        var raw = RiskMath.VolumeForRisk(Account.Balance, RiskPercent, StopLossPips, Symbol.PipValue);
        return Symbol.NormalizeVolumeInUnits(raw, RoundingMode.Down);
    }
}
