# Compare two Excel workbooks with `cmd_op diff`

This example generates two small `.xlsx` files in a temporary directory, then
compares them in text and JSON modes. It uses Python 3's standard library and
the `cmd_op` executable, with no Excel installation or background service
needed. Both files are removed when the script finishes.

## Run it

Install [cmd_op v1.5.0](https://github.com/karlmoriaty/office-command-operate/releases/tag/v1.5.0)
and make sure `cmd_op` is on your PATH (on Windows, name the executable
`cmd_op.exe`). From the repository root:

```bash
python3 examples/diff/diff.py
```

On Windows with the Python launcher, use `py -3 examples/diff/diff.py`.

## Output

First, `old.xlsx` and `new.xlsx` contain the same `Budget!A1` value (`10`).
Then the script rewrites `new.xlsx` with `12` and repeats the comparison.
The changed row appears once as removed and once as added. In JSON mode the
result is under `data`; `success: true` means the comparison ran, not that the
files are identical. A difference returns exit code `1` in either mode. The
script itself exits successfully when it observes all three expected codes.

Captured on Linux with cmd_op v1.5.0:

```text
$ cmd_op diff old.xlsx new.xlsx
xlsx: identical
exit: 0

$ cmd_op diff old.xlsx new.xlsx
xlsx: 1 added, 1 removed
Budget (changed)
  - 1: A=10
  + 1: A=12
exit: 1

$ cmd_op diff old.xlsx new.xlsx --json
{
  "success": true,
  "data": {
    "format": "xlsx",
    "identical": false,
    "added": 1,
    "removed": 1,
    "sections": [
      {
        "name": "Budget",
        "status": "changed",
        "added": 1,
        "removed": 1,
        "changes": [
          {
            "type": "removed",
            "line": "1: A=10"
          },
          {
            "type": "added",
            "line": "1: A=12"
          }
        ]
      }
    ]
  }
}
exit: 1

```

See the [`diff` command reference](../../docs/commands/diff.md) for details.
