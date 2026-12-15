using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using W = DocumentFormat.OpenXml.Wordprocessing;
using A = DocumentFormat.OpenXml.Drawing;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;
using System.Globalization;
using System.Text.RegularExpressions;

// Minimal, deterministic renderer for the Markdown produced by build-reports.ps1.
// It deliberately does not claim to support arbitrary Markdown.
if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: ReportCompiler <report.md> <report.docx>");
    return 2;
}
string source = Path.GetFullPath(args[0]);
string target = Path.GetFullPath(args[1]);
using var doc = WordprocessingDocument.Create(target, WordprocessingDocumentType.Document);
var main = doc.AddMainDocumentPart();
main.Document = new W.Document(new W.Body());
var stylesPart = main.AddNewPart<StyleDefinitionsPart>();
stylesPart.Styles = new W.Styles(
    new W.Style(new W.StyleName { Val = "Normal" })
        { Type = W.StyleValues.Paragraph, StyleId = "Normal", Default = true },
    new W.Style(
        new W.StyleName { Val = "heading 1" },
        new W.BasedOn { Val = "Normal" },
        new W.NextParagraphStyle { Val = "Normal" },
        new W.StyleParagraphProperties(new W.KeepNext(), new W.OutlineLevel { Val = 0 }),
        new W.StyleRunProperties(new W.Bold()))
        { Type = W.StyleValues.Paragraph, StyleId = "Heading1" },
    new W.Style(
        new W.StyleName { Val = "heading 2" },
        new W.BasedOn { Val = "Normal" },
        new W.NextParagraphStyle { Val = "Normal" },
        new W.StyleParagraphProperties(new W.KeepNext(), new W.SpacingBetweenLines { Before = "240" }, new W.OutlineLevel { Val = 1 }),
        new W.StyleRunProperties(new W.Bold()))
        { Type = W.StyleValues.Paragraph, StyleId = "Heading2" });
stylesPart.Styles.Save();
var settingsPart = main.AddNewPart<DocumentSettingsPart>();
settingsPart.Settings = new W.Settings(new W.UpdateFieldsOnOpen { Val = true });
settingsPart.Settings.Save();
var body = main.Document.Body!;
bool code = false;
bool pageBreakBefore = false;
uint imageId = 1;
foreach (var line in File.ReadLines(source))
{
    if (line.StartsWith("```", StringComparison.Ordinal)) { code = !code; continue; }
    if (!code && line == "<!-- pagebreak -->") { body.Append(new W.Paragraph(new W.Run(new W.Break { Type = W.BreakValues.Page }))); continue; }
    if (!code && line == "<!-- section-break -->") { pageBreakBefore = true; continue; }
    if (!code && line == "<!-- toc -->")
    {
        body.Append(new W.Paragraph(new W.SimpleField(
            new W.Run(new W.Text("Для обновления оглавления откройте документ в Word и обновите поле.")))
            { Instruction = @" TOC \o ""1-2"" \h \z \u " }));
        continue;
    }
    var image = !code ? Regex.Match(line, @"^!\[(.*?)\]\((.*?)\)$") : Match.Empty;
    if (image.Success)
    {
        var path = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(source)!, Uri.UnescapeDataString(image.Groups[2].Value.Replace('/', Path.DirectorySeparatorChar))));
        if (File.Exists(path)) AddPng(main, body, path, imageId++);
        else AddText(body, "[Снимок недоступен: " + image.Groups[2].Value + "]", false, 0);
        continue;
    }
    int heading = !code && line.StartsWith("# ") ? 1 : !code && line.StartsWith("## ") ? 2 : 0;
    string text = heading == 0 ? line : line[(heading + 1)..];
    bool caption = !code && Regex.IsMatch(text, @"^Рисунок \d+ — ");
    AddText(body, code ? text : text.Replace("`", ""), code, heading, caption, pageBreakBefore);
    pageBreakBefore = false;
}
var footerPart = main.AddNewPart<FooterPart>();
footerPart.Footer = new W.Footer(new W.Paragraph(
    new W.ParagraphProperties(new W.Justification { Val = W.JustificationValues.Center }),
    new W.SimpleField { Instruction = " PAGE " }));
footerPart.Footer.Save();
body.Append(new W.SectionProperties(
    new W.FooterReference { Type = W.HeaderFooterValues.Default, Id = main.GetIdOfPart(footerPart) },
    new W.PageSize { Width = 11906U, Height = 16838U },
    new W.PageMargin { Top = 1134, Bottom = 1134, Left = 1701U, Right = 567U, Header = 708U, Footer = 708U, Gutter = 0U }));
main.Document.Save();
return 0;

static void AddText(W.Body body, string text, bool code, int heading, bool caption = false, bool pageBreakBefore = false)
{
    var props = new W.ParagraphProperties();
    if (heading != 0) props.Append(new W.ParagraphStyleId { Val = heading == 1 ? "Heading1" : "Heading2" });
    if (heading != 0) props.Append(new W.KeepNext());
    if (caption) props.Append(new W.KeepLines());
    if (pageBreakBefore) props.Append(new W.PageBreakBefore());
    props.Append(new W.SpacingBetweenLines { Before = heading == 2 ? "240" : "0", After = caption ? "240" : "0", Line = code ? "240" : "360", LineRule = W.LineSpacingRuleValues.Auto });
    if (!code && heading == 0 && !caption && !string.IsNullOrWhiteSpace(text)) props.Append(new W.Indentation { FirstLine = "709" });
    if (caption) props.Append(new W.Justification { Val = W.JustificationValues.Center });
    else if (heading == 0 && !code) props.Append(new W.Justification { Val = W.JustificationValues.Both });
    var runProps = new W.RunProperties(new W.RunFonts { Ascii = code ? "Consolas" : "Times New Roman", HighAnsi = code ? "Consolas" : "Times New Roman", ComplexScript = code ? "Consolas" : "Times New Roman" });
    if (heading != 0) runProps.Append(new W.Bold());
    runProps.Append(new W.FontSize { Val = code ? "18" : "28" });
    runProps.Append(new W.FontSizeComplexScript { Val = code ? "18" : "28" });
    text = new string(text.Where(System.Xml.XmlConvert.IsXmlChar).ToArray());
    var paragraph = new W.Paragraph(props, new W.Run(runProps, new W.Text(text) { Space = SpaceProcessingModeValues.Preserve }));
    body.Append(paragraph);
}

static void AddPng(MainDocumentPart main, W.Body body, string path, uint id)
{
    var bytes = File.ReadAllBytes(path);
    // PNG IHDR width/height are big-endian, at byte offsets 16 and 20.
    if (bytes.Length < 24 || bytes[0] != 137 || bytes[1] != 80 || bytes[2] != 78 || bytes[3] != 71)
        throw new InvalidDataException("Not a PNG screenshot: " + path);
    int width = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4));
    int height = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4));
    if (width <= 0 || height <= 0) throw new InvalidDataException("Invalid screenshot dimensions: " + path);
    const long maxWidth = 5_700_000L;
    const long maxHeight = 7_300_000L;
    double scale = Math.Min((double)maxWidth / width, (double)maxHeight / height);
    long cx = (long)(width * scale), cy = (long)(height * scale);
    var part = main.AddImagePart(ImagePartType.Png);
    using (var stream = part.GetStream()) stream.Write(bytes, 0, bytes.Length);
    var pic = new PIC.Picture(
        new PIC.NonVisualPictureProperties(new PIC.NonVisualDrawingProperties { Id = 0U, Name = Path.GetFileName(path) }, new PIC.NonVisualPictureDrawingProperties()),
        new PIC.BlipFill(new A.Blip { Embed = main.GetIdOfPart(part) }, new A.Stretch(new A.FillRectangle())),
        new PIC.ShapeProperties(new A.Transform2D(new A.Offset { X = 0, Y = 0 }, new A.Extents { Cx = cx, Cy = cy }), new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle }));
    var drawing = new W.Drawing(new DW.Inline(new DW.Extent { Cx = cx, Cy = cy }, new DW.DocProperties { Id = id, Name = "Screenshot " + id.ToString(CultureInfo.InvariantCulture) }, new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }), new A.Graphic(new A.GraphicData(pic) { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" })) { DistanceFromTop = 0U, DistanceFromBottom = 0U, DistanceFromLeft = 0U, DistanceFromRight = 0U });
    // Keep the picture and the immediately following caption on one page.
    body.Append(new W.Paragraph(new W.ParagraphProperties(new W.KeepNext(), new W.Justification { Val = W.JustificationValues.Center }), new W.Run(drawing)));
}
