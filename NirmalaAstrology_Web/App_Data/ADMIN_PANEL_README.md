# Admin Panel Extensions

Additive MySQL + ASP.NET MVC 5 Admin area features for NirmalaAstrology_Web.

## Apply schema

1. Prefer automatic bootstrap: `AdminPanelSchemaService.EnsureSchema()` runs from `Global.asax` on app start.
2. Or run manually: `App_Data/11_admin_panel_extensions.sql` in MySQL (safe to re-run; ignore duplicate-column errors).

New / extended objects:

- `tbl_place`: `state_name`, `is_active`, audit columns
- `tbl_app_user`: `licence_key`, `licence_expires_at`, `device_id_last`
- `tbl_mantra`: `is_active`, audit
- `tbl_remedy`, `tbl_admin_upload_batch`, `tbl_admin_upload_error`
- `tbl_desktop_auth_log`, `tbl_admin_email_log`, `tbl_client_chart_summary`

## Admin UI (Admin role only via `[AdminAuthorize]`)

| Area | URL |
|------|-----|
| Places + bulk | `/Admin/MasterData` |
| Articles + bulk | `/Admin/Articles` |
| Mantras JSON | `/Admin/Mantras` |
| Mantras DB + bulk | `/Admin/Mantras/DbList` |
| Remedies | `/Admin/Remedies` |
| Users + licence | `/Admin/Users` |
| Chart summary (read-only highlights) | `/Admin/ChartSummary` |
| Reports / PDF / email | `/Admin/Reports` |

UPSERT keys: Place=`name+state+country`; Article=`slug`; Mantra=`title+deity`; Remedy=`title+planet`; User=`email` (fallback mobile). Soft-active only (no hard deletes for masters).

## Desktop API

`POST /api/desktop/validate-user`

JSON body examples:

```json
{ "username": "demo", "password": "secret", "deviceId": "PC-001" }
```

```json
{ "licenceKey": "LIC-ABC", "deviceId": "PC-001" }
```

Response shape: `{ success, valid, role, licenceExpiresAt, token, message? }`.  
Token is HS256 JWT from `JwtTokenService` (not Forms cookie). Attempts log to `tbl_desktop_auth_log`.

VB.NET sample: `App_Data/docs/desktop-validate-user.vb`.

## Reports

- PDF: PDFsharp (+ letterhead when image present)
- Email: existing `EmailService` + `tbl_admin_email_log`
- Phaladesh report is template assembly from Remedies/Mantras/Articles/Chart Summary — **not** the full VB horoscope engine

## Tests

`Core.Calculations.Tests/AdminUpsertKeysTests.cs` covers UPSERT key normalization and licence expiry rules.
