# Role-based Kundli PDF (WYSIWYG print)

## Roles
| Role | How resolved | PDF content |
|------|----------------|-------------|
| **Admin** | Forms `Admin` | All sections, unlimited A4 pages |
| **User** | Authenticated `Public` / User | Public sections only |
| **Guest** | Anonymous | Same as User (OPT_KUNDLI) |

Role is read from the Forms auth principal in ASP.NET — **never** from the request body.

## Shared visibility
`KundliSectionCatalog.GetVisibleSections(role)` — used by:
- Screen (`Result.cshtml` data attributes + JS `kundli-sections.js`)
- Print HTML (`/Kundli/Print`)
- Export (`/Kundli/ExportPdf` / `POST /api/export-pdf`)

Admin-only payloads are stripped in `CalculateKundli` and again in `KundliPrintAssembler`.

## Full-width reading sections
These always render as a single column (`width: 100%`):
- Nakshatra Charan Reading
- Database Readings and Rules
- Birth Rashi Reading
- Lagna House Reading

## Export flow
1. User clicks **Export PDF** on Result.
2. `POST /Kundli/ExportPdf` (antiforgery) with session birth data.
3. If `PdfService:BaseUrl` is set → Node/Puppeteer renders `/Kundli/Print` with the auth cookie.
4. Else → JSON `{ printUrl }` → browser opens print view → **Print / Save as PDF** (WYSIWYG, multi-page).

## Optional Puppeteer service
```bash
cd pdf-service
npm install
set PDF_API_KEY=change-me
set PORT=5055
npm start
```

Web.config:
```xml
<add key="PdfService:BaseUrl" value="http://127.0.0.1:5055" />
<add key="PdfService:ApiKey" value="change-me" />
```

Shared hosting: leave BaseUrl empty; use Print view.

## Checklist
- [x] Admin PDF can span many pages; includes DB readings, dasha, ganit, vargas, ashtakavarga when data exists
- [x] User/Guest PDF excludes admin-only sections (server-enforced)
- [x] Readings full width in print CSS
- [x] Chart square PNG (aspect-ratio 1:1), tables `fixed` + header group
- [x] Footer page numbers via Puppeteer when service is used; browser print uses `@page`
- [x] Noto Sans Devanagari loaded; print waits for `document.fonts.ready`

## Troubleshooting
| Issue | Fix |
|-------|-----|
| Blurry chart | Print uses 900px PNG; raise `RenderPng(..., 1200)` in assembler |
| Admin sections in Guest PDF | Confirm Forms cookie not Admin; check `limitedPublic` / OPT_KUNDLI |
| Columns not full width | Ensure `.print-reading-stack` / `.reading-card-full` — no Bootstrap `col-md-6` in print |
| Blank pages | Avoid empty sections; `page-break-inside: avoid` on cards |
| Hindi garbled | Wait for fonts; use print view not html2canvas |
| Slow Admin PDF | Expected for DETAILED; run Puppeteer on a VPS, not shared IIS |
| html2canvas cut pages | Do not use for Admin multi-page — use Print / Puppeteer |
