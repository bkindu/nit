# Kundli WYSIWYG PDF (2 × A4)

## Chosen approach: Option B (client-side)

**html2canvas (scale 3) + jsPDF**, with SVG chart rasterized to PNG first.

### Why not Puppeteer / Node `/api/export-pdf`?
This app is **ASP.NET MVC 4.8 on shared hosting (BigRock/GoDaddy)**. There is no Node.js runtime, and Chromium cannot be installed there. A separate Node service would require another host and CORS/auth wiring.

Server-side **PDFsharp letterhead** export remains available as a secondary button (rebuilds layout — not a screenshot).

## Files
| File | Role |
|------|------|
| `Views/Kundli/Result.cshtml` | Export / Print buttons |
| `Scripts/Custom/kundli-pdf-export.js` | SVG→PNG, 2-page build, html2canvas, jsPDF |
| `Content/css/kundli-wysiwyg-print.css` | A4 pages, tables, `@media print` |
| `Content/Kun.svg` | `viewBox` + `preserveAspectRatio="xMidYMid meet"` |
| CDN | html2canvas 1.4.1, jsPDF 2.5.1 |

## Page layout
1. **Page 1** — Birth data + Panchang summary + Janam Lagan chart (square PNG @ 1200px)
2. **Page 2** — Graha Spasta table + key details + calendarical terms

Auto-scale (`transform: scale`) keeps each page within 297mm height.

## How to use
1. Open `/Home/KundliResult` with birth data calculated.
2. Click **Export PDF (exact page)** → downloads 2-page A4 PDF.
3. Or **Print A4** → browser print dialog (print CSS shows only the 2 pages).

No npm install required (CDN). Optional local vendor copy later if CDN is blocked.

## Checklist
- [x] A4 portrait 210×297mm  
- [x] Exactly 2 pages  
- [x] Chart: SVG → PNG @ 3× / 1200px, aspect 1:1  
- [x] Tables: `table-layout: fixed`, `border-collapse: collapse`, `page-break-inside: avoid`  
- [x] Fonts: Noto Sans + Noto Sans Devanagari  
- [x] `print-color-adjust: exact`  

## Troubleshooting

| Symptom | Fix |
|---------|-----|
| **Blurry chart** | Ensure chart finished loading before export. Raise `pixelSize` in `svgElementToPngDataUrl` (e.g. 1600) and `CAPTURE_SCALE` to 3–4. |
| **Distorted / stretched chart** | Confirm SVG has `viewBox="0 0 400 400"` and `preserveAspectRatio="xMidYMid meet"`. Capture uses square canvas only. |
| **3rd page / cut off** | Content auto-scales down (min 0.72). Trim page-2 tables or lower font sizes in `kundli-wysiwyg-print.css`. |
| **Blank PDF / CORS** | Letterhead image must be same-origin (`/Images/...`). Avoid cross-origin backgrounds without CORS headers. |
| **Garbled Hindi** | Wait for Google Fonts to load; export only after chart + tables populated. Prefer offline Noto TTF later if needed. |
| **html2canvas / jsPDF missing** | Check CDN scripts on Result page; allow jsDelivr or host files under `Scripts/vendor/`. |
| **Letterhead PDF differs from screen** | Expected — that path is PDFsharp rebuild. Use **Export PDF (exact page)** for WYSIWYG. |

## Optional future: Puppeteer
If you later host Node (Azure App Service / VPS):

```bash
mkdir pdf-service && cd pdf-service
npm init -y
npm i express puppeteer
```

Serve a print-only URL of the 2-page `#kundliWysiwygRoot` and call `page.pdf({ format:'A4', printBackground:true, preferCSSPageSize:true })`.
