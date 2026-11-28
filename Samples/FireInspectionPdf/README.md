# Fire Inspection PDF Generator

A standalone .NET 8 / IronPDF demonstration for generating multi-page fire-door inspection reports from structured inspection data.

## Included

- Minimal ASP.NET Core endpoint that accepts a fire-inspection report payload.
- HTML-based report layout rendered to PDF with IronPDF.
- Property and inspection metadata, summary counts, and a door-by-door schedule.
- HTML-encoded dynamic values to reduce HTML injection risk.
- A request limit to avoid unbounded report generation.

## Run locally

```bash
cd Samples/FireInspectionPdf
dotnet restore
dotnet run
```

Set the IronPDF license key outside source control:

PowerShell:
```powershell
$env:IRONPDF_LICENSE_KEY = "your-license-key"
dotnet run
```

The sample exposes `GET /health` and `POST /api/reports/fire-inspection`.

## Example request

```json
{
  "reportNumber": "FD-2026-001",
  "propertyName": "Example Residential Block",
  "propertyAddress": "Example address",
  "inspectorName": "Example Inspector",
  "inspectionDate": "2026-11-28",
  "doors": [
    {
      "doorReference": "D-001",
      "location": "Level 1 - Stairwell",
      "condition": "Fail",
      "defect": "Closer does not latch consistently",
      "recommendation": "Repair and retest the door closer"
    },
    {
      "doorReference": "D-002",
      "location": "Level 1 - Corridor",
      "condition": "Pass",
      "defect": null,
      "recommendation": null
    }
  ]
}
```

## Scaling and production considerations

This sample demonstrates the HTML-to-PDF flow; it does not claim benchmark results or production readiness.

For large inspection packs (hundreds of doors / many pages), consider:

- Render independent report sections in bounded batches where page continuity permits.
- Reuse renderer resources carefully and limit concurrent Chromium render jobs.
- Keep images optimized and use appropriately subsetted fonts.
- Avoid embedding original full-resolution photos when thumbnails suffice.
- Measure HTML render, PDF generation, merge, compression, and download separately.
- Use background jobs for long-running reports and return a job identifier.
- Store completed PDFs in private Blob Storage with short-lived download links.
- Add authentication, authorization, input validation, cancellation, telemetry, and retry policy before deployment.

## Important

- An IronPDF commercial license may be required for your intended use.
- Never commit license keys, customer inspection data, production photos, or employer templates.
- This is an independently authored portfolio sample inspired by common fire-inspection reporting workflows, not a copy of proprietary implementation.
