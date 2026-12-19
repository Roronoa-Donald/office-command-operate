#!/usr/bin/env python3
"""Run cmd_op diff on two temporary, synthetic Excel workbooks."""

import shutil
import subprocess
import sys
import tempfile
from pathlib import Path
from zipfile import ZipFile


def write_workbook(path, value):
    """Write one Budget sheet with a single numeric cell, without extra tools."""
    types = "http://schemas.openxmlformats.org/package/2006/content-types"
    package_rels = "http://schemas.openxmlformats.org/package/2006/relationships"
    office_rels = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
    spreadsheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
    content_type = "application/vnd.openxmlformats-officedocument.spreadsheetml"
    parts = {
        "[Content_Types].xml": f"""
<Types xmlns="{types}">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="{content_type}.sheet.main+xml"/>
  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="{content_type}.worksheet+xml"/>
</Types>""",
        "_rels/.rels": f"""
<Relationships xmlns="{package_rels}">
  <Relationship Id="rId1" Type="{office_rels}/officeDocument" Target="xl/workbook.xml"/>
</Relationships>""",
        "xl/workbook.xml": f"""
<workbook xmlns="{spreadsheet}" xmlns:r="{office_rels}">
  <sheets><sheet name="Budget" sheetId="1" r:id="rId1"/></sheets>
</workbook>""",
        "xl/_rels/workbook.xml.rels": f"""
<Relationships xmlns="{package_rels}">
  <Relationship Id="rId1" Type="{office_rels}/worksheet" Target="worksheets/sheet1.xml"/>
</Relationships>""",
        "xl/worksheets/sheet1.xml": f"""
<worksheet xmlns="{spreadsheet}">
  <sheetData><row r="1"><c r="A1"><v>{value}</v></c></row></sheetData>
</worksheet>""",
    }
    with ZipFile(path, "w") as workbook:
        for name, content in parts.items():
            workbook.writestr(name, content.lstrip())


def show_diff(binary, folder, expected, *options):
    args = ["diff", "old.xlsx", "new.xlsx", *options]
    print("$ cmd_op", " ".join(args), flush=True)
    result = subprocess.run(
        [binary, *args], cwd=folder, capture_output=True, encoding="utf-8", check=False
    )
    sys.stdout.write(result.stdout)
    sys.stderr.write(result.stderr)
    print(f"exit: {result.returncode}\n")
    if result.returncode != expected:
        raise SystemExit(f"Expected exit {expected}, got {result.returncode}.")


def main():
    executable = shutil.which("cmd_op")
    if not executable:
        raise SystemExit("Install cmd_op and put it on PATH before running this example.")
    binary = Path(executable).resolve()
    with tempfile.TemporaryDirectory(prefix="cmd-op-diff-") as temp:
        folder = Path(temp)
        write_workbook(folder / "old.xlsx", 10)
        write_workbook(folder / "new.xlsx", 10)
        show_diff(binary, folder, 0)
        write_workbook(folder / "new.xlsx", 12)
        show_diff(binary, folder, 1)
        show_diff(binary, folder, 1, "--json")


if __name__ == "__main__":
    main()
