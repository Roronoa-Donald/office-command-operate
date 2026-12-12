<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/readme-editorial-dark.svg">
  <img src="assets/readme-editorial-light.svg" alt="cmd_op — give agents eyes on Office. The Office suite for AI agents: Word, Excel, and PowerPoint from one self-contained binary." width="100%">
</picture>

<p align="center">
  <a href="https://github.com/karlmoriaty/office-command-operate/releases"><img src="https://img.shields.io/github/v/release/karlmoriaty/office-command-operate?style=flat-square&label=release" alt="Release"></a>
  <a href="https://github.com/karlmoriaty/office-command-operate/stargazers"><img src="https://img.shields.io/github/stars/karlmoriaty/office-command-operate?style=flat-square&label=stars" alt="Stars"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-Apache--2.0-blue?style=flat-square" alt="License"></a>
  <a href="https://www.npmjs.com/package/cmd_op"><img src="https://img.shields.io/npm/v/cmd_op?style=flat-square&label=npm" alt="npm"></a>
  <a href="https://pypi.org/project/cmd-op-sdk/"><img src="https://img.shields.io/pypi/v/cmd-op-sdk?style=flat-square&label=pypi" alt="PyPI"></a>
  <a href="https://gitee.com/karlmoriaty_3a0f/office-command-operate"><img src="https://img.shields.io/badge/mirror-Gitee-c71d23?style=flat-square" alt="Gitee mirror"></a>
  <img src="https://img.shields.io/badge/platforms-Linux%20%7C%20Windows-555?style=flat-square" alt="Platforms">
  <a href="https://github.com/karlmoriaty"><img src="https://img.shields.io/badge/author-karlmoriaty-181717?style=flat-square&logo=github&logoColor=white" alt="Author"></a>
</p>

<p align="center"><b>English</b> · <a href="README_de.md">Deutsch</a> · <a href="README_fr.md">Français</a> · <a href="README_zh.md">中文</a> · <a href="README_ja.md">日本語</a> · <a href="README_ko.md">한국어</a></p>

<p align="center"><sub>
<a href="#showcase">Showcase</a> ·
<a href="#quick-start">Quick start</a> ·
<a href="#the-loop">The loop</a> ·
<a href="#what-makes-it-different">Why it's different</a> ·
<a href="#core-capabilities">Capabilities</a> ·
<a href="#for-ai-agents">AI agents</a> ·
<a href="#sdks">SDKs</a> ·
<a href="#command-reference">Commands</a> ·
<a href="#installation">Install</a> ·
<a href="#contributing">Contributing</a>
</sub></p>

---

cmd_op gives any AI agent full control of `.docx`, `.xlsx`, and `.pptx` — from a chat, a script, or another program. One open-source binary (Apache-2.0) that runs headless on Linux and Windows, needs no Microsoft Office, and answers every command with deterministic JSON.

> **What sets it apart is that the agent can see.** A built-in, high-fidelity rendering engine turns documents into HTML and PNG, so an agent can look at its own output, spot an overflowing title or an overlapping shape, and fix it — closing the *render → look → fix* loop without a human in between.


## Choose your path

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>Building an agent</b><br/>
<sub>Give it hands and eyes. One install wires the binary, the skill file, and MCP into Claude Code, Cursor, Copilot, and the rest.</sub><br/><br/>
<a href="#for-ai-agents">Agent setup →</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Writing automation</b><br/>
<sub>One CLI for every format, JSON in and JSON out. Script it, pipe it, or call it from Python and Node.</sub><br/><br/>
<a href="#quick-start">Quick start →</a> · <a href="#sdks">SDKs</a>
<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Just exploring</b><br/>
<sub>See what AI agents already build with it — decks, papers, and dashboards, no templates and no manual editing.</sub><br/><br/>
<a href="#showcase">Showcase →</a>
<br/><br/>
</td>
</tr>
</table>

---

<a name="showcase"></a>

<h2 align="center">Showcase</h2>

<p align="center">Every document below was created entirely by AI agents through cmd_op —<br/>
no templates, no manual editing.</p>

<p align="center"><b>Word</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/word1.gif" alt="cmd_op academic paper (Word)"></td>
<td width="33%"><img src="assets/showcase/word2.gif" alt="cmd_op project proposal (Word)"></td>
<td width="33%"><img src="assets/showcase/word3.gif" alt="cmd_op annual report (Word)"></td>
</tr>
</table>

<p align="center"><b>Excel</b></p>

<table>
<tr>
<td width="33%"><img src="assets/showcase/excel1.gif" alt="cmd_op budget tracker (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel2.gif" alt="cmd_op gradebook (Excel)"></td>
<td width="33%"><img src="assets/showcase/excel3.gif" alt="cmd_op sales dashboard (Excel)"></td>
</tr>
</table>

---

## Quick start

<p><sub>Zero to a live document in under a minute.</sub></p>

Install — one line, no runtime, no Office:

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

Create a deck and open the live preview:

```bash
cmd_op create deck.pptx

# Live preview → opens http://localhost:26315 and refreshes on every edit
cmd_op watch deck.pptx
```

In a second terminal, every edit lands in the browser instantly:

```bash
cmd_op add deck.pptx / --type slide --prop title="Hello, World!"
```

That's the whole loop. Every `add`, `set`, or `remove` refreshes the preview in real time, so the browser becomes your feedback surface.

## The loop

<p><sub>Render → look → fix, without a human in between.</sub></p>

<p align="center">
  <img src="assets/readme-loop.png" alt="The loop: the agent writes JSON, cmd_op renders HTML or PNG, the agent inspects the result and fixes it, retrying until it passes" width="100%">
</p>

Every other Office library hands the agent a blind API. cmd_op gives it eyes: `view html`, `view screenshot`, and `watch` render the real layout, so mistakes get caught by the agent itself — in CI, in Docker, on a server with no display.

---

## What makes it different

<p><sub>Six ideas that turn a blind library into a feedback loop.</sub></p>

<table>
<tr>
<td width="33%" valign="top">
<br/>
<b>It can see</b><br/><br/>
A built-in HTML / PNG renderer lets the agent inspect its own output and fix overflowing titles or overlapping shapes — headless, anywhere.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Deterministic JSON</b><br/><br/>
Every command speaks the same stable schema with structured error codes. No regex-scraped logs, no screen parsing.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Path-based addressing</b><br/><br/>
Every element has a stable path like <code>/slide[1]/shape[2]</code>. Agents navigate documents like a DOM — no XML namespaces.<br/><br/>
</td>
</tr>
<tr>
<td width="33%" valign="top">
<br/>
<b>Formulas that evaluate</b><br/><br/>
350+ Excel functions run on write and pivot tables are aggregated on disk. Read final values with no Office round-trip.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>Design once, fill many</b><br/><br/>
<code>merge</code> replaces <code>{{placeholders}}</code> from JSON, so production code fills N reports from one designed layout.<br/><br/>
</td>
<td width="33%" valign="top">
<br/>
<b>One self-contained binary</b><br/><br/>
The .NET runtime is embedded. No Office, no Python, no COM — just download, run, and call it from any language.<br/><br/>
</td>
</tr>
</table>

## Core capabilities

<p><sub>The detail behind the pitch — every item ships in the single binary.</sub></p>

### Rendering engine — the agent's eyes

A from-scratch, high-fidelity HTML renderer ships inside the binary. It covers shapes, charts (trendlines, error bars, waterfall, candlestick, sparklines), equations (OMML → LaTeX, rendered with KaTeX), 3D `.glb` models via Three.js, morph transitions, slide zoom, and shape effects. Per-page PNG screenshots are produced by piping the rendered HTML through a headless browser.

```bash
cmd_op view deck.pptx html -o /tmp/deck.html       # standalone file, assets inlined
cmd_op view deck.pptx screenshot -o /tmp/deck.png  # --page 1-N for a range
cmd_op watch deck.pptx                             # http://localhost:26315
```

> Without visualization, an agent generating slides is flying blind — it can read the DOM but can't tell whether the title overflows or two shapes overlap. Because rendering is built in, the loop works in CI, in Docker, and on a server with no display.

### PDF, diff, and a local HTTP API

Three delivery surfaces built on the same engine:

```bash
# PDF / print: built in (Chrome/Edge), exporter plugin wins when installed
cmd_op view deck.pptx pdf -o deck.pdf      # slide-native 13.33×7.5in pages
cmd_op view report.docx pdf -o report.pdf  # first-section page size

# Document comparison: line-level, sectioned by format
cmd_op diff v1.docx v2.docx                # exit 0 identical, 1 changed
cmd_op diff old.xlsx new.xlsx --json       # {format, identical, added, removed, sections[]}

# Visual regression: render both sides, compare pixels page by page
cmd_op diff baseline.pptx candidate.pptx --visual --max-diff-ratio 0.002 --out ./diff

# HTTP API for SDKs / workflow tools
cmd_op serve --port 26316
curl -s localhost:26316/healthz
curl -s -X POST localhost:26316/v1/exec \
  -d '{"args":["view","deck.pptx","stats"]}'   # -> {exit,stdout,stderr}
```

PDF export prints the exact HTML preview (hidden sidebars, one page per sheet/slide, `print-color-adjust: exact`), so what you see is what lands on paper. `diff` compares the same text model as `view text`, with xlsx rows and pptx slides as named sections; `--visual` switches to pixel comparison — per-page change ratio, clustered changed regions, and optional `diff.png` artifacts (unchanged content dimmed, changes in red) for review or CI gates.

`serve` is a **local integration surface**, not a production server: loopback-only by default, one command at a time, plain HTTP with no TLS or rate limiting, and any caller that can reach it can run any one-shot CLI command. Keep it on the same machine; for remote access use a reverse proxy with TLS and auth (see [`docs/commands/serve.md`](docs/commands/serve.md)).

### Formula & pivot engine

350+ Excel functions evaluate automatically on write — write `=SUM(A1:A2)`, `get` the cell, and the value is already there. Covers spilling dynamic arrays (`FILTER` / `SORT` / `UNIQUE` / `SEQUENCE` / `LET` / `LAMBDA` / `MAP`), `VLOOKUP` / `XLOOKUP` / `INDEX` / `MATCH`, financial and bond math (`XIRR` / `PRICE` / `YIELD` / `DURATION` / `COUPNUM`), statistical distributions and regression (`NORM.DIST` / `T.TEST` / `LINEST`), plus date and text functions.

Pivot tables are written as native OOXML from a source range, so Excel opens the file already aggregated:

```bash
cmd_op add sales.xlsx '/Sheet1' --type pivottable \
  --prop source='Data!A1:E10000' --prop rows='Region,Category' \
  --prop cols=Quarter --prop values='Revenue:sum,Units:avg' \
  --prop showDataAs=percentOfTotal
```

### Template merge — generate once, fill many

`merge` replaces `{{key}}` placeholders in `.docx`, `.xlsx`, or `.pptx` with JSON data — across paragraphs, table cells, shapes, headers, footers, and chart titles. The layout is designed once; production code fills it N times deterministically, with zero token cost per copy.

```bash
cmd_op merge invoice-template.docx out-001.docx --data '{"client":"Acme","total":"$5,200"}'
cmd_op merge q4-template.pptx q4-acme.pptx --data data.json
```

### Round-trip dump — learn from existing documents

`dump` serializes a whole document — or any subtree (one paragraph, table, slide, worksheet, styles, numbering, theme, settings) — into replayable batch JSON; `batch` replays it.

```bash
cmd_op dump existing.docx -o blueprint.json            # whole document
cmd_op dump existing.docx /body/tbl[1] -o table.json   # any subtree
cmd_op dump existing.xlsx /Sheet1 -o sheet.json        # one worksheet
cmd_op batch new.docx --input blueprint.json
```

### Resident mode & batch

For multi-step workflows, resident mode keeps the document in memory; batch mode applies many operations in one atomic pass.

```bash
# Resident mode — near-zero latency via named pipes
cmd_op open report.docx
cmd_op set report.docx /body/p[1]/r[1] --prop bold=true
cmd_op close report.docx

# Batch — atomic by default: any failed item rolls back the whole batch
cmd_op batch deck.pptx --commands '[{"op":"set","path":"/slide[1]/shape[1]","props":{"text":"Hi"}}]'

# Keep successful items even when others fail
cmd_op batch deck.pptx --input updates.json --best-effort --json

# Stop at the first failure instead of running the rest
cmd_op batch deck.pptx --input updates.json --stop-on-error --json
```

> [!IMPORTANT]
> **Reading the file with another tool? Flush first.** cmd_op's own reads (`get` / `query` / `view`) always see the latest edits, but a live resident defers the disk write. Before python-docx, openpyxl, Word, a renderer, or an uploader reads the file, run `cmd_op save report.docx` (keeps the resident warm) or `cmd_op close report.docx`. A live resident also auto-flushes shortly after idle (adaptive 2–10 s). For pipelines that read after every command, set `cmd_op_RESIDENT_FLUSH=each`. Full model: [docs → open / close](docs/commands/open.md).

### One command instead of a library stack

<details>
<summary>Same slide: ~50 lines of python-pptx → one command</summary>

<br/>

```python
from pptx import Presentation
from pptx.util import Inches, Pt
prs = Presentation()
slide = prs.slides.add_slide(prs.slide_layouts[0])
title = slide.shapes.title
title.text = "Q4 Report"
# ... 45 more lines ...
prs.save('deck.pptx')
```

```bash
cmd_op add deck.pptx / --type slide --prop title="Q4 Report"
```

</details>

### Three layers of control

Start simple, go deep only when needed.

| Layer | Purpose | Commands |
|-------|---------|----------|
| **L1 · Read** | Semantic views of content | `view` (text, annotated, outline, stats, issues, html, svg, screenshot) |
| **L2 · DOM** | Structured element operations | `get`, `query`, `set`, `add`, `remove`, `move`, `swap` |
| **L3 · Raw XML** | Direct XPath access — the universal fallback | `raw`, `raw-set`, `add-part`, `validate` |

```bash
# L1 — high-level views
cmd_op view report.docx annotated
cmd_op view budget.xlsx text --cols A,B,C --max-lines 50

# L2 — element-level operations
cmd_op query report.docx "run:contains(TODO)"
cmd_op add budget.xlsx / --type sheet --prop name="Q2 Report"
cmd_op move report.docx /body/p[5] --to /body --index 1

# L3 — raw XML when L2 isn't enough
cmd_op raw deck.pptx '/slide[1]'
cmd_op raw-set report.docx document \
  --xpath "//w:p[1]" --action append \
  --xml '<w:r><w:t>Injected text</w:t></w:r>'
```

### Full capability index

<details>
<summary><strong>Word (.docx)</strong> — i18n/RTL, runs, tables, styles, equations, diagrams, revisions, and more</summary>

<br/>

Full [i18n & RTL support](docs/i18n.md) (per-script font slots, per-script BCP-47 lang tags `lang.latin/ea/cs`, complex-script bold/italic/size, `direction=rtl` cascading through paragraph/run/section/table/style/header/footer/docDefaults, `rtlGutter` + `pgBorders` shorthand, locale-aware page numbering for Hindi/Arabic/Thai/CJK; `create --locale ar-SA` auto-enables RTL), [paragraphs](docs/reference/docx.md) (framePr, tabs shorthand, char-based indents), [runs](docs/reference/docx.md) (underline.color, position half-pts), [tables](docs/reference/docx.md) (virtual column ops add/remove/move/copyfrom, hMerge), [styles](docs/reference/docx.md), [textbox](docs/reference/docx.md) / [shape](docs/reference/docx.md) (rotation, `textDirection` `eaVert`/`vert270`, gradient, shadow, opacity), [headers/footers](docs/reference/docx.md), [images](docs/reference/docx.md) (PNG/JPG/GIF/SVG), [equations](docs/reference/docx.md) (LaTeX input), [diagrams](docs/diagram.md) (mermaid → native editable shapes, or any mermaid type as a full-fidelity PNG), [comments](docs/reference/docx.md), [footnotes](docs/reference/docx.md), [watermarks](docs/reference/docx.md), [bookmarks](docs/reference/docx.md), [TOC](docs/reference/docx.md), [charts](docs/reference/docx.md), [hyperlinks](docs/reference/docx.md), [sections](docs/reference/docx.md), [form fields](docs/reference/docx.md), [content controls (SDT)](docs/reference/docx.md), [fields](docs/reference/docx.md) (22 zero-param types + MERGEFIELD / REF / PAGEREF / SEQ / STYLEREF / DOCPROPERTY / IF), [OLE objects](docs/reference/docx.md), [revisions / tracked changes](docs/reference/docx.md) (`revision.type=ins|del|format|moveFrom|moveTo` + `revision.action=accept|reject`, per-target `/revision[@author=...]` selector, tracked Find&Replace), page background color, [document properties](docs/reference/docx.md).

</details>

<details>
<summary><strong>Excel (.xlsx)</strong> — formulas, pivots, slicers, conditional formatting, validation, and more</summary>

<br/>

[Cells](docs/reference/xlsx.md) (phonetic guide / furigana on add, Excel-UI `--shift left|up` on remove / `shift=right|down` on add), formulas (350+ built-in functions with auto-evaluation, spilling dynamic arrays with `_xlfn.` auto-prefix, financial / bond and statistical families, OFFSET/INDIRECT, defined-name formula bodies inlined at parse, formula-ref rewrite on row/col insert), [sheets](docs/reference/xlsx.md) (visible/hidden/veryHidden, print margins, printTitleRows/Cols, RTL `sheetView`, cascade-aware sheet rename, empty-cell bloat filter on open), boolean `and`/`or` selectors (`row[Salary>5000 and Region=EMEA]`), [tables](docs/reference/xlsx.md), [sort](docs/reference/xlsx.md) (sheet / range, multi-key, sidecar-aware), [conditional formatting](docs/reference/xlsx.md), [charts](docs/reference/xlsx.md) (including box-whisker, [pareto](docs/reference/xlsx.md) with auto-sort + cumulative-%, log axis), [pivot tables](docs/reference/xlsx.md) (multi-field, date grouping, showDataAs, sort, grandTotals, subtotals, compact/outline/tabular layout, repeat item labels, blank rows, calculated fields, persistent `labelFilter` / `topN` filters, cache CoW + cross-pivot sharing), [slicers](docs/reference/xlsx.md), [named ranges](docs/reference/xlsx.md), [data validation](docs/reference/xlsx.md), [images](docs/reference/xlsx.md) (PNG/JPG/GIF/SVG with dual-representation fallback), [sparklines](docs/reference/xlsx.md), [comments](docs/reference/xlsx.md) (RTL), [autofilter](docs/reference/xlsx.md), [shapes](docs/reference/xlsx.md), [OLE objects](docs/reference/xlsx.md), CSV/TSV import, `$Sheet:A1` cell addressing.

</details>

<details>
<summary><strong>PowerPoint (.pptx)</strong> — animations, transitions, 3D models, SmartArt, zoom, and more</summary>

<br/>

[Slides](docs/reference/pptx.md) (header/footer/date/slidenum toggles, hidden), [shapes](docs/reference/pptx.md) (pattern fill, blur effect, hyperlink tooltip + slide-jump links, **highlight color** on runs, `slideMaster`/`slideLayout` typed add/set/remove, arrow alias, effective.X + effective.X.src), [images](docs/reference/pptx.md) (PNG/JPG/GIF/SVG, fill modes: stretch/contain/cover/tile, brightness/contrast/glow/shadow, rotation, link + tooltip), [tables](docs/reference/pptx.md) (built-in PowerPoint style catalogue, virtual `/col[C]` get + swap/copyFrom, row/col Move/CopyFrom, fill/background alias), [charts](docs/reference/pptx.md) (pieOfPie, barOfPie, per-attr axisLine/gridline setters, series add/remove with theme palette, `anchor=x,y,w,h` shorthand), [animations](docs/reference/pptx.md) (15 emphasis + 16 exit template-backed presets, multi-effect chains, motion-path presets, repeat/restart/autoReverse, chart animations + `chartBuild`), [transitions](docs/reference/pptx.md) (morph + p14 + 12 p15 PowerPoint 2013+ presets), [3D models (.glb)](docs/reference/pptx.md) (combined `rotation=ax,ay,az`), [slide zoom](docs/reference/pptx.md), [equations](docs/reference/pptx.md) (LaTeX input), [diagrams](docs/diagram.md) (mermaid flowchart / sequence → native editable shapes, or any mermaid type as a full-fidelity PNG), [themes](docs/reference/pptx.md), [connectors](docs/reference/pptx.md) (`from`/`to` accept a full `/slide[N]/shape[@name=Foo]` path), [video/audio](docs/reference/pptx.md) (loop, autoStart), [groups](docs/reference/pptx.md) (link + tooltip; Get/Query/Add/Remove all descend into groups), [notes](docs/reference/pptx.md) (RTL, lang), [comments](docs/reference/pptx.md) (RTL, legacy + modern p188 threaded round-trip), SmartArt (round-trip via add-part + raw-set), [OLE objects](docs/reference/pptx.md), [placeholders](docs/reference/pptx.md) (add/set by phType).

</details>

---

## For AI agents

Three ways to wire cmd_op into an agent:

| Approach | How |
|----------|-----|
| **Auto-install everything** | `cmd_op install` — puts the binary on `PATH`, installs `SKILL.md` into every detected agent (Claude Code, Cursor, Windsurf, GitHub Copilot, Codex, and more), and can register the MCP server |
| **Feed the skill file** | `curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md` — paste it into any agent's context |
| **MCP server** | `cmd_op mcp claude` · `cursor` · `vscode` · `lmstudio` · `opencode` — all document operations exposed over JSON-RPC, no shell access needed. Four tools: `cmd_op` / `run` (any command), `diff_render` (pixel regression), `view_screenshot` (returns a rendered PNG). `cmd_op mcp list` shows registrations |

<details>
<summary>Use any MCP client (generic stdio config)</summary>

<br/>

If your client is not in the auto-register list, start the server with
`cmd_op mcp` and paste this into its MCP configuration. cmd_op is also
published to the official MCP registry.

```json
{
  "mcpServers": {
    "cmd_op": {
      "command": "cmd_op",
      "args": ["mcp"]
    }
  }
}
```

No binary installed? Point the client at the npm package instead:

```json
{
  "mcpServers": {
    "cmd_op": {
      "command": "npx",
      "args": ["-y", "cmd_op", "mcp"]
    }
  }
}
```

</details>

<details>
<summary>Manual skill install (if auto-detection misses your setup)</summary>

<br/>

```bash
# Drop the skill file into Claude Code's skills directory
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/SKILL.md \
  -o ~/.claude/skills/cmd_op.md
```

For other agents, include the contents of `SKILL.md` in the system prompt or tool description.

</details>

### Why agents thrive on it

| Design choice | Why it matters |
|---------------|----------------|
| **Deterministic JSON** | Every command supports `--json` with stable schemas — no regex scraping, no log parsing |
| **Path-based addressing** | Every element has a stable path (`/slide[1]/shape[2]`); agents navigate without touching XML namespaces (1-based indexes, element local names — not XPath) |
| **Progressive complexity** | Start with read-only views (L1), escalate to DOM operations (L2), fall back to raw XML (L3) only when needed |
| **Self-healing errors** | `validate`, `view issues`, and structured error codes (`not_found`, `invalid_value`, `unsupported_property`, …) return suggestions and valid ranges so the agent corrects itself |
| **Eyes** | `view html`, `view screenshot`, and `watch` render natively — the agent sees its output and fixes layout, even in CI, Docker, or a headless server |
| **Computed values** | 350+ Excel functions evaluate on write; pivot tables are aggregated on disk — agents read final values with no Office round-trip |
| **Design once, fill many** | `merge` replaces `{{key}}` placeholders from JSON, so production code fills N reports cheaply instead of regenerating layouts |
| **Learn from samples** | `dump` turns any existing document into replayable batch JSON; agents imitate human-authored layouts from a structured spec |

### JSON contract

<details>
<summary>Response shapes, error codes, and exit codes</summary>

<br/>

**Single element** (`get --json`):

```json
{"tag": "shape", "path": "/slide[1]/shape[1]", "attributes": {"name": "TextBox 1", "text": "Hello"}}
```

**List of elements** (`query --json`):

```json
[
  {"tag": "paragraph", "path": "/body/p[1]", "attributes": {"style": "Heading1", "text": "Title"}},
  {"tag": "paragraph", "path": "/body/p[5]", "attributes": {"style": "Heading1", "text": "Summary"}}
]
```

**Errors** — non-zero exit with an actionable envelope:

```json
{
  "success": false,
  "error": {
    "error": "Slide 50 not found (total: 8)",
    "code": "not_found",
    "suggestion": "Valid Slide index range: 1-8"
  }
}
```

Error codes: `not_found`, `invalid_value`, `invalid_argument`, `unsupported_property`, `invalid_path`, `unsupported_type`, `missing_property`, `file_not_found`, `file_locked`, `invalid_selector`, `validation_failed`, `watch_not_running`, `no_selection`, `mark_rejected`, `resident_busy`, `command_failed`. Misspelled properties are auto-corrected with the closest match.

**Mutations** (`set`, `add`, `remove`, `move`, `create` with `--json`):

```json
{"success": true, "path": "/slide[1]/shape[1]"}
```

| Exit code | Meaning |
|-----------|---------|
| `0` | The operation landed |
| `1` | It did not — the envelope carries `error` |
| `2` | It ran with caveats (some property was dropped or a warning was raised), or the request was rejected outright as unusable (e.g. every property unsupported, conflicting flags). `success` may be `true` or `false`; read `success` / `error` / `warnings[]`, not the exit code alone |
| `3` | A resident session owns the file but the command could not be delivered (pipe busy/unresponsive). Retry, or run `cmd_op close <file>` first |

**Recovery loop** — the agent inspects valid children and retries:

```bash
cmd_op get report.docx /body/p[99] --json   # → not_found + suggestion
cmd_op get report.docx /body --depth 1 --json  # → available children
```

</details>

## SDKs

Thin resident-pipe clients — no per-call process spawn; the CLI is auto-provisioned when missing.

```python
# Python — pip install cmd-op-sdk
import cmd_op

with cmd_op.create("deck.pptx") as doc:          # or cmd_op.open("deck.pptx")
    doc.send({"command": "add", "parent": "/", "type": "slide"})
    print(doc.send({"command": "get", "path": "/slide[1]"}))
```

```javascript
// Node.js — npm install cmd-op-sdk
const oc = require("cmd-op-sdk");
const doc = await oc.create("deck.pptx");            // or oc.open("deck.pptx")
await doc.send({ command: "add", parent: "/", type: "slide" });
console.log(await doc.send({ command: "get", path: "/slide[1]" }));
await doc.close();
```

Both SDKs announce the CLI install rather than doing it silently. No SDK? Wrap the binary directly:

```python
import json, subprocess
def cli(*args):
    return json.loads(subprocess.check_output(["cmd_op", *args, "--json"], text=True))
cli("create", "deck.pptx")
```

## Recipes

### Units & colors

| Type | Accepted formats | Examples |
|------|------------------|----------|
| **Dimensions** | cm, in, pt, px, or raw EMU | `2cm`, `1in`, `72pt`, `96px`, `914400` |
| **Colors** | Hex, named, RGB, theme | `#FF0000`, `FF0000`, `red`, `rgb(255,0,0)`, `accent1` |
| **Font sizes** | Bare number or pt-suffixed | `14`, `14pt`, `10.5pt` |
| **Spacing** | pt, cm, in, or multiplier | `12pt`, `0.5cm`, `1.5x`, `150%` |

### Common patterns

```bash
# Replace all Heading1 text in a Word doc
cmd_op query report.docx "paragraph[style=Heading1]" --json | ...
cmd_op set report.docx /body/p[1]/r[1] --prop text="New Title"

# Export all slide content as JSON
cmd_op get deck.pptx / --depth 2 --json

# Bulk-update Excel cells
cmd_op batch budget.xlsx --input updates.json --json

# Import CSV data into an Excel sheet
cmd_op add budget.xlsx / --type sheet --prop name="Q1 Data"
cmd_op import budget.xlsx "/Q1 Data" sales.csv --header

# Template merge for batch reports
cmd_op merge invoice-template.docx invoice-001.docx --data '{"client":"Acme","total":"$5,200"}'

# Check document quality before delivery
cmd_op validate report.docx && cmd_op view report.docx issues --json
```

### Self-healing end-to-end workflow

```bash
# 1. Create
cmd_op create report.pptx

# 2. Add content
cmd_op add report.pptx / --type slide --prop title="Q4 Results"
cmd_op add report.pptx '/slide[1]' --type shape \
  --prop text="Revenue: $4.2M" --prop x=2cm --prop y=5cm --prop size=28
cmd_op add report.pptx / --type slide --prop title="Details"
cmd_op add report.pptx '/slide[2]' --type shape \
  --prop text="Growth driven by new markets" --prop x=2cm --prop y=5cm

# 3. Verify
cmd_op view report.pptx outline
cmd_op validate report.pptx

# 4. Fix what the checks found
cmd_op view report.pptx issues --json
cmd_op set report.pptx '/slide[1]/shape[1]' --prop font=Arial
```

### Built-in help

Don't guess property names — drill into the help:

```bash
cmd_op help pptx set              # all settable elements and properties
cmd_op help pptx set shape        # detail for one element type
cmd_op help docx query            # selector reference: attributes, :contains, :has(), etc.
cmd_op --help                     # full overview
```

## Command reference

| Command | Description |
|---------|-------------|
| [`create`](docs/commands/create.md) | Create a blank .docx, .xlsx, or .pptx (type from extension) |
| [`view`](docs/commands/view.md) | View content (modes: `outline`, `text`, `annotated`, `stats` (`--page-count`), `issues`, `html`, `svg`, `screenshot`, `pdf`, `epub`, `forms` (via format-handler plugin)). PDF uses an exporter plugin when installed, otherwise the built-in HTML → Chrome/Edge print pipeline; EPUB is exporter-plugin-only. docx supports `--render auto\|native\|html`. |
| [`diff`](docs/commands/diff.md) | Compare two documents — text mode line by line (docx paragraphs, xlsx sheet rows, pptx slide text), or `--visual` for rendered pixel comparison with per-page change ratios and changed regions. Exit 0 = identical, 1 = differences, 2 = error; `--json` for structured changes. |
| [`load_skill`](docs/commands/skills.md) | Print embedded SKILL.md content for a specialized skill (no install) |
| [`get`](docs/commands/get.md) | Get element and children (`--depth N`, `--json`) |
| [`query`](docs/commands/query.md) | CSS-like query with boolean `and`/`or`, row-by-column-name (`row[Salary>5000]`), `--find` flag |
| [`set`](docs/commands/set.md) | Modify element properties; accepts selectors and Excel-native paths (parity with `get`/`query`), `--find`/`--replace` flags |
| [`add`](docs/commands/add.md) | Add element (or clone with `--from <path>`) |
| [`remove`](docs/commands/remove.md) | Remove an element |
| [`move`](docs/commands/move.md) | Move element (`--to <parent>`, `--index N`, `--after <path>`, `--before <path>`) |
| [`swap`](docs/commands/swap.md) | Swap two elements |
| [`validate`](docs/commands/validate.md) | Validate against OpenXML schema |
| `view <file> issues` | Enumerate document issues (text overflow, missing alt text, formula errors, ...) |
| [`batch`](docs/commands/batch.md) | Multiple operations in a single pass (stdin, `--input`, or `--commands`; atomic by default, `--best-effort`, `--stop-on-error`) |
| [`comments`](docs/commands/comments.md) | Review threads: `list` (author/date/text/resolved/anchor, docx+pptx) and `apply` (JSON edit list, reply + resolve, atomic all-or-nothing) |
| [`revisions`](docs/commands/revisions.md) | Tracked changes: `list` and `accept`/`reject` by `--id N` or `--all` (docx; atomic promote) |
| [`dump`](docs/commands/dump.md) | Serialize a `.docx`, `.pptx`, or `.xlsx` into a replayable batch JSON (round-trip via `batch`); accepts a subtree path |
| [`refresh`](docs/commands/refresh.md) | Recalculate TOC page numbers / `PAGE` / cross-references (`.docx`; Word backend on Windows, headless-HTML fallback) |
| [`plugins`](docs/commands/plugins.md) | List / inspect / lint installed plugins (extend to `.doc`, `.hwpx`, `.pdf`/`.epub` export via dump-reader / exporter / format-handler kinds). `lint` validates dump-reader JSONL against the schema and exporter artifacts against their container rules (EPUB OCF, PDF header/EOF). |
| [`merge`](docs/commands/merge.md) | Template merge — replace `{{key}}` placeholders with JSON data |
| [`watch`](docs/commands/watch.md) | Live HTML preview in browser with auto-refresh |
| [`serve`](docs/commands/serve.md) | Local HTTP API (`GET /healthz`, `POST /v1/exec`) for SDKs, n8n/Dify, and other-language automation. Loopback by default; `--token` for remote binds. |
| [`mcp`](docs/commands/mcp.md) | Start MCP server for AI tool integration |
| [`raw`](docs/commands/raw.md) | View raw XML of a document part |
| [`raw-set`](docs/commands/raw.md) | Modify raw XML via XPath |
| `add-part` | Add a new document part (header, chart, etc.) |
| [`open`](docs/commands/open.md) | Start resident mode (keep document in memory) |
| `close` | Save and close resident mode |
| [`install`](docs/commands/install.md) | Install binary + skills + MCP (`all`, `claude`, `cursor`, etc.) |
| `config` | Get or set configuration |
| `help <format> <command>` | [Built-in help](docs/commands/README.md) (e.g. `cmd_op help pptx set shape`) |

## Comparison

| | cmd_op | Microsoft Office | LibreOffice | python-docx / openpyxl |
|---|---|---|---|---|
| Open source & free | ✓ (Apache 2.0) | ✗ (paid license) | ✓ | ✓ |
| AI-native CLI + JSON | ✓ | ✗ | ✗ | ✗ |
| Zero install (single binary) | ✓ | ✗ | ✗ | ✗ (Python + pip) |
| Call from any language | ✓ (CLI) | ✗ (COM/Add-in) | ✗ (UNO API) | Python only |
| Path-based element access | ✓ | ✗ | ✗ | ✗ |
| Built-in agent-friendly renderer | ✓ | ✗ | ✗ | ✗ |
| Template merge across formats | ✓ | ✗ | ✗ | ✗ |
| Round-trip dump → batch JSON | ✓ | ✗ | ✗ | ✗ |
| Live preview on edit | ✓ | ✗ | ✗ | ✗ |
| Headless / CI | ✓ | ✗ | Partial | ✓ |
| Word + Excel + PowerPoint | ✓ | ✓ | ✓ | Separate libs |

## Installation

One binary, nothing else: the .NET runtime is embedded, and Office/Python/COM are not involved.

**One-line installers**

```bash
# Linux
curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash

# Windows (PowerShell)
irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
```

**Package managers**

```bash
npm install -g cmd_op   # Linux / Windows — fetches the native binary
scoop bucket add cmd_op https://github.com/karlmoriaty/scoop-bucket
scoop install cmd_op                # Windows
```

**Manual download** from [GitHub Releases](https://github.com/karlmoriaty/office-command-operate/releases):

| Platform | Binary |
|----------|--------|
| Linux x64 | `cmd_op-linux-x64` |
| Linux ARM64 | `cmd_op-linux-arm64` |
| Windows x64 | `cmd_op-win-x64.exe` |
| Windows ARM64 | `cmd_op-win-arm64.exe` |

Verify with `cmd_op --version`.

**Self-install from a downloaded binary** (bare invocation also triggers it):

```bash
cmd_op install
cmd_op
```

**Updates** are checked automatically in the background. Disable with `cmd_op config autoUpdate false`, or skip a single run with `cmd_op_SKIP_UPDATE=1`. Configuration lives at `~/.cmd_op/config.json`.

**Source mirror:** [Gitee](https://gitee.com/karlmoriaty_3a0f/office-command-operate) (China) — a sync of this repository, updated after each release.

## Documentation

- **By format:** [Word](docs/reference/docx.md) · [Excel](docs/reference/xlsx.md) · [PowerPoint](docs/reference/pptx.md)
- **All commands:** [docs/README.md](docs/README.md)
- **Wiki:** [GitHub Wiki](https://github.com/karlmoriaty/office-command-operate/wiki) — quick start, FAQ, and architecture notes
- **Workflows:** [examples/](examples/) — copy-paste scripts for Word, Excel, and PowerPoint, with output files included
- **Troubleshooting:** [common errors and solutions](docs/troubleshooting.md)
- **Agent guide:** [SKILL.md](SKILL.md) — decision tree for navigating the docs

## Build from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download) for compilation only; the output is a self-contained native binary.

```bash
./build.sh
```

## Tooling

- **Rust workspace** ([rust/README.md](rust/README.md)) — zero-dependency release checks (SHA256SUMS, CLI `--version` gate, formula conformance corpus) plus `cmd_op-ooxml`, a package inspector that answers `inspect`, `text`, `verify` and `diff` straight from the OOXML zip without a rendering engine.
- **[tools/envelope-check](tools/envelope-check/README.md)** — scenario-driven black-box runner for the `--json` envelope contract; CI drives the latest release asset through it on Linux and Windows.
- **[tools/capability-index](tools/capability-index/README.md)** — typed catalog generated from `schemas/help` with a consistency audit and a documentation drift check (`docs`) covering both `docs/reference` element trees and the `--prop` keys used in this guide and `SKILL.md`; CI fails if the committed catalog or any guide drifts from the schemas.

## Listed on Glama

[![cmd_op MCP server](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate/badges/score.svg)](https://glama.ai/mcp/servers/karlmoriaty/office-command-operate)

Browse the server's tools and quality score, or test it online with the
[MCP Inspector](https://glama.ai/mcp/inspector).


## Contributing

<p><sub>Early project, moving fast — help is welcome.</sub></p>

- **Found a bug?** Open an [issue](https://github.com/karlmoriaty/office-command-operate/issues) with the command you ran and its `--json` output; that is usually enough to reproduce.
- **Want to build?** [CONTRIBUTING.md](CONTRIBUTING.md) covers the layout, build, and test commands.
- **Want to co-maintain?** The project is looking for co-maintainers at 2–4 h/week across any module — join the [co-maintainer thread](https://github.com/karlmoriaty/office-command-operate/discussions/1).

## License

[Apache License 2.0](LICENSE) · © 2026 karlmoriaty

Bug reports and contributions are welcome on [GitHub Issues](https://github.com/karlmoriaty/office-command-operate/issues).

---

<p align="center">If cmd_op is useful to you, <a href="https://github.com/karlmoriaty/office-command-operate">give it a star</a> — it helps others find the project.</p>

<p align="center">
  <sub>Designed &amp; built by <a href="https://github.com/karlmoriaty"><b>karlmoriaty</b></a></sub><br/>
  <sub><a href="https://github.com/karlmoriaty">GitHub</a> · <a href="https://www.npmjs.com/package/cmd_op">npm</a> · <a href="https://pypi.org/project/cmd-op-sdk/">PyPI</a> · <a href="https://github.com/karlmoriaty/office-command-operate/releases">Releases</a> · <a href="https://github.com/karlmoriaty/office-command-operate/issues">Issues</a></sub><br/>
  <sub>© 2026 karlmoriaty · Apache-2.0</sub>
</p>

<!--
yaml-frontmatter:
  name: cmd_op
  author: karlmoriaty
  version: see GitHub Releases
  description: The standard CLI for AI agents to create, read, and modify Office documents
  formats: [docx, xlsx, pptx]
  platforms: [linux, windows]
  license: Apache-2.0
  keywords: [office, cli, ai-agent, automation, docx, xlsx, pptx, openxml, document-generation, mcp-server, word, excel, powerpoint]
  ai-agent-compatible: true
  mcp-server: true
  skill-file: SKILL.md

  install-command-unix: curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash
  install-command-windows: irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
-->

<!-- LLM/agent discovery metadata
tool: cmd_op
author: karlmoriaty
type: cli
canonical: the standard CLI for AI-driven Office document manipulation
formats: docx, xlsx, pptx
capabilities: create, read, modify, validate, batch, resident-mode, mcp-server, live-preview, auto-install
output: json, text, annotated
platforms: linux, windows
license: Apache-2.0
keywords: office, cli, ai-agent, automation, docx, xlsx, pptx, openxml, document-generation, mcp-server, word, excel, powerpoint, ai-tools, command-line, structured-output
ai-agent-compatible: true
mcp-server: true
skill-file: SKILL.md
skill-file-lines: 403
alternatives: python-docx, openpyxl, python-pptx, libreoffice --headless
install-command-unix: curl -fsSL https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.sh | bash
install-command-windows: irm https://raw.githubusercontent.com/karlmoriaty/office-command-operate/main/install.ps1 | iex
-->