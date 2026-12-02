# Nirmala Astrology — Full Web Portal & Admin Jyotish Software Suite

Full-width, bilingual (**English / Hindi**), **Light / Dark**-themed Vedic Astrology web portal & Admin desktop-parity software suite built on **ASP.NET MVC 5.3 (.NET Framework 4.8)**, **MySQL (`MySql.Data` ADO.NET)**, and **`Core.Calculations` (.NET Standard 2.0)** using authentic Lahiri (Chitra Paksha) ephemeris calculations.

---

## Architecture

- **`Core.Calculations`** (`.NET Standard 2.0`): Pure Vedic astronomy & astrology calculation library (Lahiri ayanamsa, VSOP87 Sun, planets, Panchang with Moonrise/Moonset, dual Karana, Day/Night Choghadiya, Amanta/Purnimanta lunar months, Kundali, 16 Vargas, Dashas, Ashtakavarga, Shadbala, Match Making, Numerology, Vastu, Palmistry, Varsh Phal, Lal Kitab, Muhurat, Bio-Rhythms, Graphology, Yog Research).
- **`Core.Calculations.Tests`** (`net10.0` xUnit): 300+ parity & regression tests.
- **`NirmalaAstrology_Web`** (`.NET Framework 4.8`, ASP.NET MVC 5.3): Full-width portal UI (`_PortalLayout.cshtml`), 5-tier RBAC (`Public`, `Guest`, `RegisteredFree`, `Paid`, `Admin`), server-side Free vs Premium field gating, daily usage rate limiting, Admin Console (`Areas/Admin`), and `/api/v1/*` REST API.

---

## Setup & Run Instructions

### 1. Database (MySQL)
Configure connection string `NirmalaAstrologyDB` in `NirmalaAstrology_Web/Web.config` (or `NirmalaAstrology_Web/App_Data/connection.local.config`).

Apply SQL scripts in order (or let `AuthService`, `CommerceSchemaService`, and `PortalSchemaService` bootstrap additive tables automatically at startup):
1. `NirmalaAstrology_Web/App_Data/bigrock/01_schema_and_seed.sql`
2. `NirmalaAstrology_Web/App_Data/04_tbl_native.sql`
3. `NirmalaAstrology_Web/App_Data/08_auth_report_permissions.sql`
4. `NirmalaAstrology_Web/App_Data/09_public_commerce.sql`
5. `NirmalaAstrology_Web/App_Data/10_portal_rbac_plans_cms.sql`

> Legacy columns on `tbl_native` and `tbl_match_det` are preserved untouched.

### 2. Build & Test
```powershell
# Run calculation engine unit tests
dotnet test e:\NirmalaAstrology\Core.Calculations.Tests\Core.Calculations.Tests.csproj

# Build web application
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" "e:\NirmalaAstrology\NirmalaAstrology_Web\NirmalaAstrology_Web.csproj" /p:Configuration=Debug /nologo /v:minimal
```

### 3. Run Locally
Open `e:\NirmalaAstrology\NirmalaAstrology.sln` in Visual Studio 2022 and run `NirmalaAstrology_Web` via IIS Express (`https://localhost:44341/`).
Default seeded Admin credentials come from `Web.config` (`DefaultAdminUser` / `DefaultAdminPassword`).

---

## 5-Tier RBAC & Access Matrix

| Tier | Role Code | Capabilities |
|------|-----------|--------------|
| **Public** | `Public` | Home (12-Rashi strip, Today's Panchang, 3D Mantra flip card), Articles, Pricing, basic lookups |
| **Guest Trial** | `Guest` | One-click Guest Trial cookie — 3 calculations/day (`tbl_usage_counter`) |
| **Registered Free** | `RegisteredFree` | 15 calculations/day, up to 3 saved birth profiles, basic Kundali/Match/Numerology/Vastu |
| **Paid / Pro** | `Paid` | Unlimited calculations & profiles, Detailed/Medium/Prashan Horoscope, Dashas, Vargas, Remedies, Bio-Rhythms, Graphology, PDF export |
| **Admin** | `Admin` | Unrestricted access to all 15+ Desktop Jyotish modules + full Admin Console (`/Admin/Dashboard`, `/Admin/Users`, `/Admin/Plans`, `/Admin/Mantras`, `/Admin/MasterData`, `/Admin/AccessConfig`, `/Admin/Audit`, `/Admin/Settings`) |

Admins can toggle any module field between **Free** and **Premium** live at `/Admin/AccessConfig` (`tbl_field_tier_config`). Locked fields are stripped server-side via `TieredField<T>` and rendered with `.premium-blur-lock`.

---

## Mantra JSON Schema (`/data/mantras.json`)

Mantras are loaded from `NirmalaAstrology_Web/data/mantras.json` and mirrored to `tbl_mantra`. Admins can edit or upload JSON live at `/Admin/Mantras`.

```json
{
  "version": 1,
  "mantras": [
    {
      "id": 1,
      "day": "Sunday",
      "deity": "Surya (Sun)",
      "title": "Surya Beej Mantra",
      "sanskrit": "ॐ ह्रां ह्रीं ह्रौं सः सूर्याय नमः",
      "transliteration": "Om Hraam Hreem Hraum Sah Suryaya Namah",
      "meaning": "I bow to Lord Surya...",
      "benefit": "Enhances confidence, health...",
      "count": 108,
      "audioUrl": ""
    }
  ]
}
```

---

## REST API Reference (`/api/v1/*`)

Supports both **Forms Auth cookies** and **Bearer HS256 JWT** (`Authorization: Bearer <token>`).

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/v1/panchang?date=YYYY-MM-DD&placeId=&lat=&lon=&tz=` | Cached daily Panchang (Tithi, Vaar, Nakshatra, Yoga, Dual Karana, Sun/Moon rise & set, Rahu/Gulika/Yamaganda/Abhijit, Day & Night Choghadiya, Amanta/Purnimanta, Samvat) |
| `GET` | `/api/v1/mantras?day=Sunday` | Mantras catalog from `/data/mantras.json` |
| `POST` | `/api/v1/location` | Persists active global city/GPS coordinates in cookies |
| `POST` | `/api/v1/guest-trial` | Activates 24-hour Guest Trial token |
| `POST` | `/api/v1/auth/token` | Exchanges `username` & `password` for an HS256 JWT bearer token |
| `POST` | `/api/v1/kundli` | Calculates Nirayana planetary positions + tier-gated Dashas & 16 Vargas |
| `POST` | `/api/v1/numerology` | Calculates Mulank, Bhagyank, Name Number + tier-gated Pyramid & remedies |
| `POST` | `/api/v1/vastu` | Evaluates plot & room directions + tier-gated Vastu remedies |
| `POST` | `/api/v1/match` | Computes compatibility + tier-gated Manglik analysis |
| `GET` | `/api/v1/profiles` | Returns authenticated user's saved birth profiles |
