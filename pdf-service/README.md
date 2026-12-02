# Kundli PDF service (Puppeteer)

Optional companion to the ASP.NET site. Shared hosting cannot run Chromium; run this on a VPS or localhost.

```bash
cd pdf-service
npm install
set PDF_API_KEY=change-me
npm start
```

Point ASP.NET `PdfService:BaseUrl` at `http://127.0.0.1:5055` and set the same API key.

`POST /api/export-pdf` body:
```json
{ "printUrl": "https://your-site/Kundli/Print", "cookie": "<ASP.NET_SessionId=...; .ASPXAUTH=...>" }
```

The print URL is already role-filtered by ASP.NET Forms auth.
