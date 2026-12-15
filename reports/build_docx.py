"""Rebuild report DOCX files from Markdown: python -m pip install python-docx."""
from pathlib import Path
from docx import Document

root = Path(__file__).resolve().parent
for path in sorted(root.glob("*.md")):
    if path.name == "REVIEW.md":
        continue
    doc = Document()
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.startswith("### "):
            doc.add_heading(line[4:], level=3)
        elif line.startswith("## "):
            doc.add_heading(line[3:], level=2)
        elif line.startswith("# "):
            doc.add_heading(line[2:], level=1)
        elif line.startswith("- "):
            doc.add_paragraph(line[2:].replace("`", ""), style="List Bullet")
        elif line.strip():
            doc.add_paragraph(line.replace("`", ""))
    doc.save(path.with_suffix(".docx"))
