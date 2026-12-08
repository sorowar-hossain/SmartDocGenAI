
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HtmlAgilityPack;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartDocGenAI.Application.Abstractions;
using SmartDocGenAI.Application.DTOs;
using System.Text;
using QuestDocument = QuestPDF.Fluent.Document;
using WordDocument = DocumentFormat.OpenXml.Wordprocessing.Document;
using QuestTextDescriptor = QuestPDF.Fluent.TextDescriptor;
using WordParagraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using WordRun = DocumentFormat.OpenXml.Wordprocessing.Run;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;


namespace SmartDocGenAI.Infrastructure.Documents;

public class DocumentExportService : IDocumentExportService
{
    public byte[] GenerateWord(DocumentExportRequest request)
    {
        ValidateRequest(request);

        using var stream = new MemoryStream();

        using (var wordDocument = WordprocessingDocument.Create(
            stream,
            WordprocessingDocumentType.Document))
        {
            var mainPart = wordDocument.AddMainDocumentPart();
            var body = new Body();

            mainPart.Document = new WordDocument(body);

            // Document title
            body.Append(CreateWordParagraph(
                request.ProjectName,
                32,
                true));

            body.Append(CreateWordParagraph(
                request.DocumentType,
                24,
                false));

            body.Append(new WordParagraph(
                new Run(new Break { Type = BreakValues.TextWrapping })));

            var htmlDocument = ParseHtml(request.Content);

            var contentRoot = htmlDocument.DocumentNode.SelectSingleNode("//body")
                              ?? htmlDocument.DocumentNode;

            foreach (var node in contentRoot.ChildNodes)
            {
                AddWordNode(body, node);
            }

            mainPart.Document.Save();
        }

        return stream.ToArray();
    }

    public byte[] GeneratePdf(DocumentExportRequest request)
    {
        ValidateRequest(request);

        QuestPDF.Settings.License = LicenseType.Community;

        var htmlDocument = ParseHtml(request.Content);

        var contentRoot = htmlDocument.DocumentNode.SelectSingleNode("//body")
                          ?? htmlDocument.DocumentNode;

        var pdf = QuestDocument.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);

                page.DefaultTextStyle(style =>
                    style.FontFamily("Lato").FontSize(11)); 

                page.Header()
                    .Column(header =>
                    {
                        header.Item()
                            .Text(request.ProjectName)
                            .FontSize(20)
                            .Bold();

                        header.Item()
                            .Text(request.DocumentType)
                            .FontSize(13)
                            .FontColor(Colors.Grey.Darken2);

                        header.Item()
                            .PaddingVertical(8)
                            .LineHorizontal(1)
                            .LineColor(Colors.Grey.Lighten2);
                    });

                page.Content()
                    .PaddingTop(15)
                    .Column(column =>
                    {
                        column.Spacing(8);

                        foreach (var node in contentRoot.ChildNodes)
                        {
                            AddPdfNode(column, node);
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        });

        return pdf.GeneratePdf();
    }

    // =========================================================
    // WORD EXPORT
    // =========================================================

    private static void AddWordNode(
        Body body,
        HtmlNode node)
    {
        if (node.NodeType == HtmlNodeType.Text)
            return;

        var tag = node.Name.ToLowerInvariant();

        switch (tag)
        {
            case "h1":
                body.Append(CreateWordParagraph(node, 28, true));
                break;

            case "h2":
                body.Append(CreateWordParagraph(node, 22, true));
                break;

            case "h3":
                body.Append(CreateWordParagraph(node, 18, true));
                break;

            case "h4":
            case "h5":
            case "h6":
                body.Append(CreateWordParagraph(node, 14, true));
                break;

            case "p":
                body.Append(CreateWordParagraph(node, 11, false));
                break;

            case "ul":
                AddWordList(body, node, false);
                break;

            case "ol":
                AddWordList(body, node, true);
                break;

            case "table":
                body.Append(CreateWordTable(node));
                break;

            case "blockquote":
                var quote = CreateWordParagraph(node, 11, false);
                quote.ParagraphProperties = new ParagraphProperties(
                    new Indentation { Left = "500" });
                body.Append(quote);
                break;

            case "br":
                body.Append(new WordParagraph(
                    new WordRun(new Break())));
                break;

            case "div":
            case "section":
                foreach (var child in node.ChildNodes)
                    AddWordNode(body, child);
                break;

            default:
                if (node.ChildNodes.Count > 0)
                {
                    foreach (var child in node.ChildNodes)
                        AddWordNode(body, child);
                }
                else if (!string.IsNullOrWhiteSpace(node.InnerText))
                {
                    body.Append(CreateWordParagraph(node, 11, false));
                }

                break;
        }
    }

    private static WordParagraph CreateWordParagraph(
        string content,
        int fontSize,
        bool bold)
    {
        var paragraph = new WordParagraph();

        var runProperties = new RunProperties(
            new FontSize { Val = (fontSize * 2).ToString() });

        if (bold)
            runProperties.Append(new Bold());

        var run = new WordRun(runProperties);

        run.Append(new WordText(content)
        {
            Space = SpaceProcessingModeValues.Preserve
        });

        paragraph.Append(run);

        return paragraph;
    }

    private static WordParagraph CreateWordParagraph(
        HtmlNode node,
        int fontSize,
        bool bold)
    {
        var paragraph = new WordParagraph();

        var paragraphProperties = new ParagraphProperties(
            new SpacingBetweenLines
            {
                After = "120"
            });

        paragraph.Append(paragraphProperties);

        AddWordInlineContent(
            paragraph,
            node,
            fontSize,
            bold,
            false,
            false);

        return paragraph;
    }

    private static void AddWordInlineContent(
        WordParagraph paragraph,
        HtmlNode node,
        int fontSize,
        bool bold,
        bool italic,
        bool underline)
    {
        foreach (var child in node.ChildNodes)
        {
            if (child.NodeType == HtmlNodeType.Text)
            {
                var value = HtmlEntity.DeEntitize(child.InnerText);

                if (string.IsNullOrEmpty(value))
                    continue;

                var properties = new RunProperties(
                    new FontSize { Val = (fontSize * 2).ToString() });

                if (bold)
                    properties.Append(new Bold());

                if (italic)
                    properties.Append(new Italic());

                if (underline)
                {
                    properties.Append(new Underline
                    {
                        Val = UnderlineValues.Single
                    });
                }

                var run = new WordRun(properties);

                run.Append(new WordText(value)
                {
                    Space = SpaceProcessingModeValues.Preserve
                });

                paragraph.Append(run);

                continue;
            }

            var tag = child.Name.ToLowerInvariant();

            AddWordInlineContent(
                paragraph,
                child,
                fontSize,
                bold || tag == "strong" || tag == "b",
                italic || tag == "em" || tag == "i",
                underline || tag == "u");
        }
    }

    private static void AddWordList(
        Body body,
        HtmlNode listNode,
        bool ordered)
    {
        int index = 1;

        foreach (var item in listNode.ChildNodes
                     .Where(x => x.Name.Equals(
                         "li",
                         StringComparison.OrdinalIgnoreCase)))
        {
            var paragraph = new WordParagraph();

            var prefix = ordered
                ? $"{index}. "
                : "• ";

            paragraph.Append(new WordRun(
                new WordText(prefix)));

            AddWordInlineContent(
                paragraph,
                item,
                11,
                false,
                false,
                false);

            paragraph.ParagraphProperties = new ParagraphProperties(
                new Indentation { Left = "360" });

            body.Append(paragraph);

            // Handle nested lists
            foreach (var nestedList in item.ChildNodes
                         .Where(x => x.Name == "ul" || x.Name == "ol"))
            {
                AddWordList(
                    body,
                    nestedList,
                    nestedList.Name == "ol");
            }

            index++;
        }
    }

    private static Table CreateWordTable(HtmlNode tableNode)
    {
        var table = new Table();

        table.AppendChild(new TableProperties(
            new TableBorders(
                new TopBorder
                {
                    Val = BorderValues.Single,
                    Size = 4
                },
                new BottomBorder
                {
                    Val = BorderValues.Single,
                    Size = 4
                },
                new LeftBorder
                {
                    Val = BorderValues.Single,
                    Size = 4
                },
                new RightBorder
                {
                    Val = BorderValues.Single,
                    Size = 4
                },
                new InsideHorizontalBorder
                {
                    Val = BorderValues.Single,
                    Size = 4
                },
                new InsideVerticalBorder
                {
                    Val = BorderValues.Single,
                    Size = 4
                })));

        var rows = tableNode.SelectNodes(".//tr");

        if (rows == null)
            return table;

        foreach (var htmlRow in rows)
        {
            var wordRow = new TableRow();

            var cells = htmlRow.SelectNodes("./th|./td");

            if (cells == null)
                continue;

            foreach (var htmlCell in cells)
            {
                var paragraph = CreateWordParagraph(
                    htmlCell,
                    10,
                    htmlCell.Name == "th");

                var cell = new TableCell(paragraph);

                cell.Append(new TableCellProperties(
                    new TableCellWidth
                    {
                        Type = TableWidthUnitValues.Auto
                    }));

                wordRow.Append(cell);
            }

            table.Append(wordRow);
        }

        return table;
    }

    // =========================================================
    // PDF EXPORT
    // =========================================================

    private static void AddPdfNode(
        ColumnDescriptor column,
        HtmlNode node)
    {
        if (node.NodeType == HtmlNodeType.Text)
            return;

        var tag = node.Name.ToLowerInvariant();

        switch (tag)
        {
            case "h1":
                column.Item()
                    .PaddingTop(8)
                    .Text(GetText(node))
                    .FontSize(20)
                    .Bold();
                break;

            case "h2":
                column.Item()
                    .PaddingTop(6)
                    .Text(GetText(node))
                    .FontSize(17)
                    .Bold();
                break;

            case "h3":
                column.Item()
                    .Text(GetText(node))
                    .FontSize(14)
                    .Bold();
                break;

            case "h4":
            case "h5":
            case "h6":
                column.Item()
                    .Text(GetText(node))
                    .FontSize(12)
                    .Bold();
                break;

            case "p":
                column.Item()
                    .Text(GetText(node));
                break;

            case "ul":
                AddPdfList(column, node, false);
                break;

            case "ol":
                AddPdfList(column, node, true);
                break;

            case "table":
                AddPdfTable(column, node);
                break;

            case "blockquote":
                column.Item()
                    .PaddingLeft(15)
                    .Text(GetText(node))
                    .Italic();
                break;

            case "br":
                column.Item().Text("");
                break;

            case "div":
            case "section":
                foreach (var child in node.ChildNodes)
                    AddPdfNode(column, child);
                break;

            default:
                if (node.ChildNodes.Count > 0)
                {
                    foreach (var child in node.ChildNodes)
                        AddPdfNode(column, child);
                }
                else if (!string.IsNullOrWhiteSpace(node.InnerText))
                {
                    column.Item().Text(GetText(node));
                }

                break;
        }
    }

    private static void AddPdfList(
        ColumnDescriptor column,
        HtmlNode listNode,
        bool ordered)
    {
        int index = 1;

        foreach (var item in listNode.ChildNodes
                     .Where(x => x.Name.Equals(
                         "li",
                         StringComparison.OrdinalIgnoreCase)))
        {
            var prefix = ordered
                ? $"{index}. "
                : "• ";

            column.Item()
                .PaddingLeft(15)
                .Text($"{prefix}{GetText(item)}");

            index++;
        }
    }

    private static void AddPdfTable(
        ColumnDescriptor column,
        HtmlNode tableNode)
    {
        var rows = tableNode.SelectNodes(".//tr");

        if (rows == null || rows.Count == 0)
            return;

        var parsedRows = rows
            .Select(row => row.SelectNodes("./th|./td")?
                .Select(cell => GetText(cell))
                .ToList() ?? new List<string>())
            .Where(row => row.Count > 0)
            .ToList();

        if (parsedRows.Count == 0)
            return;

        int columnCount = parsedRows.Max(row => row.Count);

        column.Item().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                for (int i = 0; i < columnCount; i++)
                    columns.RelativeColumn();
            });

            foreach (var row in parsedRows)
            {
                for (int i = 0; i < columnCount; i++)
                {
                    var cellText = i < row.Count
                        ? row[i]
                        : string.Empty;

                    table.Cell()
                        .Border(0.5f)
                        .BorderColor(Colors.Grey.Lighten1)
                        .Padding(5)
                        .Text(cellText);
                }
            }
        });
    }

    // =========================================================
    // HTML HELPERS
    // =========================================================

    private static HtmlDocument ParseHtml(string html)
    {
        var document = new HtmlDocument();

        document.LoadHtml(html);

        return document;
    }

    private static string GetText(HtmlNode node)
    {
        var text = HtmlEntity.DeEntitize(node.InnerText);

        return string.Join(
            " ",
            text.Split(
                new[] { ' ', '\r', '\n', '\t' },
                StringSplitOptions.RemoveEmptyEntries));
    }

    private static void ValidateRequest(DocumentExportRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.ProjectName))
            throw new ArgumentException("Project name is required.");

        if (string.IsNullOrWhiteSpace(request.DocumentType))
            throw new ArgumentException("Document type is required.");

        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Document content is required.");

        if (request.Content.Length > 500_000)
            throw new ArgumentException("Document content is too large.");
    }
}
