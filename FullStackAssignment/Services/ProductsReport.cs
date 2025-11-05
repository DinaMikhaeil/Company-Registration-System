using FullStackAssignment.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace FullStackAssignment.Services
{
    public class ProductsReport : IDocument
    {
        private readonly IEnumerable<Product> _products;

        public ProductsReport(IEnumerable<Product> products)
        {
            _products = products;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Size(PageSizes.A4);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("Products Report").Bold().FontSize(20);
                        col.Item().Text($"Generated: {DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} (UTC)").FontSize(10);
                    });
                });

                page.Content().PaddingTop(10).Table(table =>
                {
                    // أعمدة
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1); // Code
                        columns.RelativeColumn(3); // Name
                        columns.RelativeColumn(2); // Category
                        columns.RelativeColumn(2); // Price
                        columns.RelativeColumn(2); // MinQty
                        columns.RelativeColumn(2); // Discount
                    });

                    // header row
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Code").Bold();
                        header.Cell().Element(CellStyle).Text("Name").Bold();
                        header.Cell().Element(CellStyle).Text("Category").Bold();
                        header.Cell().Element(CellStyle).Text("Price").Bold();
                        header.Cell().Element(CellStyle).Text("MinQty").Bold();
                        header.Cell().Element(CellStyle).Text("Discount").Bold();

                        static IContainer CellStyle(IContainer container) => container.DefaultTextStyle(x => x.FontSize(10)).Padding(5);
                    });

                    // rows
                    foreach (var p in _products)
                    {
                        table.Cell().Element(CellStyle).Text(p.ProductCode ?? "");
                        table.Cell().Element(CellStyle).Text(p.Name ?? "");
                        table.Cell().Element(CellStyle).Text(p.Category ?? "");
                        table.Cell().Element(CellStyle).Text(p.Price.ToString("F2"));
                        table.Cell().Element(CellStyle).Text(p.MinimumQuantity.ToString());
                        table.Cell().Element(CellStyle).Text(p.DiscountRate.ToString("F2"));
                    }

                    static IContainer CellStyle(IContainer container) => container.BorderTop(1).BorderColor(Colors.Grey.Lighten3).Padding(5).DefaultTextStyle(x => x.FontSize(10));
                });

                page.Footer().AlignRight().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        }
    }

}
