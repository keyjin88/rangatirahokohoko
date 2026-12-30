# Описание для TradingView (EN)

- **Полный текст** ниже — для диалога публикации скрипта (Publish → Description) и поля описания на странице скрипта. Plain text с переносами строк: TradingView в этом поле не рендерит markdown-таблицы.
- **Короткая версия** в конце — для параметра `description=` в `strategy()`, если решите вшить её в код.
- Актуально для v1.14; при смене версии и логики обновлять этот файл в том же коммите.

<!-- ─────────── НАЧАЛО ТЕКСТА ДЛЯ ВСТАВКИ ─────────── -->

AV Sweep Scalp — liquidity sweep reversal strategy (v1.14).

WHAT IT DOES

The strategy trades failed breakouts ("sweeps"): price takes out a confirmed swing high/low (a stop hunt), then closes back through the level within a limited window. The entry is taken in the direction of the reclaim, only in agreement with a higher-timeframe trend filter.

HOW IT WORKS

1. Swings are pivots confirmed with 2 bars on each side. Once confirmed they never repaint.
2. Sweep: price pierces the swing level. The penetration depth must fall between Min and Max ATR thresholds — deeper moves are treated as breakdowns and invalidate the level, shallower ones count as noise.
3. Reclaim: within N bars the price must close back through the level. The reclaim candle must close in the trade direction's half of its range and stay within a maximum ATR range.
4. Direction filter: the higher timeframe (M15 by default) must close above (long) or below (short) its EMA. Optionally the EMA must slope in the trade direction, and optionally price must be on the right side of an anchored London VWAP.
5. Session: signals fire only inside a London-based window set in the Europe/London timezone (DST is handled automatically).
6. Risk: the stop is placed behind the sweep's extreme tail plus an ATR buffer, or at a minimum ATR distance — whichever is farther. Trades whose stop distance exceeds the maximum ATR threshold are skipped. Take profit is set in R-multiples of the risk; once price travels the breakeven trigger, the stop moves to the entry price. After the actual fill, TP and the breakeven level are re-aligned to the real entry price.
7. One position at a time. Optional: flip on an opposite signal, and label repeat signals while a trade is open.

EXECUTION AND REPAINTING

Signals are evaluated on bar close only; orders fill at the next bar open with stop loss and take profit already defined. There is no repainting: confirmed pivots, closed higher-timeframe bars, bar-close signals.

INPUTS

- Sweep: min/max sweep depth (ATR), bars allowed for the reclaim, max entry-candle range (ATR), close-position share, ATR period.
- Direction: higher timeframe, EMA length, EMA slope on/off, VWAP side filter on/off, manual pause, session filter on/off, session window, VWAP anchor.
- Risk: volume, stop buffer (ATR), min/max stop distance (ATR), take profit (R), breakeven trigger (R), reverse on opposite signal, repeat signals.

RECOMMENDED USE

One set of defaults works on gold (XAUUSD) M5 and Bitcoin M15; the strategy itself is timeframe-agnostic — every threshold is ATR-normalized. For honest backtests set a realistic spread and broker commission, and check slippage: it is a constant in ticks, so adjust it in the strategy Properties for instruments with a different tick size.

ALERTS

Alert conditions are available for long, short, repeat and breakeven events.

DISCLAIMER

This script is provided for research and backtesting purposes. It is not financial advice. Always test on a demo account before considering live use.

<!-- ─────────── КОНЕЦ ТЕКСТА ДЛЯ ВСТАВКИ ─────────── -->

## Короткая версия (для `description=` в `strategy()`)

Liquidity sweep reversal strategy: confirmed swing levels, ATR-normalized sweep depth and reclaim window, higher-timeframe EMA bias with optional London VWAP and session filters. Stop behind the sweep tail, TP in R-multiples, breakeven after a fixed R-move, levels re-aligned to the actual fill. No repainting — signals on bar close, entries on the next bar open. One set of defaults works on XAUUSD M5 and BTC M15.
