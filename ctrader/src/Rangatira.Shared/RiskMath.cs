namespace Rangatira.Shared;

/// <summary>
/// Чистая математика риск-менеджмента. Без зависимостей от cAlgo.API —
/// только числа, чтобы логику можно было покрыть юнит-тестами.
/// </summary>
public static class RiskMath
{
    /// <summary>
    /// Объём позиции (в единицах актива) при заданном риске:
    /// riskMoney = equity × riskPercent / 100;
    /// volume = riskMoney / (stopLossPips × pipValuePerUnit),
    /// где pipValuePerUnit — стоимость одного пипа для объёма 1 юнит
    /// (в cTrader это Symbol.PipValue).
    /// Результат НЕ нормализован: шаг объёма применяется платформой отдельно
    /// (Symbol.NormalizeVolumeInUnits с округлением вниз, чтобы не превысить риск).
    /// </summary>
    public static double VolumeForRisk(double equity, double riskPercent, double stopLossPips, double pipValuePerUnit)
    {
        if (equity <= 0)
            throw new ArgumentOutOfRangeException(nameof(equity), equity, "Должен быть положительным.");
        if (riskPercent is <= 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(riskPercent), riskPercent, "Ожидается процент в диапазоне (0; 100].");
        if (stopLossPips <= 0)
            throw new ArgumentOutOfRangeException(nameof(stopLossPips), stopLossPips, "Дистанция стопа в пипах должна быть положительной.");
        if (pipValuePerUnit <= 0)
            throw new ArgumentOutOfRangeException(nameof(pipValuePerUnit), pipValuePerUnit, "Должна быть положительной.");

        var riskMoney = equity * riskPercent / 100.0;
        return riskMoney / (stopLossPips * pipValuePerUnit);
    }

    /// <summary>Дистанция стопа в пипах из ценовой дистанции.</summary>
    public static double PipsFromPriceDistance(double priceDistance, double pipSize)
    {
        if (priceDistance <= 0)
            throw new ArgumentOutOfRangeException(nameof(priceDistance), priceDistance, "Должна быть положительной.");
        if (pipSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(pipSize), pipSize, "Должен быть положительным.");

        return priceDistance / pipSize;
    }

    /// <summary>Ценовая дистанция из пипов (обратная к <see cref="PipsFromPriceDistance"/>).</summary>
    public static double PriceFromPips(double pips, double pipSize)
    {
        if (pips <= 0)
            throw new ArgumentOutOfRangeException(nameof(pips), pips, "Должны быть положительными.");
        if (pipSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(pipSize), pipSize, "Должен быть положительным.");

        return pips * pipSize;
    }
}
