# AGENTS.md — NirmalaAstrology

## Token-Saving Rules
- Read only files named in the task + this map; prefer diffs/changed files in replies.
- Reuse existing Controllers/Services/Repositories/Views/JS; ask at most one question.
- Never touch `bin/`, `obj/`, `packages/`, `.vs/`, or rewrite old `App_Data/**/*.sql` wholesale.
- No EF/EDMX/Designer.cs in this repo — do not invent them.
- Keep UI: light logo theme (vermilion `#C62828`, maroon `#5B151B`, gold `#F6C400`, cream `#FFF8E7`) in `Content/css/site.css`, Bootstrap 5.3, simple layouts. Spec: `NirmalaAstrology_Web/Design/NirmalaAstrology_Light_Page_Spec.md`.

## Razor CSHTML (HARD — repeats often)
- **Never** write brace-less `if` / `else` / `for` / `foreach` / `while` in `.cshtml`, including inside `@{ }`.
- Bad: `if (x > 0) lagna = x;` → `HttpParseException: Expected a "{" but found a "lagna"`.
- Good: `if (x > 0) { lagna = x; }` or a ternary.
- Rule file: `.cursor/rules/razor-cshtml-braces.mdc` (alwaysApply).

## 1. Snapshot
| Item | Value |
|------|--------|
| Solution | `NirmalaAstrology.sln` |
| Projects | **1**: `NirmalaAstrology_Web` (no BLL/DAL/Entities projects) |
| Stack | ASP.NET MVC **5.3.0**, .NET Framework **4.8**, C# **default** (no `LangVersion`) |
| Data | **MySQL** + ADO.NET (`MySql.Data` 8.0.33) via `DAL/DatabaseHelper.cs`; SQL + SPs — **not** EF/Dapper |
| DI | **None** — `new Service()` / `new Repository()` in controllers |
| Auth | Forms (`~/Auth/Login`); roles `Admin`, `Public` (`AuthService`) |
| Key NuGet | MVC 5.3, Bootstrap 5.3.2, jQuery 3.7.1, MySql.Data 8.0.33, Newtonsoft.Json 13, PDFsharp/MigraDoc 1.50, Jint/Esprima, Web.Optimization |
| Run | VS 2022 → IIS Express `https://localhost:44341/` |
| Conn name | `NirmalaAstrologyDB` (values in Web.config / optional `App_Data/connection.local.config`) |

`BundleConfig` exists but is **not** called from `Application_Start`. Layouts use CDN Bootstrap/jQuery.

## 2. Folder map (`NirmalaAstrology_Web/`)
| Path | Role |
|------|------|
| `Controllers/` | Public + tool controllers |
| `Areas/Admin/` | Dashboard, Articles, Appointments |
| `Models/`, `ViewModels/` | Entities / form VMs |
| `Views/Shared/_Layout.cshtml` | Public site |
| `Views/Shared/_AppLayout.cshtml` | Admin tools chrome |
| `Views/MatchMaking/_MatchPerson.cshtml` | Only feature partial |
| `Services/` | Calc, auth, commerce, reports (~39 files) |
| `Repositories/` | Place, Country, Customer, Zodiac, Native, MatchDet, KundliReport |
| `DAL/` | `DatabaseHelper` |
| `Helpers/CustomHtmlHelpers.cs` | FA icon, section heading |
| `Filters/AuthorizeAttributes.cs` | `AdminAuthorize`, `ReportAuthorize` |
| `App_Start/` | RouteConfig, FilterConfig, BundleConfig |
| `Content/css/site.css` | Active theme |
| `Scripts/Custom/` | kundli-*.js, site.js, custom.js |
| `App_Data/*.sql` | Schema/seed/SP scripts (MySQL) |

## 3. Database (MySQL — not SQL Server)
Canonical BigRock schema: `App_Data/bigrock/01_schema_and_seed.sql` (+ `09_public_commerce.sql`, `08_auth_report_permissions.sql`, `04_tbl_native.sql`).

| Table | PK / notes |
|-------|------------|
| `Zodiac` | `ZodiacId`; PascalCase cols |
| `Customer` | `CustomerId`; `PlaceId` default 0 (**no FK** in BigRock script) |
| `tbl_place` | `place_id`; `time_zone` VARCHAR; `summer_time_correction` |
| `tbl_country` | `country_id`, unique `country_name` |
| `tbl_app_user` | `user_id`; `password_hash`+`password_salt`; `is_active` |
| `tbl_app_role` | `role_id`; codes `Admin`,`Public` |
| `tbl_app_user_role` | PK(`user_id`,`role_id`) → user/role |
| `tbl_report_definition` | `report_code` unique; `public_allowed`/`admin_allowed`/`is_enabled`; `price_inr` |
| `tbl_service` | `service_code`; `is_active` |
| `tbl_appointment` | `booking_ref` unique; FK user/service (in `09_`); statuses below |
| `tbl_payment` | `order_id` unique; `gateway` default `ManualUpi` |
| `tbl_public_report_order` | `order_ref`; `birth_payload_json` MEDIUMTEXT |
| `tbl_article` | `slug` unique; `is_published` |
| `tbl_native` | Access migrate; `birth_date_text`/`birth_time_text` VARCHAR; `time_zone` **DECIMAL**; `temp_record`; `house_*`,`ua*`,`vm*` legacy — **do not rename/drop** |
| `tbl_match_det` | `id` + `field_01`…`field_36` opaque — **do not rename** |

**Statuses** (`Models/CommerceModels.cs`): appointment `PendingPayment|PendingApproval|Approved|Completed|Cancelled|Rejected`; payment `Pending|AwaitingVerification|Paid|Failed|Cancelled|Refunded`.

**SPs used**: `sp_SearchPlaces`, `sp_GetPlaceById`, `sp_InsertPlace`, `sp_GetAllCountries`, `sp_GetAllZodiacs`, `sp_GetZodiacByName`, `sp_GetZodiacById` (BigRock-safe defs in `App_Data/bigrock/06_stored_procedures_bigrock_safe.sql`). `PlaceRepository` often hits `tbl_place` with raw SQL; `CountryRepository` uses `sp_GetAllCountries`.

**Quirks**: older `App_Data/database.sql` has Pascal `Place`/`place`+`country` mismatch vs live `tbl_*`. Live DB name TODO: confirm (`nit` / `indu_astro` per scripts). No soft-delete column convention beyond `is_active` / `is_published` / `temp_record`.

## 4. Request flow
`Route` → global `HandleError` → `[AdminAuthorize]` / `[ReportAuthorize("CODE")]` / `[Authorize]` → Controller → Service/Repository → MySQL → View or `Json({ success, message, ... })`.

- Validation: **DataAnnotations** + `ModelState`; antiforgery on POSTs; client unobtrusive enabled in Web.config.
- Session: InProc 60m; birth data via `BirthDataSessionStore` / MatchMaking Session keys; API route `api/birth-data/session`.
- Errors: `Application_Error` → Trace; `ErrorController`; `TempData["SuccessMessage"|"ErrorMessage"]`.
- AJAX shape: `{ success: bool, message?: string, errors?: [] }` (+ payload fields as needed).
- Startup seeds: `AuthService.EnsureSchemaAndSeed`, `CommerceSchemaService.EnsureSchemaAndSeed`.
- AppSettings that matter (names only): `SiteName`, `Email:*`, `Payment:Gateway`, `Payment:UpiId`, `DefaultAdminUser`/`DefaultAdminPassword`.

## 5. Reusable code
- Filters: `Filters/AuthorizeAttributes.cs`
- Helpers: `Helpers/CustomHtmlHelpers.cs`
- Layouts: `_Layout`, `_AppLayout`
- Partial: `Views/MatchMaking/_MatchPerson.cshtml`
- JS: `Scripts/Custom/site.js`, `kundli-calculator.js`, `kundli-chart-svg.js`, `kundli-reference-engine.js`
- Calc entrypoints: `KundliCalculator`, `WorkingJavascriptKundliCalculator`, `KundliWorkflowService` (+ cache)
- PDF: PDFsharp/MigraDoc + `Services/Reports/`

## 6. UI/UX
- Theme: light, logo-based (vermilion `#C62828`, maroon `#5B151B`, gold `#F6C400`, cream `#FFF8E7`); `glass-card` (white card), `btn-gold` (primary), fixed navbar, `#toastContainer`, `#preloader`.
- Bootstrap **5.3.2** CDN; Font Awesome + Bootstrap Icons local under `Content/vendor/`; AOS 2.3.4; Poppins.
- jQuery 3.7.x CDN; jquery.validate present; **no** DataTables/Select2 found.
- Public pages → `_Layout`; admin tools → `_AppLayout` (Places modal).
- Feedback: TempData alerts + Bootstrap toasts; Bootstrap validation classes.
- Responsive: navbar collapse; mobile-first Bootstrap grid.

## 7. Conventions
- Namespaces: `NirmalaAstrology_Web.{Controllers|Services|Repositories|Models|ViewModels|Filters|DAL|Helpers}`
- Controllers thin-ish; business in `Services/`; SQL in `Repositories/` or services.
- ViewModels for multi-section pages; Models for forms/entities.
- **Sync only** (no `async Task` controllers found).
- XML docs on some public APIs; Trace logging on catch.

## 8. New feature workflow
1. SQL script under `App_Data/` (additive) → 2. Model → 3. ViewModel → 4. Service (+ Repository if CRUD) → 5. Controller + `[AdminAuthorize]`/`[ReportAuthorize]` → 6. View (`_Layout` or `_AppLayout`) → 7. JS in `Scripts/Custom/` if needed → 8. Route/nav/`tbl_report_definition` seed → 9. Manual test IIS Express.

## 9. Do / Don't
**Do:** match the light logo theme (cream page, white cards, vermilion primary, maroon headings); Forms auth + role checks; parameterized SQL; reuse Kundli services; keep `tbl_native`/`tbl_match_det` columns; JSON `{success,message}`.

**Don't:** add EF/DI without ask; change calc formulas casually; commit secrets/SMTP passwords; drop legacy Access columns; register unused BundleConfig without verifying CDN parity; invent SQL Server/EDMX.

## 10. Changelog
- 2026-10-07: Role-filtered Kundli print/PDF (`KundliSectionCatalog`, `/Kundli/Print`, optional `pdf-service` Puppeteer).
- 2026-11-28: Light logo theme in `site.css` (dark theme removed), simplified public navbar and footer, grouped admin sidebar, trimmed home page, Numerology inline CSS moved to `site.css`, page spec in `Design/NirmalaAstrology_Light_Page_Spec.md`.
