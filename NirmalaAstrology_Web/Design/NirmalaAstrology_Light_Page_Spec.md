# Nirmala Astrology - Light Logo Theme: Page Spec for Figma

This spec describes every page of the MVC site after the light, logo-based redesign. It is written so each page can be drawn in Figma as a desktop frame (1440 px) and a mobile frame (390 px).

Status legend:
- **Built**: already implemented in the CSS/views after the redesign.
- **Proposed**: design direction for the next pass. Not yet implemented.

---

## 1. Foundations

### 1.1 Frames and grid
- Desktop frame: 1440 x auto. Content width 1200 px, centered. 12 columns, 24 px gutters.
- Mobile frame: 390 x auto. 4 columns, 16 px gutters, 16 px side margin.
- Section vertical padding: 64 px desktop, 40 px mobile.
- Spacing scale (8 pt): 4, 8, 12, 16, 24, 32, 40, 56, 64.

### 1.2 Color tokens (from the logo)

Sampled from `Images/logo.png` (vermilion ring band, maroon ring, gold ring, cream). Confirm final hex with the original logo artwork using the Figma eyedropper.

| Token | Hex | Use |
|---|---|---|
| `primary` | `#C62828` | Primary buttons, links, active nav, icons |
| `primary-dark` | `#A31F1F` | Primary hover |
| `maroon` | `#5B151B` | Headings, navbar text, footer band, secondary button text |
| `gold` | `#F6C400` | Logo gold: rules, badges, footer headings, social hover |
| `gold-dark` | `#9A7400` | Gold text on light backgrounds (use bold or 18 px+) |
| `gold-tint` | `#FFF1C2` | Icon circles, badges, selected states |
| `page-bg` | `#FFF8E7` | Cream page background |
| `surface` | `#FFFFFF` | Cards, inputs, navbar, tables |
| `border` | `#E8D9CF` | Card and input borders |
| `ink` | `#24191A` | Body text |
| `muted` | `#765F60` | Secondary text, captions |
| `success` | `#2E8B67` | Verified / paid / confirmed |
| `warning` | `#C47B18` | Pending |
| `danger` | `#C62828` | Errors, required markers |
| `chart-bg` | `#FFFEF5` | Kundli chart frame, with `#D2691E` 2 px border |

Contrast notes: `primary` on white is about 5.6:1 (passes AA). `gold-dark` on cream is about 4.1:1, so use it only for bold or large text. Body text `ink` on cream is well above 12:1.

### 1.3 Typography (Poppins, weights 300-800)
| Style | Size / line height | Weight | Color |
|---|---|---|---|
| Hero title | 56 / 67 (desktop), 32 / 40 (mobile) | 800 | maroon |
| Section title | 35 / 44 (desktop), 24 / 32 (mobile) | 700 | maroon |
| Page title (admin) | 27 / 36 | 700 | maroon |
| Card title | 18 / 26 | 600 | ink |
| Body | 16 / 26 (desktop), 15 / 24 (mobile) | 400 | ink |
| Muted / caption | 13 / 20 | 400 | muted |
| Label | 13 / 20 | 500 | ink |
| Button | 13 / 18, uppercase, letter-spacing 1 px | 600 | per button |

### 1.4 Shape, elevation, motion
- Radius: cards 16 px, inputs and small panels 8 px, pill buttons 50 px, icon circles 50%.
- Card shadow: `0 8px 24px rgba(91, 21, 27, 0.08)`. Hover: 1 px gold border and `0 8px 24px rgba(246, 196, 0, 0.22)`.
- Hover lift: translateY(-3 px) to -4 px, 200-300 ms ease.
- Focus ring for inputs: 3 px `rgba(198, 40, 40, 0.12)` with a primary border.

---

## 2. Components

| Component | Spec | Code hook |
|---|---|---|
| Primary button | Vermilion fill, white text, pill, 10 x 28 padding | `.btn-gold` (also used for the primary CTA) |
| Outline gold button | 2 px vermilion outline, vermilion text; fills vermilion on hover | `.btn-outline-gold` |
| Outline maroon button | 2 px maroon outline and text; fills maroon on hover | `.btn-outline-light` |
| Card | White, 1 px border, 16 px radius, card shadow | `.glass-card` |
| Input | White, 1 px border, 8 px radius, 10 x 16 padding. Focus: primary border + ring | `.glass-input` |
| Input group prefix | Cream fill, border, maroon icon | `.glass-input-group` |
| Radio / checkbox | Checked fill is vermilion | `.form-check-input:checked` |
| Navbar | White, 3 px gold bottom rule, maroon links, vermilion underline on active | `#mainNavbar` |
| Footer | Maroon band, cream text, gold headings, gold social circles | `.site-footer` |
| Place search dropdown | White panel, hover row is gold tint | `.place-dropdown`, `.place-item` |
| Accordion (FAQ) | Card per item, open row text vermilion on cream | `.accordion-button` |
| Toast | White card, colored left border (success green, error red) | `.toast`, `.toast-success`, `.toast-error` |
| Loading overlay | Cream 75% scrim, white panel, vermilion/gold spinner | `.spinner-overlay`, `.spinner-circle` |
| Panchang card | White card with gold border, 2-column label/value grid | `.home-panchang-card` |
| Service card | White card, icon in vermilion, title, one-line caption | `.home-service-card` |
| Zodiac badge | 38 px gold-tint circle with maroon text | `.home-zodiac-badge` |
| Table | White, header row gold-tint with maroon text, 1 px border | `.table-dark` (restyled light) |
| Admin sidebar | White, 240 px, group labels in muted caps, active item vermilion on pink tint | `.app-sidebar`, `.app-nav-group` |
| Admin header | White, 3 px gold bottom rule | `.app-header` |
| Stepper (proposed) | Three numbered steps: active vermilion, done green check, upcoming muted | Proposed |
| Chart frame | `chart-bg` panel, 2 px `#D2691E` border, 16 px radius | Kundli chart HTML |
| Alert | Success green / danger red left border on white | Bootstrap alert |

---

## 3. Public site (layout: `_Layout`)

### 3.1 Global chrome
- **Navbar (Built)**: logo + "Nirmala Astrology" + tagline "A Group of Scholars | Estd. 1974". Links: Home, Kundli, Match Making, Zodiac, Articles, Book, Contact, then Login (guest) or My Account + Logout (member) or Admin + Logout (admin). Right CTA: "Generate Kundli" (vermilion button, scrolls to the Kundli form on home). Mobile: collapses into a menu panel on white.
- **Footer (Built)**: four columns: brand (logo, about text, social icons), Quick Links (Home, Zodiac Signs, Contact Us, Payment / UPI, Admin Login, Articles), Our Services (Generate Kundli, Match Making, Reports & Pricing, Book Consultation), Contact Us (Patiala and Mohali addresses, phone, email, website). Bottom line: copyright and "Estd. 1974".
- **Preloader (Built)**: cream full-screen with a zodiac spinner and "NIRMALA ASTROLOGY" in maroon.
- **Place modal (Built)**: "Add New Place" form. Admin use only.

---

### 3.2 Home - `/` (Home/Index)
- **Layout / auth**: `_Layout`, public. Admins are redirected to the admin dashboard.
- **Purpose**: one clear message and two actions: generate a Kundli, or read about services.

**Sections (top to bottom) - Built**
1. Hero (cream-to-white gradient, 110 px top padding under the fixed navbar):
   - Badge: "Trusted since 1974"
   - H1: "Nirmala *Astrology*" (gold word)
   - Sub: "A Group of Scholars - Vedic Kundli, match making and consultations"
   - CTAs: **Generate Kundli** (primary, scrolls to form), **Book appointment** (outline maroon)
   - Right: Today's Panchang card (Tithi, Nakshatra, Yoga, Karan, Paksha, Vaar, Moon sign, Sun sign, Sunrise, Sunset). Fallback text when unavailable.
2. Our Services: three cards in one row (stacks on mobile):
   - Free Kundli PDF - "A 2-page basic chart report" (to `PublicReport/BasicHoroscope`)
   - Match Making - "Ashtakoot guna milan for two people" (to `MatchMaking`)
   - Book Consultation - "Pre-appointment visit in Patiala or Mohali" (to `Appointment`)
3. Generate Your Kundli (form card, cream-white section):
   - Full name * (text, letters and spaces)
   - Date of birth * (date)
   - Time of birth * (time)
   - Gender (radio: Male default, Female, Other) - one row
   - Birth place * (search box, default "PATIALA"; 2+ characters; dropdown of matches)
   - Hidden and auto-filled: place ID, latitude, longitude, timezone
   - Buttons: **Generate Kundli** (primary), **Free PDF** (outline gold), **Clear** (outline maroon)
   - Validation: one summary at top, inline message under each field.
4. FAQ: accordion, first item open, cards with a gold question icon.

**Mobile**: hero text stacks above the panchang card; service cards become a single column; form fields are single column; buttons are full width.

**States**
- Form submitting: primary button disabled, spinner overlay.
- No place selected: toast "Please select your birth place."
- Panchang unavailable: muted text inside the card.

**Proposed changes (not built)**: none beyond the above; the zodiac grid was removed from home and is reachable from the navbar and footer.

---

### 3.3 Zodiac index - `/Zodiac` (Zodiac/Index)
- **Layout / auth**: `_Layout`, public.
- **Sections**: page heading and breadcrumb, then a grid of 12 sign cards (symbol, English name, Hindi name, element). Each card links to the detail page.
- **Current**: uses older header classes (`page-header`), so it looks different from other pages. **Proposed**: use the same section heading and card style as home.
- **Mobile**: 2 columns.

### 3.4 Zodiac detail - `/Zodiac/{name}` (Zodiac/Detail)
- **Auth**: public. Unknown sign returns 404.
- **Sections**
  1. Breadcrumb: Zodiac / {Sign}
  2. Header card: large icon circle (gold tint), name, Hindi name, description.
  3. Four info cards: Lucky day, Lucky number, Lucky colour, Planet.
  4. Element and Nature cards.
  5. Personality, Characteristics, Strengths / Weaknesses, Career / Love, Health / Finance cards.
  6. Compatible signs: row of pill buttons.
  7. Sidebar (desktop): list of all 12 signs (current highlighted), Quick Info table, "Generate Now" CTA to the home Kundli form.
- **Mobile**: sidebar moves below the content.
- **No forms.**

### 3.5 Articles index - `/Articles`
- **Auth**: anonymous.
- **Sections**: heading, grid of up to 50 published article cards (cover image or placeholder icon, title, summary cut at 120 characters).
- **Empty state**: "No articles yet" message with a home link.

### 3.6 Article detail - `/Articles/{slug}`
- **Auth**: anonymous. Missing article returns 404.
- **Sections**: "All articles" back link, card with title, date, cover image, short summary, then the article body (HTML from the admin editor, rendered as-is).
- **Mobile**: image full width, body at 15 px.

### 3.7 Contact - `/Contact`
- **Auth**: anonymous. Admins are redirected to the dashboard.
- **Left card**: contact person (Indu Sharma), phone (98551-10123, pre-appointment only), email, website, two addresses (Patiala, Mohali), team list, and a **Payment / UPI** button.
- **Right card (form)**:
  - Your name * (text, max 100)
  - Your email * (email, max 150)
  - Subject * (text, max 200)
  - Message * (textarea, max 2000)
  - Button: **Send message** (primary). AJAX POST to `Contact/SendEmail`, toast on success/failure, form resets on success.
- **Mobile**: left card first, then the form.

### 3.8 Payment - `/Payment`
- **Auth**: anonymous. Admins are redirected.
- **Sections**: heading, card with the UPI QR image and UPI ID (QR on white plate), "Secure payment notes" card with contact details.
- **Buttons**: **Open UPI app** (primary; `upi://pay` deep link), **Book appointment** (outline).
- **No form.**

### 3.9 Reports & Pricing - `/PublicReport` (PublicReport/Index)
- **Auth**: anonymous. Shows reports where the report is enabled and public.
- **Sections**: heading, grid of report cards (name, FREE badge or price, one-line description).
- **Card actions**:
  - Basic Kundli (`KUNDLI_BASIC`): **Generate free Kundli PDF** (primary)
  - Basic Numerology (`NUMEROLOGY_BASIC`): **Generate free PDF** (primary). Note: the target is admin-only (see flags).
  - Other reports: "Available via consultation" text with a Book link.
- **Mobile**: one column.

### 3.10 Free Kundli PDF form - `/PublicReport/BasicHoroscope`
- **Auth**: anonymous. Redirects to Access Denied if the report is disabled.
- **Form fields** (all required; sample values pre-filled):
  - Name (text)
  - Day (number 1-31), Month (number 1-12), Year (number, min 1900)
  - Hours (0-23), Minutes (0-59)
  - Place (text)
  - Latitude (number, DD.MM), Longitude (number, DD.MM), Timezone (number, HH.MM)
- **Buttons**: **Download FREE PDF** (primary, downloads in place), **Preview / Print** (outline; opens preview).
- **Note**: this form takes raw coordinates. Use the place search from the home form in a future pass (see flags).

### 3.11 Free Numerology PDF form - `/PublicReport/BasicNumerology`
- **Fields**: Name * (text), Date of birth * (date), Nick name (text, optional).
- **Buttons**: **Download FREE PDF**, **Preview / Print**.

### 3.12 Report preview (PDF) - from BasicHoroscope / BasicNumerology `mode=preview`
- **Layout**: title "Report preview", toolbar on the right: **Download PDF** (primary), **Print** (outline).
- **Body**: PDF frame (80 vh, 1 px border, white background).
- **Note**: the title currently reads "Single-page report preview", but the report can be two pages or a numerology report. Use a generic title in the Figma version: "Your report is ready".

### 3.13 Book appointment - `/Appointment` (Appointment/Index)
- **Auth**: page is visible to everyone. Booking requires login.
- **Guest state**: alert "Sign in or register to book" with **Sign in** (primary) and **Register** (outline). No submit button.
- **Logged-in form**:
  - Service (select; fee updates when changed)
  - Date (date, min today, default tomorrow)
  - Time (select; loaded for the chosen date from `AvailableSlots`)
  - Name, Email, Mobile (text)
  - Notes (textarea, optional)
  - Button: **Proceed to Payment** (primary) - goes to the Pay page.
- **Mobile**: single column.

### 3.14 Pay appointment - `/Appointment/Pay/{id}`
- **Auth**: logged in; owner only (others get 404).
- **Sections**: booking summary card (service, date, time), amount-due box (large amount, UPI ID), **Open UPI / QR page** (outline), form.
- **Form**: Transaction reference * (text, min 6 characters, trimmed, max 64).
- **Button**: **Submit payment reference** (primary) - goes to appointment details with a confirmation message.

### 3.15 Appointment details - `/Appointment/Details/{id}`
- **Auth**: owner or admin. Others get 401.
- **Sections**: card with a two-column table: booking ref, service, date and time, amount, payment status, appointment status, order ID, transaction reference.
- **Status badges**: Pending (warning), Approved / Paid (success), Cancelled / Rejected (danger).
- **Buttons**: **Pay now** (primary, only when status is PendingPayment), **My account** (outline).
- **Proposed**: show the success message after payment (currently not displayed).

### 3.16 Kundli calculator - `/Kundli` (Kundli/Index)
- **Layout / auth**: public, `_Layout`. Separate from the home form; calculates on the same page.
- **Sections**: banner, form card, then results after submit.
- **Form**: Name (text), Gender (select: Male, Female, Other), Day, Month, Year, Hour (0-23), Minute (select), Place (select; currently Patiala only).
- **Button**: **Generate Kundli** (primary).
- **Results**: summary cards, North Indian chart (diamond, 12 houses, chart frame), planets table, ayanamsa bar.
- **Mobile**: chart scales to full width.

### 3.17 Kundli result - `/Home/KundliResult` (Kundli/Result)
- **Layout / auth**: public. Admins see the full admin layout; others see the public layout with limited content.
- **Data**: from session or local storage. No form.
- **Header**: name, date of birth, time, place, calculation status.
- **Actions**: **Download PNG**, **Export PDF** (primary), **Print view** (outline), **Letterhead PDF**.
- **Sections (current)**: birth data, calendar, Suryodaya and Taatkalik panchang, hora, ghat, misc tables; planet table and chart; house percentages; graha and bhava bala; special lagnas; upagrahas; avastha; yogas; ashtakavarga; 16 vargas; bhava / Chalit; Vimshottari dasha; database readings.
- **Proposed**: group into tabs (Panchang, Planets, Houses, Dasha, More) with the chart and summary at the top. Keep every table; move them behind tabs.
- **Mobile**: tables scroll horizontally inside the card.

### 3.18 Kundli print - `/Kundli/Print`
- **Layout**: standalone A4 page (no site chrome). Toolbar at top (hidden when printing): **Print / Save as PDF** (primary), **Close** (outline), role badge.
- **Content**: birth data, then sections depending on the viewer's role (public sees a basic subset; admin sees all).
- **Print styles**: cream/white paper, maroon headings, `letterhead-print.css`.

### 3.19 Match Making - `/MatchMaking` (MatchMaking/Index)
- **Layout / auth**: `_AppLayout`, public (role-filtered content).
- **Header**: heading + role badge.
- **Two person panels (Male, Female)** - same fields in each:
  - Name (text)
  - Date of birth * (date)
  - Hour (1-12), Minute, AM / PM (radio)
  - Birth place (search; fills hidden fields), Latitude, Longitude, Timezone (read-only)
- **Buttons**: **Calculate Gunas** (primary), **Load from records** (outline; admin only).
- **Result**: two chart hosts, Ashtakoot milan table with total, Manglik and dosha section, final conclusion.
- **Result actions**: **Export PDF** (primary), **Print view** (outline).
- **Mobile**: person panels stack; the first panel is Male.

### 3.20 Match Making print - `/MatchMaking/Print`
- **Layout**: standalone A4 with the same sections as the screen result, page numbers in the footer, optional auto-print.
- **Toolbar** hidden when printing.

---

## 4. Accounts and access (layout: `_Layout`)

### 4.1 Login - `/Auth/Login`
- **Card** (centered, 420 px desktop): heading "Sign in", subtitle "Admin and customer accounts".
- **Fields**: Username (text), Password (password), Remember me (checkbox).
- **Buttons**: **Sign in** (primary, full width).
- **Links**: Create account, Forgot password.
- **Redirect after login**: admin to dashboard, customers to My Account.

### 4.2 Register - `/Account/Register`
- **Fields**: Display name * (max 120), Email * (email), Mobile (optional, max 20), Username * (3-64), Password * (8-100), Confirm password * (must match).
- **Buttons**: **Create account** (primary). Link: Already have an account? Sign in.

### 4.3 Forgot password - `/Account/ForgotPassword`
- **Field**: Email * (email).
- **Button**: **Send reset** (primary).
- **Note**: sends a temporary password when SMTP is configured; otherwise shows an error.

### 4.4 Change password - `/Account/ChangePassword`
- **Fields**: Current password *, New password * (8-100), Confirm new password * (must match).
- **Button**: **Update password** (primary). Redirects to My Account with a message.

### 4.5 My Account - `/Account`
- **Layout**: two columns on desktop (profile left, appointments right).
- **Profile card**: Display name * (text), Email * (text), Mobile (text), Username (read-only). Button: **Save profile** (primary), **Change password** (outline).
- **Appointments card**: table with columns Ref, Service, When, Amount, Status, View (link to details). Empty state: "No appointments yet" with a **Book** button.

### 4.6 Access denied - `/Auth/AccessDenied`
- **Card**: "Access denied" title, one-line message, buttons **Public site** (outline) and **Admin login** (primary).

### 4.7 Error pages (standalone, no site layout)
- **404 - `/Error/NotFound`**: centered card, cream background, small logo, "Page not found", home button.
- **500 - `/Error/Index`**: centered card, cream background, small logo, "Something went wrong", short retry text, **Return home** (primary).
- **Generic error - `Shared/Error`**: same look as 500. Proposed: remove the nested HTML document (see flags).

---

## 5. Admin and tools (layout: `_AppLayout`)

All admin tools use the same shell:
- Header: logo, "Nirmala Astrology / Admin Workspace", user name, Logout.
- Sidebar groups: **Kundli** (Birth Data, Kundli, Official Report, Match Making, Numerology, Palmistry), **Reports & Muhurta** (Muhurat, Vivah Muhurta, Gochar, Varsh Phal, Lal Kitab), **Records** (Search Records), **Admin** (Admin Home, Appointments, Articles, Places).
- Content: breadcrumb, page title, one card per task, results below the form.
- Footer line: address and phone, muted.

Common page pattern: **Title + one line description -> input card -> results card(s)**.

### 5.1 Admin dashboard - `/Admin/Dashboard`
- **Header**: "Signed in as {name}".
- **Tool grid**: 14 tiles in 4 columns (desktop), 2 (mobile). Tiles grouped under the same four sidebar groups.
- **Email test card**: To (email, default admin address), button **Send test email** (primary).
- **Report permissions table**: Code, Name, Public, Admin, Enabled (Yes / No badges).

### 5.2 Birth Data (entry sheet) - `/BirthData` or `/BirthData/Index/{id}`
- **Layout**: three-step stepper: **1 Person**, **2 Time and place**, **3 Report**. Each step is one card; Next and Back buttons (proposed; currently one long form).
- **Step 1 - Person**:
  - Name * (text)
  - Nick name (text)
  - Father's name (text)
  - Gender (radio: Male, Female)
- **Step 2 - Time and place**:
  - Date of birth * (date)
  - Hour (1-12) *, Minute (0-59) *, AM / PM (radio)
  - Birth place * (search, fills place ID, place name, country)
  - Latitude, Longitude, Timezone (read-only, shown as badges e.g. "IST - UTC +05:30")
  - Reference / address (text), Remarks (text)
- **Step 3 - Report**:
  - Report (radio): Kundli, Detailed horoscope, Medium horoscope, Match making
  - Save record (checkbox)
  - Buttons: **Generate Kundli** (primary), **Save and generate** (outline), **Match making** (outline), **Numerology** (outline), link **Search records**.
- **States**: missing required field -> summary at the top + inline messages; success -> goes to Kundli result.

### 5.3 Records - `/Records`
- **Filters** (one row, wraps on mobile): Name, Place, Date (dd.MM.yyyy), Address, Sr. no. Buttons: **Search** (primary), **Clear** (outline).
- **Table**: ID, Name, G, Date, Time, Place, Address, actions **Load** (outline) and **Delete** (danger, confirm dialog).
- **Footer**: "Total N, page X" and numbered pages (max 20).
- **Empty state**: "No records match. Try fewer filters."

### 5.4 Muhurat - `/Muhurat`
- **Form**: Date * (date), Place * (search). Button **Calculate muhurat** (primary).
- **Results**: three cards: Abhijit, Rahu Kaal, Chatur-Ghatika table, plus Kaal Shuddhi notes.

### 5.5 Vivah Muhurta - `/VivahMuhurta`
- **Form**: From * (date), To * (date). Button **Search saahe** (primary).
- **Results**: one card per day: Lagna, Remarks table.
- **Note**: data is seeded only for 16 Apr 2016 to 12 Mar 2018 (shown as an info line).

### 5.6 Gochar - `/Gochar`
- **Requires birth data**: if missing, show warning card with **Enter birth data** button (to Birth Data).
- **Form**: Transit date * (date, default today). Button **Calculate gochar** (primary).
- **Results**: one row per planet with reading text, then notes.

### 5.7 Varsh Phal - `/VarshPhal`
- **Requires birth data**: same warning pattern.
- **Form**: Target year (number, 1900-2100). Button **Calculate varsh phal** (primary).
- **Results**: Varsh Parvesh, Lagna and Nakshatra, Muntha, tables for Varsh graha spasta, Mudda dasha, Sahams.

### 5.8 Lal Kitab - `/LalKitab`
- **Requires birth data**: same warning pattern.
- **Form**: Age year (number, 1-110), Remedy mode (radio: Janam, Varsh). Button **Calculate Lal Kitab** (primary).
- **Results**: 12-house remap table, Janam and Varsh planet tables, remedies list.

### 5.9 Numerology (admin) - `/Numerology`
- **Form**: Name * (text), Date of birth * (date), Nick name (text), Vehicle or PAN (text). Button **Reveal my numbers** (primary).
- **Results**: four number cards (Life Path, Destiny, Soul Urge, Personality), each with a colour dot: number, title, interpretation. Summary table below. Admin extended section.
- **Actions after results**: **Reports & pricing** (outline), **Also get your basic Kundli** (outline).
- **Note**: the old inline CSS was moved into `site.css`; the number colours are kept for quick reading.

### 5.10 Palmistry (admin) - `/Palmistry`
- **Layout**: `_AppLayout`.
- **Form**: Native name (text), Mount code, Lucky code, Remedy code (selects), Palm features (checkbox list grouped by category, at least one required). Button **Build reading** (primary).
- **Results**: summary card; "Full text" expandable section.

### 5.11 Appointments (admin list) - `/Admin/Appointments`
- **Filters**: Status (select: All, PendingPayment, PendingApproval, Approved, Completed, Cancelled, Rejected), Search (ref, name, email, mobile). Button **Search**.
- **Table**: Booking, Customer (name and email), Service, When (date and time), Amount, Payment, Status, Created, **Open** (outline).
- **Footer**: "Page n of m, total N", **Prev** / **Next** buttons.
- **Empty state**: "No bookings match these filters."

### 5.12 Appointment detail (admin) - `/Admin/Appointments/Details/{id}`
- **Header**: booking ref, customer name, email, mobile.
- **Booking card**: service, when, amount, payment status, status, notes, admin notes, approved time.
- **Payment card** (when a payment exists): order ID, transaction ref, gateway and status. Buttons: **Mark paid (verified)** (success), **Reject payment** (danger).
- **Status card**: select (Approve, Reject, Cancel, Complete, Pending approval), admin notes (textarea), **Save status** (primary).
- **Link**: Back to list.

### 5.13 Articles (admin list) - `/Admin/Articles`
- **Header**: title + **New article** (primary).
- **Table**: Title, Slug, Published (Yes / Draft badge), Updated (date and time), actions **Edit** (outline), **View** (outline, opens public page), **Delete** (danger, confirm).
- **Empty state**: "No articles yet."

### 5.14 Article editor - `/Admin/Articles/Edit/{id}`
- **Card**: heading "New article" or "Edit article".
- **Fields**:
  - Title * (max 200)
  - Slug (max 220, optional; auto from title if empty)
  - Short summary (textarea, max 500)
  - Content (HTML textarea, 14 rows, required)
  - Cover image (file: jpg, jpeg, png, gif, webp; 2 MB) with current image preview
  - Published (checkbox)
- **Buttons**: **Save** (primary), **Cancel** (outline).

---

## 6. Print and PDF previews (layout: none or preview shell)

- **Report preview (admin) - `/Report/KundliPreview`**: admin layout. Title "Official Kundli PDF". Iframe (82 vh, white). Buttons: **Export PDF** (primary), **Print** (outline, new tab), **Back to chart** (outline).
- **Report print shell (admin) - `/Report/KundliPrint`**: cream background (was dark). Shows the PDF and opens the print dialog automatically.

---

## 7. Flags and decisions for the next pass

These were found while writing this spec. Each is listed with a proposed fix. None is removed from code yet.

| Item | Where | Proposed action |
|---|---|---|
| Dead views with no route or link | `Views/Home/About.cshtml`, `Views/Home/Contact.cshtml` (template text), `Views/Zodiac/Details.cshtml` (duplicate of Detail), `Views/Kundli/Index1.cshtml` (stale copy) | Delete after confirmation. Not deleted in this pass. |
| Generic error page nests a full HTML document inside `_Layout` | `Views/Shared/Error.cshtml` | Set `Layout = null` so it renders standalone. |
| Numerology is admin-only, but reachable from public pages | `PublicReport/Index` "Generate free PDF" card for `NUMEROLOGY_BASIC`; guests are sent to login | Decide: make a public numerology PDF, or hide the card for guests. |
| Match Making "Load from records" is admin-only | MatchMaking page | Show only for admins. |
| Preview title says "Single-page" | `PublicReport/BasicHoroscopePreview` | Use "Your report is ready". |
| Free PDF form takes raw coordinates | `PublicReport/BasicHoroscope` | Replace with the place search used on home. |
| Home Generate button only runs AJAX | Home form | Form posts through script; the server action `GenerateKundli` is unused from this button. Keep, but document. |
| Footer social icons use placeholder links | `_Layout` footer | Add real profile URLs or hide icons. |
| Appointment success message not shown | `Appointment/Details` | Show the TempData success message. |
| Kundli form on `/Kundli` has a place list with only Patiala | `Kundli/Index` | Use the place search. |
| Kundli result is long | `Kundli/Result` | Group into tabs (proposed in section 3.17). |
| Some inline dark CSS remains in tool pages | `MatchMaking/Index` and `Kundli/Index` inline `<style>` blocks | Move into `site.css` in the next pass. |

---

## 8. Figma file structure (suggested)

- Page 1: Foundations (colors, type, spacing, icons, logo lockups).
- Page 2: Components (buttons, inputs, cards, navbar, footer, tables, sidebar, stepper, chart frame).
- Page 3: Public (Home, Zodiac, Articles, Contact, Payment, Reports, Appointment, Kundli, Match Making).
- Page 4: Accounts (Login, Register, Forgot, Change password, My Account, Access denied, 404, 500).
- Page 5: Admin tools (Dashboard, Birth Data, Records, Muhurat, Vivah Muhurta, Gochar, Varsh Phal, Lal Kitab, Numerology, Palmistry, Appointments, Articles).
- Page 6: Print and PDF (Kundli print, Match Making print, report preview).

Each screen: desktop 1440 frame and mobile 390 frame, named `{Area} / {Page} / {Desktop|Mobile} / {State}`.
