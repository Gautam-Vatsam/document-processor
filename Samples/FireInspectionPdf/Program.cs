using System.Net;
using System.Text;
using IronPdf;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Configure IRONPDF_LICENSE_KEY through environment variables or a secret store.
// Never commit a commercial license key to source control.
var licenseKey = builder.Configuration["IRONPDF_LICENSE_KEY"];
if (!string.IsNullOrWhiteSpace(licenseKey))
{
    IronPdf.License.LicenseKey = licenseKey;
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapPost("/api/reports/fire-inspection", (FireInspectionReport report) =>
{
    if (string.IsNullOrWhiteSpace(report.ReportNumber) ||
        string.IsNullOrWhiteSpace(report.PropertyName) ||
        report.Doors is null ||
        report.Doors.Count == 0)
    {
        return Results.BadRequest(new
        {
            error = "ReportNumber, PropertyName and at least one door inspection are required."
        });
    }

    if (report.Doors.Count > 2000)
    {
        return Results.BadRequest(new { error = "A maximum of 2,000 door records is allowed per request." });
    }

    var html = FireInspectionHtml.Render(report);
    var renderer = new ChromePdfRenderer();
    renderer.RenderingOptions.PaperSize = IronPdf.Rendering.PdfPaperSize.A4;
    renderer.RenderingOptions.MarginTop = 12;
    renderer.RenderingOptions.MarginBottom = 14;
    renderer.RenderingOptions.MarginLeft = 10;
    renderer.RenderingOptions.MarginRight = 10;
    renderer.RenderingOptions.PrintHtmlBackgrounds = true;

    using var pdf = renderer.RenderHtmlAsPdf(html);
    var fileName = $"fire-inspection-{SafeFileName(report.ReportNumber)}.pdf";
    return Results.File(pdf.BinaryData, "application/pdf", fileName);
});

app.Run();

static string SafeFileName(string value)
{
    var safe = new string(value.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());
    return string.IsNullOrWhiteSpace(safe) ? "report" : safe;
}

public sealed record FireInspectionReport(
    string ReportNumber,
    string PropertyName,
    string PropertyAddress,
    string InspectorName,
    DateOnly InspectionDate,
    IReadOnlyList<DoorInspection> Doors);

public sealed record DoorInspection(
    string DoorReference,
    string Location,
    string Condition,
    string? Defect,
    string? Recommendation);

internal static class FireInspectionHtml
{
    public static string Render(FireInspectionReport report)
    {
        static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

        var rows = new StringBuilder();
        foreach (var door in report.Doors)
        {
            rows.Append($"""
                <tr>
                  <td>{E(door.DoorReference)}</td>
                  <td>{E(door.Location)}</td>
                  <td>{E(door.Condition)}</td>
                  <td>{E(door.Defect)}</td>
                  <td>{E(door.Recommendation)}</td>
                </tr>
                """);
        }

        var passed = report.Doors.Count(d =>
            string.Equals(d.Condition, "Pass", StringComparison.OrdinalIgnoreCase));
        var failed = report.Doors.Count - passed;

        return $$"""
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <title>Fire Door Inspection {{E(report.ReportNumber)}}</title>
          <style>
            * { box-sizing: border-box; }
            body { font-family: Arial, sans-serif; color: #263238; font-size: 10px; }
            header { border-bottom: 3px solid #1f4e5f; padding-bottom: 12px; margin-bottom: 16px; }
            h1 { font-size: 22px; color: #1f4e5f; margin: 0 0 5px; }
            h2 { font-size: 13px; margin: 18px 0 8px; color: #1f4e5f; }
            .muted { color: #65747b; }
            .meta { display: grid; grid-template-columns: 1fr 1fr; gap: 8px; }
            .metric { border: 1px solid #d8e0e3; padding: 9px; border-radius: 4px; }
            .metric strong { display: block; font-size: 16px; margin-top: 3px; }
            table { width: 100%; border-collapse: collapse; table-layout: fixed; }
            th { background: #1f4e5f; color: white; text-align: left; }
            th, td { border: 1px solid #d8e0e3; padding: 6px; vertical-align: top; overflow-wrap: anywhere; }
            tr { page-break-inside: avoid; }
            .footer { margin-top: 20px; border-top: 1px solid #d8e0e3; padding-top: 8px; }
            @page { size: A4; margin: 12mm 10mm; }
          </style>
        </head>
        <body>
          <header>
            <h1>Fire Door Inspection Report</h1>
            <div class="muted">Report {{E(report.ReportNumber)}} · Generated {{DateTimeOffset.UtcNow:dd MMM yyyy HH:mm}} UTC</div>
          </header>
          <h2>Property and inspection details</h2>
          <div class="meta">
            <div class="metric">Property<strong>{{E(report.PropertyName)}}</strong>{{E(report.PropertyAddress)}}</div>
            <div class="metric">Inspection<strong>{{report.InspectionDate:dd MMM yyyy}}</strong>Inspector: {{E(report.InspectorName)}}</div>
          </div>
          <h2>Inspection summary</h2>
          <div class="meta">
            <div class="metric">Total doors<strong>{{report.Doors.Count}}</strong></div>
            <div class="metric">Pass / Fail<strong>{{passed}} / {{failed}}</strong></div>
          </div>
          <h2>Door inspection schedule</h2>
          <table>
            <thead><tr><th>Door ref.</th><th>Location</th><th>Condition</th><th>Defect / observation</th><th>Recommendation</th></tr></thead>
            <tbody>{{rows}}</tbody>
          </table>
          <div class="footer muted">Demonstration report generated from supplied inspection data. Verify all findings before operational use.</div>
        </body>
        </html>
        """;
    }
}
