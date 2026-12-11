using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TourDestination_VisitorFeed_App.Models;

namespace TourDestination_VisitorFeed_App.Services
{
    public static class ExportService
    {
        static ExportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static async Task ExportToCsvAsync(string filePath, IReadOnlyList<DestinationDisplayItem> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("DestinationId,Name,Category,Location,EntryFee,OpeningHours,AverageRating,ReviewCount,Description");

            foreach (var item in items)
            {
                sb.AppendLine(string.Join(",",
                    item.DestinationId,
                    EscapeCsv(item.Name),
                    EscapeCsv(item.Category),
                    EscapeCsv(item.Location),
                    item.EntryFee.ToString("F2"),
                    EscapeCsv(item.OpeningHours),
                    item.AverageRating.ToString("F1"),
                    item.ReviewCount,
                    EscapeCsv(item.Description ?? string.Empty)));
            }

            await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        public static void ExportToPdf(
            string filePath,
            IReadOnlyList<DestinationDisplayItem> items,
            DashboardMetrics metrics,
            string filterSummary = "All Destinations")
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(28);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9.5f));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Item().Text("Tourist Destination Directory & Visitor Feedback")
                                    .FontSize(17).Bold().FontColor("#0F766E");
                                left.Item().Text($"Generated on {PhilippineTimeHelper.Now:MMM dd, yyyy hh:mm tt 'PHT'}  |  Filter: {filterSummary}")
                                    .FontSize(9).FontColor("#64748B");
                            });
                            row.ConstantItem(220).AlignRight().Column(right =>
                            {
                                right.Item().Text($"Destinations: {items.Count}").SemiBold();
                                right.Item().Text($"Overall Avg Rating: {metrics.OverallAverageRating:F1} / 5 ({metrics.TotalFeedbackCount} reviews)")
                                    .FontColor("#D97706").SemiBold();
                            });
                        });
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#E2E8F0");
                    });

                    page.Content().PaddingVertical(12).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(36);
                            columns.RelativeColumn(2.2f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.8f);
                            columns.ConstantColumn(72);
                            columns.RelativeColumn(1.4f);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(55);
                        });

                        table.Header(header =>
                        {
                            string[] headers = { "ID", "Destination", "Category", "Location", "Entry Fee", "Opening Hours", "Rating", "Reviews" };
                            foreach (string h in headers)
                            {
                                header.Cell().Background("#0F766E").Padding(6)
                                    .Text(h).FontColor(Colors.White).SemiBold().FontSize(9);
                            }
                        });

                        for (int i = 0; i < items.Count; i++)
                        {
                            var item = items[i];
                            string bg = i % 2 == 0 ? "#FFFFFF" : "#F8FAFC";

                            void AddCell(string text, string color = "#1E293B", bool bold = false)
                            {
                                var t = table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(6)
                                    .Text(text).FontColor(color).FontSize(9);
                                if (bold) t.SemiBold();
                            }

                            AddCell(item.DestinationId.ToString(), "#64748B");
                            AddCell(item.Name, "#0F172A", bold: true);
                            AddCell(item.Category);
                            AddCell(item.Location);
                            AddCell(item.EntryFeeDisplay);
                            AddCell(item.OpeningHours);
                            AddCell(item.ReviewCount > 0 ? $"{item.AverageRating:F1} / 5" : "—", "#D97706", bold: true);
                            AddCell(item.ReviewCount.ToString());
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ").FontSize(8.5f).FontColor("#64748B");
                        x.CurrentPageNumber().FontSize(8.5f).FontColor("#64748B");
                        x.Span(" of ").FontSize(8.5f).FontColor("#64748B");
                        x.TotalPages().FontSize(8.5f).FontColor("#64748B");
                    });
                });
            }).GeneratePdf(filePath);
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}
