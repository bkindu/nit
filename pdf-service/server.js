/**
 * Optional Puppeteer PDF microservice for Nirmala Astrology.
 * ASP.NET posts { printUrl, cookie } after resolving the role server-side.
 * Role is NEVER trusted from this request body — only the print URL
 * (already filtered by Forms auth cookie) is rendered.
 *
 * Install:
 *   cd pdf-service
 *   npm install
 *   set PDF_API_KEY=change-me
 *   npm start
 */
'use strict';

const express = require('express');
const puppeteer = require('puppeteer');

const PORT = Number(process.env.PORT || 5055);
const API_KEY = process.env.PDF_API_KEY || '';

const app = express();
app.use(express.json({ limit: '1mb' }));

function authorize(req, res, next) {
  if (!API_KEY) return next();
  const key = req.get('X-Api-Key') || '';
  if (key !== API_KEY) {
    return res.status(401).json({ success: false, message: 'Unauthorized' });
  }
  return next();
}

app.get('/health', (_req, res) => res.json({ ok: true }));

app.post('/api/export-pdf', authorize, async (req, res) => {
  const printUrl = (req.body && req.body.printUrl) || '';
  const cookieHeader = (req.body && req.body.cookie) || '';
  if (!printUrl || !/^https?:\/\//i.test(printUrl)) {
    return res.status(400).json({ success: false, message: 'printUrl required' });
  }

  let browser;
  try {
    browser = await puppeteer.launch({
      headless: 'new',
      args: ['--no-sandbox', '--disable-setuid-sandbox', '--font-render-hinting=none']
    });
    const page = await browser.newPage();
    await page.setViewport({ width: 1240, height: 1754, deviceScaleFactor: 2 });

    if (cookieHeader) {
      // Forward ASP.NET Forms auth cookie(s) so Print action sees the same role.
      const url = new URL(printUrl);
      const parts = String(cookieHeader).split(';');
      const cookies = [];
      for (const part of parts) {
        const idx = part.indexOf('=');
        if (idx <= 0) continue;
        const name = part.slice(0, idx).trim();
        const value = part.slice(idx + 1).trim();
        if (!name) continue;
        cookies.push({
          name,
          value,
          domain: url.hostname,
          path: '/',
          httpOnly: true
        });
      }
      if (cookies.length) await page.setCookie(...cookies);
    }

    await page.goto(printUrl, { waitUntil: 'networkidle0', timeout: 120000 });
    await page.evaluate(async () => {
      if (document.fonts && document.fonts.ready) await document.fonts.ready;
    });
    // Ensure toolbar hidden for capture (CSS already hides on print)
    await page.addStyleTag({ content: '.print-toolbar{display:none!important}' });

    const pdf = await page.pdf({
      format: 'A4',
      printBackground: true,
      preferCSSPageSize: true,
      displayHeaderFooter: true,
      headerTemplate: `
        <div style="font-size:8px;width:100%;padding:0 12mm;color:#555;
          font-family:Noto Sans,sans-serif;">
          <span class="title"></span>
        </div>`,
      footerTemplate: `
        <div style="font-size:8px;width:100%;padding:0 12mm;color:#555;
          font-family:Noto Sans,sans-serif;display:flex;justify-content:space-between;">
          <span>Nirmala Astrology</span>
          <span>Page <span class="pageNumber"></span> of <span class="totalPages"></span></span>
        </div>`,
      margin: { top: '14mm', bottom: '16mm', left: '10mm', right: '10mm' }
    });

    res.set({
      'Content-Type': 'application/pdf',
      'Content-Disposition': 'attachment; filename="Kundli.pdf"',
      'Content-Length': pdf.length
    });
    return res.send(pdf);
  } catch (err) {
    console.error('[export-pdf]', err);
    return res.status(500).json({ success: false, message: err.message || 'PDF failed' });
  } finally {
    if (browser) await browser.close().catch(() => {});
  }
});

app.listen(PORT, () => {
  console.log(`Kundli PDF service on http://127.0.0.1:${PORT}`);
});
