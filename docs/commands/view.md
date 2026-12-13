# cmd_op view

> Generated from `cmd_op help view` (v1.5.0). The CLI's help output is authoritative; regenerate this page after CLI changes.

```text
Description:
  View document in different modes

Usage:
  cmd_op view <file> <mode> [options]

Arguments:
  <file>  Office document path (.docx, .xlsx, .pptx)
  <mode>  View mode: text, annotated, outline, stats, issues, html, svg, screenshot, pdf, epub, forms. text mode (xlsx): each cell is rendered as <A1>=<value>, tab-separated; empty cells are omitted, so a sparse row lists only its populated cells (e.g. 'B2=120000\tD2=Beijing').

Options:
  --start <start>                          Start line/paragraph number
  --end <end>                              End line/paragraph number
  --max-lines <max-lines>                  Maximum number of lines/rows/slides to output (truncates with total count)
  --type <type>                            Issue type filter. Broad buckets: format, content, structure (alias f, c, s). Subtypes (returned by default and via their matching broad bucket): formula_not_evaluated, formula_cache_stale, formula_ref_missing_sheet, formula_eval_error, field_not_evaluated, field_cache_stale, picture_clipped_by_line_spacing, slide_field_not_evaluated, notes_unresolved_rid, low_contrast, picture_aspect_distorted, preset_adjust_refused, text_overflow, font_missing, chart_series_ref_missing_sheet, definedname_broken, definedname_target_missing, broken_part_ref, numeric_overflow, general_precision_loss. Opt-in only (request by exact name; not included in --type content): chart_cache_stale. Subtypes are format-specific — formula_* / chart_* / definedname_* / numeric_overflow apply to xlsx, field_* / picture_clipped_by_line_spacing to docx, slide_field_* / notes_unresolved_rid / broken_part_ref / low_contrast / picture_aspect_distorted / preset_adjust_refused / text_overflow / font_missing to pptx; requesting a subtype that does not apply to the queried file returns count=0 (not an error). All values are case-insensitive and surrounding whitespace is trimmed.
  --limit <limit>                          Limit number of results
  --cols <cols>                            Column filter, comma-separated (Excel only, e.g. A,B,C)
  --page <page>                            Page filter (e.g. 1, 2-5, 1,3,5). html mode: default=all. screenshot mode: default=1 (use --page 1-N to capture more, or --grid N for a whole-doc thumbnail contact sheet).
  --browser                                Open output in browser (html / svg modes)
  -o, --out <out>                          Output file path (html, screenshot, pdf, epub modes; defaults to stdout for html, a temp file for screenshot)
  --range <range>                          Restrict output to a region. Screenshot mode: an xlsx cell range ('Sheet1!A1:C3' or '/Sheet1/A1:C3') or any element data-path ('/slide[1]/shape[@id=N]', '/body/table[1]'); the PNG is cropped to the target's bounding box. Text mode (xlsx only): a cell range or single cell — emits just those rows/cells, saving context on large sheets. Not the character-offset `range=` prop of `set` (that one formats a text span like 3:7).
  --screenshot-width <screenshot-width>    Screenshot viewport width (default 1600) [default: 1600]
  --screenshot-height <screenshot-height>  Screenshot viewport height (default 1200) [default: 1200]
  --grid <grid>                            Tile pages/slides into a thumbnail contact sheet (screenshot mode, pptx + docx). Bare --grid (or --grid auto) picks a column count that keeps the sheet roughly square; pass a number (e.g. --grid 3) to force columns. Omit = off.
  --render <render>                        Screenshot rendering path (docx/pptx): auto (default; native on Windows w/ Word/PowerPoint, html elsewhere), native (force OS-native, error if unavailable), html [default: auto]
  --page-count                             stats mode (docx only): also report total page count via Word repagination (Win + Word required; slow on long docs)
  --json                                   Output as JSON (AI-friendly)
  -?, -h, --help                           Show help and usage information
```

## PDF mode

`view <file> pdf` uses an installed exporter plugin when one handles the source→`.pdf` conversion. With no plugin, it falls back to the built-in pipeline: render the HTML preview, then print it with headless Chrome/Chromium/Edge. Page size follows the document — pptx uses the slide's native size, docx uses the first section's page size, xlsx uses A4 landscape. Preview chrome (sidebars, slide labels, sheet tabs) is hidden and each page/slide starts a new sheet.

Chrome/Edge must be installed for the built-in path; otherwise install an exporter plugin (`cmd_op plugins list`).

## EPUB mode

`view <file> epub` is plugin-only: it resolves an `exporter` plugin that writes `.epub` (for example [plugins/examples/exporter-epub](../plugins/examples/exporter-epub)) and runs `export <source> --out <target>`. With no plugin installed the command fails with `exporter_not_found` and an install hint — there is no built-in EPUB writer. `--out` defaults to the source path with a `.epub` extension. The result is validated by `cmd_op plugins lint` against the OCF container rules (stored `mimetype` first, `META-INF/container.xml`, OPF/manifest/spine/nav).

