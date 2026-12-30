#!/usr/bin/env python3
"""check_pine.py — эвристический линтер Pine Script для этого репозитория.

ЭТО НЕ КОМПИЛЯТОР: Pine компилируется только в TradingView Pine Editor
(чеклист: docs/pine-guide.md). Линтер ловит структурные проблемы до этого шага.

Проверки:
  error: нет/неверна pragma //@version=6; имя файла не kebab-case;
         объявление не соответствует каталогу (strategy/indicator/library).
  warn:  strategy() без commission_value / slippage / initial_capital;
         не найден явный риск-инпут; calc_on_every_tick=true;
         lookahead_on без [1]; смешение табов и пробелов.
  info:  файл-заглушка (только комментарии); lookahead_on с [1]; TODO/FIXME.

Использование:
  python3 tools/check_pine.py --all            # всё дерево pine/
  python3 tools/check_pine.py path/a.pine ...

Коды возврата: 0 — ошибок нет; 1 — есть error (warn/info на код не влияют).
"""

from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path

SEV_ERROR, SEV_WARN, SEV_INFO = "error", "warn", "info"

ROOT = Path(__file__).resolve().parent.parent
PINE_DIR = ROOT / "pine"

# Каталог → ожидаемое объявление скрипта (docs/conventions.md).
DIR_TO_DECL = {
    "strategies": "strategy",
    "indicators": "indicator",
    "libraries": "library",
}


def is_placeholder(lines: list[str]) -> bool:
    """Заготовка: нет ни одной строки кода (только pragma и комментарии)."""
    code = [line for line in lines if line.strip() and not line.strip().startswith("//")]
    return not code


def lint_strategy_decl(text: str) -> list[tuple[str, int, str]]:
    """Обязательные элементы strategy() — docs/pine-guide.md."""
    problems: list[tuple[str, int, str]] = []
    for attr in ("commission_value", "slippage", "initial_capital"):
        if not re.search(rf"\b{attr}\s*=", text):
            problems.append(
                (SEV_WARN, 0, f"strategy(): не найден {attr} — бэктест без него недостоверен")
            )
    if not has_risk_input(text):
        problems.append(
            (SEV_WARN, 0, 'не найден явный риск-инпут (группа "Риск" или инпут риска/стопа)')
        )
    if re.search(r"\bcalc_on_every_tick\s*=\s*true", text):
        problems.append(
            (SEV_WARN, 0, "calc_on_every_tick=true меняет поведение live относительно бэктеста")
        )
    return problems


def has_risk_input(text: str) -> bool:
    if re.search(r"group\s*=\s*[\"']Риск", text):
        return True
    for m in re.finditer(r"input\.\w+\s*\(", text):
        tail = text[m.start(): m.start() + 300]
        if re.search(r"[\"'][^\"']*(риск|risk|стоп|stop|sl)[^\"']*[\"']", tail, re.IGNORECASE):
            return True
    return False


def lint_repaint(text: str) -> list[tuple[str, int, str]]:
    """Анти-паттерны репейнтинга в request.security."""
    if not re.search(r"\blookahead_on\b", text):
        return []
    confirmed = re.search(r"lookahead_on[^\n]*\[\s*1\s*\]|\[\s*1\s*\][^\n]*lookahead_on", text)
    if confirmed:
        return [
            (SEV_INFO, 0, "lookahead_on с [1]: это паттерн подтверждённого бара старшего ТФ? Добавить комментарий")
        ]
    return [
        (SEV_WARN, 0, "lookahead_on без [1] — репейнт; используйте expr[1] или lookahead_off")
    ]


def lint_style(lines: list[str], placeholder: bool) -> list[tuple[str, int, str]]:
    if placeholder:
        return []
    problems: list[tuple[str, int, str]] = []
    code_lines = [
        (i + 1, line)
        for i, line in enumerate(lines)
        if line.strip() and not line.strip().startswith("//")
    ]
    has_tab = any(re.match(r"\t", line) for _, line in code_lines)
    has_space = any(line.startswith(" ") for _, line in code_lines)
    if has_tab and has_space:
        problems.append((SEV_WARN, 0, "смешение табов и пробелов в отступах"))
    for lineno, line in code_lines:
        m = re.search(r"\b(TODO|FIXME)\b", line)
        if m:
            problems.append((SEV_INFO, lineno, f"заметка {m.group(1)} в коде"))
    return problems


def lint_file(path: Path) -> list[tuple[str, int, str]]:
    problems: list[tuple[str, int, str]] = []
    try:
        text = path.read_text(encoding="utf-8-sig")
    except OSError as exc:
        return [(SEV_ERROR, 0, f"файл не читается: {exc}")]
    lines = text.splitlines()

    # 1. pragma версии
    if not lines or not lines[0].startswith("//@version="):
        problems.append((SEV_ERROR, 1, "первая строка должна быть //@version=6"))
    else:
        m = re.match(r"//\s*@version\s*=\s*(\d+)", lines[0])
        if not m:
            problems.append((SEV_ERROR, 1, "первая строка должна быть //@version=6"))
        elif m.group(1) != "6":
            problems.append(
                (SEV_ERROR, 1, f"Pine v{m.group(1)} устарел — нужен v6 (миграция: docs/pine-guide.md)")
            )

    # 2. именование файла
    stem = path.stem
    if not re.fullmatch(r"[a-z0-9]+(-[a-z0-9]+)*", stem):
        problems.append((SEV_ERROR, 0, f"имя файла «{stem}» не kebab-case (docs/conventions.md)"))

    placeholder = is_placeholder(lines)

    # 3. соответствие каталога типу скрипта
    decl = DIR_TO_DECL.get(path.parent.name)
    if decl:
        if placeholder:
            problems.append((SEV_INFO, 0, "заготовка без кода — содержательные проверки пропущены"))
        else:
            if not re.search(rf"^\s*{decl}\s*\(", text, re.MULTILINE):
                problems.append(
                    (SEV_ERROR, 0, f"нет объявления {decl}(...), ожидаемого в pine/{path.parent.name}/")
                )
            else:
                if decl == "strategy":
                    problems.extend(lint_strategy_decl(text))
                problems.extend(lint_repaint(text))

    # 4. стиль
    problems.extend(lint_style(lines, placeholder))
    return problems


def display_path(path: Path) -> str:
    try:
        return str(path.resolve().relative_to(ROOT))
    except ValueError:
        return str(path)


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(
        description="Эвристический линтер Pine Script (не компилятор — см. docs/pine-guide.md)."
    )
    parser.add_argument("--all", action="store_true", help="проверить все *.pine в каталоге pine/")
    parser.add_argument("files", nargs="*", help="конкретные .pine-файлы")
    args = parser.parse_args(argv)

    if args.all:
        if not PINE_DIR.is_dir():
            print("Каталог pine/ не найден", file=sys.stderr)
            return 1
        files = sorted(PINE_DIR.rglob("*.pine"))
    else:
        files = [Path(p) for p in args.files]

    if not files:
        print("Нет .pine-файлов для проверки.")
        return 0

    counts = {SEV_ERROR: 0, SEV_WARN: 0, SEV_INFO: 0}
    for path in files:
        for sev, lineno, message in lint_file(path):
            counts[sev] += 1
            loc = f"{display_path(path)}:{lineno}" if lineno else display_path(path)
            print(f"{loc}: {sev.upper()}: {message}")

    print(
        f"\nИтог: {len(files)} файл(ов): "
        f"{counts[SEV_ERROR]} error, {counts[SEV_WARN]} warn, {counts[SEV_INFO]} info"
    )
    return 1 if counts[SEV_ERROR] else 0


if __name__ == "__main__":
    sys.exit(main())
