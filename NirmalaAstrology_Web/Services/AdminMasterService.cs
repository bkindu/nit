using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    public sealed class AdminMasterService
    {
        private readonly AuthService _auth = new AuthService();
        private readonly ArticleService _articles = new ArticleService();

        // ---------- Places ----------
        public PagedResult<PlaceModel> SearchPlaces(string q, string status, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(5, Math.Min(200, pageSize));
            var result = new PagedResult<PlaceModel> { Page = page, PageSize = pageSize };
            string where = "WHERE 1=1";
            var pars = new List<MySqlParameter>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                where += " AND (place_name LIKE @q OR country_name LIKE @q OR IFNULL(state_name,'') LIKE @q)";
                pars.Add(new MySqlParameter("@q", "%" + q.Trim() + "%"));
            }
            if (string.Equals(status, "active", StringComparison.OrdinalIgnoreCase))
                where += " AND IFNULL(is_active,1)=1";
            else if (string.Equals(status, "inactive", StringComparison.OrdinalIgnoreCase))
                where += " AND IFNULL(is_active,1)=0";

            using (var db = new DatabaseHelper())
            {
                result.TotalCount = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_place " + where, pars.ToArray()));
                pars.Add(new MySqlParameter("@lim", pageSize));
                pars.Add(new MySqlParameter("@off", (page - 1) * pageSize));
                var dt = db.ExecuteDataTable(@"
SELECT place_id, place_name, country_name, latitude, longitude, time_zone, summer_time_correction,
       state_name, IFNULL(is_active,1) AS is_active
FROM tbl_place " + where + @"
ORDER BY place_name, country_name
LIMIT @lim OFFSET @off", pars.ToArray());
                foreach (DataRow row in dt.Rows)
                {
                    result.Items.Add(new PlaceModel
                    {
                        PlaceID = Convert.ToInt32(row["place_id"]),
                        PlaceName = Convert.ToString(row["place_name"]),
                        CountryName = Convert.ToString(row["country_name"]),
                        Latitude = Convert.ToDecimal(row["latitude"]),
                        Longitude = Convert.ToDecimal(row["longitude"]),
                        TimeZone = Convert.ToString(row["time_zone"]),
                        SMTCorr = Convert.ToString(row["summer_time_correction"]),
                        StateName = row.Table.Columns.Contains("state_name") ? Convert.ToString(row["state_name"]) : null,
                        IsActive = Convert.ToInt32(row["is_active"]) == 1
                    });
                }
            }
            return result;
        }

        public void SetPlaceActive(int placeId, bool active, int? by)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"
UPDATE tbl_place SET is_active=@a, updated_by=@by, updated_at=NOW() WHERE place_id=@id",
                    new MySqlParameter("@a", active ? 1 : 0),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                    new MySqlParameter("@id", placeId));
            }
        }

        public void SetPlacesActive(IEnumerable<int> ids, bool active, int? by)
        {
            if (ids == null) return;
            foreach (var id in ids) SetPlaceActive(id, active, by);
        }

        public string UpsertPlace(Dictionary<string, string> row, int? by)
        {
            string name = AdminBulkUploadService.Get(row, "place_name", "name", "city");
            string state = AdminBulkUploadService.Get(row, "state_name", "state");
            string country = AdminBulkUploadService.Get(row, "country", "country_name");
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("place_name is required.");
            if (string.IsNullOrWhiteSpace(country)) country = "India";
            decimal lat = AdminBulkUploadService.GetDecimal(row, "latitude");
            decimal lon = AdminBulkUploadService.GetDecimal(row, "longitude");
            string tz = AdminBulkUploadService.Get(row, "time_zone", "timezone", "tz");
            if (string.IsNullOrWhiteSpace(tz)) tz = "5.30";
            string smt = AdminBulkUploadService.Get(row, "smt_corr", "summer_time_correction", "dst");
            if (string.IsNullOrWhiteSpace(smt)) smt = "N";
            bool active = AdminBulkUploadService.GetBool(row, "is_active", true);

            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(@"
SELECT place_id FROM tbl_place
WHERE LOWER(TRIM(place_name))=LOWER(TRIM(@n))
  AND LOWER(TRIM(IFNULL(state_name,'')))=LOWER(TRIM(@st))
  AND LOWER(TRIM(country_name))=LOWER(TRIM(@c))
LIMIT 1",
                    new MySqlParameter("@n", name),
                    new MySqlParameter("@st", state ?? ""),
                    new MySqlParameter("@c", country));
                if (dt.Rows.Count > 0)
                {
                    int id = Convert.ToInt32(dt.Rows[0]["place_id"]);
                    db.ExecuteNonQuery(@"
UPDATE tbl_place SET latitude=@lat, longitude=@lon, time_zone=@tz, summer_time_correction=@smt,
  is_active=@a, state_name=@st, updated_by=@by, updated_at=NOW()
WHERE place_id=@id",
                        new MySqlParameter("@lat", lat),
                        new MySqlParameter("@lon", lon),
                        new MySqlParameter("@tz", tz),
                        new MySqlParameter("@smt", smt),
                        new MySqlParameter("@a", active ? 1 : 0),
                        new MySqlParameter("@st", string.IsNullOrWhiteSpace(state) ? (object)DBNull.Value : state),
                        new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                        new MySqlParameter("@id", id));
                    return "updated";
                }
                db.ExecuteNonQuery(@"
INSERT INTO tbl_place
(place_name, state_name, country_name, latitude, longitude, time_zone, summer_time_correction, is_active, created_by, created_at)
VALUES (@n,@st,@c,@lat,@lon,@tz,@smt,@a,@by,NOW())",
                    new MySqlParameter("@n", name),
                    new MySqlParameter("@st", string.IsNullOrWhiteSpace(state) ? (object)DBNull.Value : state),
                    new MySqlParameter("@c", country),
                    new MySqlParameter("@lat", lat),
                    new MySqlParameter("@lon", lon),
                    new MySqlParameter("@tz", tz),
                    new MySqlParameter("@smt", smt),
                    new MySqlParameter("@a", active ? 1 : 0),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value));
                return "inserted";
            }
        }

        public byte[] ExportPlacesXlsx(string q, string status)
        {
            var page = SearchPlaces(q, status, 1, 5000);
            var rows = new List<string[]> { new[] { "place_id", "place_name", "state_name", "country", "latitude", "longitude", "time_zone", "smt_corr", "is_active" } };
            foreach (var p in page.Items)
            {
                rows.Add(new[]
                {
                    p.PlaceID.ToString(CultureInfo.InvariantCulture),
                    p.PlaceName ?? "",
                    p.StateName ?? "",
                    p.CountryName ?? "",
                    p.Latitude.ToString(CultureInfo.InvariantCulture),
                    p.Longitude.ToString(CultureInfo.InvariantCulture),
                    p.TimeZone ?? "",
                    p.SMTCorr ?? "",
                    p.IsActive ? "1" : "0"
                });
            }
            return BuildSimpleXlsx("Places", rows);
        }

        // ---------- Remedies ----------
        public PagedResult<RemedyModel> SearchRemedies(string q, string status, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(5, Math.Min(200, pageSize));
            var result = new PagedResult<RemedyModel> { Page = page, PageSize = pageSize };
            string where = "WHERE 1=1";
            var pars = new List<MySqlParameter>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                where += " AND (title LIKE @q OR planet_or_problem LIKE @q OR description LIKE @q)";
                pars.Add(new MySqlParameter("@q", "%" + q.Trim() + "%"));
            }
            if (string.Equals(status, "active", StringComparison.OrdinalIgnoreCase))
                where += " AND is_active=1";
            else if (string.Equals(status, "inactive", StringComparison.OrdinalIgnoreCase))
                where += " AND is_active=0";

            using (var db = new DatabaseHelper())
            {
                result.TotalCount = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_remedy " + where, pars.ToArray()));
                pars.Add(new MySqlParameter("@lim", pageSize));
                pars.Add(new MySqlParameter("@off", (page - 1) * pageSize));
                var dt = db.ExecuteDataTable(@"
SELECT * FROM tbl_remedy " + where + @"
ORDER BY title LIMIT @lim OFFSET @off", pars.ToArray());
                foreach (DataRow row in dt.Rows) result.Items.Add(MapRemedy(row));
            }
            return result;
        }

        public RemedyModel GetRemedy(int id)
        {
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable("SELECT * FROM tbl_remedy WHERE remedy_id=@id LIMIT 1",
                    new MySqlParameter("@id", id));
                return dt.Rows.Count == 0 ? null : MapRemedy(dt.Rows[0]);
            }
        }

        public int SaveRemedy(RemedyModel model, int? by)
        {
            if (model == null) throw new ArgumentNullException("model");
            model.Title = (model.Title ?? "").Trim();
            model.PlanetOrProblem = (model.PlanetOrProblem ?? "").Trim();
            model.Description = (model.Description ?? "").Trim();
            if (string.IsNullOrWhiteSpace(model.Title)) throw new InvalidOperationException("Title is required.");
            if (string.IsNullOrWhiteSpace(model.Description)) throw new InvalidOperationException("Description is required.");

            using (var db = new DatabaseHelper())
            {
                if (model.RemedyId <= 0)
                {
                    return db.ExecuteScalarWithIdentity(@"
INSERT INTO tbl_remedy (title, planet_or_problem, description, procedure_text, is_active, created_by)
VALUES (@t,@p,@d,@pr,@a,@by)",
                        new MySqlParameter("@t", model.Title),
                        new MySqlParameter("@p", model.PlanetOrProblem ?? ""),
                        new MySqlParameter("@d", model.Description),
                        new MySqlParameter("@pr", string.IsNullOrWhiteSpace(model.ProcedureText) ? (object)DBNull.Value : model.ProcedureText),
                        new MySqlParameter("@a", model.IsActive ? 1 : 0),
                        new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value));
                }
                db.ExecuteNonQuery(@"
UPDATE tbl_remedy SET title=@t, planet_or_problem=@p, description=@d, procedure_text=@pr,
  is_active=@a, updated_by=@by, updated_at=NOW() WHERE remedy_id=@id",
                    new MySqlParameter("@t", model.Title),
                    new MySqlParameter("@p", model.PlanetOrProblem ?? ""),
                    new MySqlParameter("@d", model.Description),
                    new MySqlParameter("@pr", string.IsNullOrWhiteSpace(model.ProcedureText) ? (object)DBNull.Value : model.ProcedureText),
                    new MySqlParameter("@a", model.IsActive ? 1 : 0),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                    new MySqlParameter("@id", model.RemedyId));
                return model.RemedyId;
            }
        }

        public void SetRemedyActive(int id, bool active, int? by)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery("UPDATE tbl_remedy SET is_active=@a, updated_by=@by, updated_at=NOW() WHERE remedy_id=@id",
                    new MySqlParameter("@a", active ? 1 : 0),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                    new MySqlParameter("@id", id));
            }
        }

        public string UpsertRemedy(Dictionary<string, string> row, int? by)
        {
            string title = AdminBulkUploadService.Get(row, "title");
            string planet = AdminBulkUploadService.Get(row, "planet_or_problem", "planet", "problem");
            string desc = AdminBulkUploadService.Get(row, "description", "desc");
            string proc = AdminBulkUploadService.Get(row, "procedure_text", "procedure");
            if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("title is required.");
            if (string.IsNullOrWhiteSpace(desc)) throw new InvalidOperationException("description is required.");
            bool active = AdminBulkUploadService.GetBool(row, "is_active", true);

            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(@"
SELECT remedy_id FROM tbl_remedy
WHERE LOWER(TRIM(title))=LOWER(TRIM(@t)) AND LOWER(TRIM(planet_or_problem))=LOWER(TRIM(@p))
LIMIT 1",
                    new MySqlParameter("@t", title),
                    new MySqlParameter("@p", planet ?? ""));
                if (dt.Rows.Count > 0)
                {
                    int id = Convert.ToInt32(dt.Rows[0]["remedy_id"]);
                    db.ExecuteNonQuery(@"
UPDATE tbl_remedy SET description=@d, procedure_text=@pr, is_active=@a, updated_by=@by, updated_at=NOW()
WHERE remedy_id=@id",
                        new MySqlParameter("@d", desc),
                        new MySqlParameter("@pr", string.IsNullOrWhiteSpace(proc) ? (object)DBNull.Value : proc),
                        new MySqlParameter("@a", active ? 1 : 0),
                        new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                        new MySqlParameter("@id", id));
                    return "updated";
                }
                db.ExecuteNonQuery(@"
INSERT INTO tbl_remedy (title, planet_or_problem, description, procedure_text, is_active, created_by)
VALUES (@t,@p,@d,@pr,@a,@by)",
                    new MySqlParameter("@t", title),
                    new MySqlParameter("@p", planet ?? ""),
                    new MySqlParameter("@d", desc),
                    new MySqlParameter("@pr", string.IsNullOrWhiteSpace(proc) ? (object)DBNull.Value : proc),
                    new MySqlParameter("@a", active ? 1 : 0),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value));
                return "inserted";
            }
        }

        public byte[] ExportRemediesXlsx(string q, string status)
        {
            var page = SearchRemedies(q, status, 1, 5000);
            var rows = new List<string[]> { new[] { "remedy_id", "title", "planet_or_problem", "description", "procedure_text", "is_active" } };
            foreach (var r in page.Items)
            {
                rows.Add(new[]
                {
                    r.RemedyId.ToString(CultureInfo.InvariantCulture),
                    r.Title ?? "",
                    r.PlanetOrProblem ?? "",
                    r.Description ?? "",
                    r.ProcedureText ?? "",
                    r.IsActive ? "1" : "0"
                });
            }
            return BuildSimpleXlsx("Remedies", rows);
        }

        // ---------- Mantras (DB) ----------
        public PagedResult<AdminMantraRow> SearchMantras(string q, string status, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(5, Math.Min(200, pageSize));
            var result = new PagedResult<AdminMantraRow> { Page = page, PageSize = pageSize };
            string where = "WHERE 1=1";
            var pars = new List<MySqlParameter>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                where += " AND (title LIKE @q OR deity LIKE @q OR day_name LIKE @q)";
                pars.Add(new MySqlParameter("@q", "%" + q.Trim() + "%"));
            }
            if (string.Equals(status, "active", StringComparison.OrdinalIgnoreCase))
                where += " AND IFNULL(is_active,1)=1";
            else if (string.Equals(status, "inactive", StringComparison.OrdinalIgnoreCase))
                where += " AND IFNULL(is_active,1)=0";

            using (var db = new DatabaseHelper())
            {
                result.TotalCount = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_mantra " + where, pars.ToArray()));
                pars.Add(new MySqlParameter("@lim", pageSize));
                pars.Add(new MySqlParameter("@off", (page - 1) * pageSize));
                var dt = db.ExecuteDataTable(@"
SELECT mantra_id, day_name, deity, title, sanskrit, transliteration, meaning, benefit, chant_count, audio_url,
       IFNULL(is_active,1) AS is_active
FROM tbl_mantra " + where + " ORDER BY day_name, title LIMIT @lim OFFSET @off", pars.ToArray());
                foreach (DataRow row in dt.Rows)
                {
                    result.Items.Add(new AdminMantraRow
                    {
                        MantraId = Convert.ToInt32(row["mantra_id"]),
                        DayName = Convert.ToString(row["day_name"]),
                        Deity = Convert.ToString(row["deity"]),
                        Title = Convert.ToString(row["title"]),
                        Sanskrit = Convert.ToString(row["sanskrit"]),
                        Transliteration = Convert.ToString(row["transliteration"]),
                        Meaning = Convert.ToString(row["meaning"]),
                        Benefit = Convert.ToString(row["benefit"]),
                        ChantCount = row["chant_count"] == DBNull.Value ? 108 : Convert.ToInt32(row["chant_count"]),
                        AudioUrl = Convert.ToString(row["audio_url"]),
                        IsActive = Convert.ToInt32(row["is_active"]) == 1
                    });
                }
            }
            return result;
        }

        public void SetMantraActive(int id, bool active)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery("UPDATE tbl_mantra SET is_active=@a WHERE mantra_id=@id",
                    new MySqlParameter("@a", active ? 1 : 0),
                    new MySqlParameter("@id", id));
            }
        }

        public string UpsertMantra(Dictionary<string, string> row, int? by)
        {
            string title = AdminBulkUploadService.Get(row, "title", "name");
            string deity = AdminBulkUploadService.Get(row, "deity");
            if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("title is required.");
            if (string.IsNullOrWhiteSpace(deity)) deity = "";
            string day = AdminBulkUploadService.Get(row, "day_name", "day");
            if (string.IsNullOrWhiteSpace(day)) day = "Any";
            string sanskrit = AdminBulkUploadService.Get(row, "sanskrit");
            if (string.IsNullOrWhiteSpace(sanskrit)) sanskrit = title;
            string translit = AdminBulkUploadService.Get(row, "transliteration");
            string meaning = AdminBulkUploadService.Get(row, "meaning");
            string benefit = AdminBulkUploadService.Get(row, "benefit");
            string audio = AdminBulkUploadService.Get(row, "audio_url");
            int chant = 108;
            int.TryParse(AdminBulkUploadService.Get(row, "chant_count"), out chant);
            if (chant <= 0) chant = 108;
            bool active = AdminBulkUploadService.GetBool(row, "is_active", true);

            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(@"
SELECT mantra_id FROM tbl_mantra
WHERE LOWER(TRIM(title))=LOWER(TRIM(@t)) AND LOWER(TRIM(deity))=LOWER(TRIM(@d))
LIMIT 1",
                    new MySqlParameter("@t", title),
                    new MySqlParameter("@d", deity));
                if (dt.Rows.Count > 0)
                {
                    int id = Convert.ToInt32(dt.Rows[0]["mantra_id"]);
                    db.ExecuteNonQuery(@"
UPDATE tbl_mantra SET day_name=@day, sanskrit=@s, transliteration=@tr, meaning=@m, benefit=@b,
  chant_count=@c, audio_url=@a, is_active=@act WHERE mantra_id=@id",
                        new MySqlParameter("@day", day),
                        new MySqlParameter("@s", sanskrit),
                        new MySqlParameter("@tr", (object)translit ?? DBNull.Value),
                        new MySqlParameter("@m", (object)meaning ?? DBNull.Value),
                        new MySqlParameter("@b", (object)benefit ?? DBNull.Value),
                        new MySqlParameter("@c", chant),
                        new MySqlParameter("@a", string.IsNullOrWhiteSpace(audio) ? (object)DBNull.Value : audio),
                        new MySqlParameter("@act", active ? 1 : 0),
                        new MySqlParameter("@id", id));
                    return "updated";
                }
                int nextId = Convert.ToInt32(db.ExecuteScalar("SELECT IFNULL(MAX(mantra_id),0)+1 FROM tbl_mantra"));
                db.ExecuteNonQuery(@"
INSERT INTO tbl_mantra
(mantra_id, day_name, deity, title, sanskrit, transliteration, meaning, benefit, chant_count, audio_url, is_active, created_by, created_at)
VALUES (@id,@day,@deity,@t,@s,@tr,@m,@b,@c,@a,@act,@by,NOW())",
                    new MySqlParameter("@id", nextId),
                    new MySqlParameter("@day", day),
                    new MySqlParameter("@deity", deity),
                    new MySqlParameter("@t", title),
                    new MySqlParameter("@s", sanskrit),
                    new MySqlParameter("@tr", (object)translit ?? DBNull.Value),
                    new MySqlParameter("@m", (object)meaning ?? DBNull.Value),
                    new MySqlParameter("@b", (object)benefit ?? DBNull.Value),
                    new MySqlParameter("@c", chant),
                    new MySqlParameter("@a", string.IsNullOrWhiteSpace(audio) ? (object)DBNull.Value : audio),
                    new MySqlParameter("@act", active ? 1 : 0),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value));
                return "inserted";
            }
        }

        // ---------- Articles ----------
        public string UpsertArticle(Dictionary<string, string> row, int? by)
        {
            string title = AdminBulkUploadService.Get(row, "title");
            string slug = AdminBulkUploadService.Get(row, "slug");
            if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("title is required.");
            if (string.IsNullOrWhiteSpace(slug)) slug = ArticleService.Slugify(title);
            else slug = ArticleService.Slugify(slug);
            string summary = AdminBulkUploadService.Get(row, "summary");
            string body = AdminBulkUploadService.Get(row, "body_html", "body", "content");
            if (string.IsNullOrWhiteSpace(body)) body = "<p>" + System.Security.SecurityElement.Escape(title) + "</p>";
            bool published = AdminBulkUploadService.GetBool(row, "is_published", false);

            var existing = _articles.GetBySlug(slug, false);
            var model = new ArticleEditModel
            {
                ArticleId = existing != null ? existing.ArticleId : 0,
                Title = title,
                Slug = slug,
                Summary = summary,
                BodyHtml = body,
                IsPublished = published,
                ImageUrl = existing != null ? existing.ImageUrl : null
            };
            string err;
            if (!_articles.Save(model, by, null, null, out err))
                throw new InvalidOperationException(err ?? "Article save failed.");
            return existing != null ? "updated" : "inserted";
        }

        public void SetArticlePublished(int id, bool published)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"
UPDATE tbl_article SET is_published=@p,
  published_at=CASE WHEN @p=1 AND published_at IS NULL THEN NOW() WHEN @p=0 THEN NULL ELSE published_at END,
  updated_at=NOW()
WHERE article_id=@id",
                    new MySqlParameter("@p", published ? 1 : 0),
                    new MySqlParameter("@id", id));
            }
        }

        // ---------- Users ----------
        public string UpsertUser(Dictionary<string, string> row, int? by)
        {
            string email = AdminBulkUploadService.Get(row, "email");
            string mobile = AdminBulkUploadService.Get(row, "mobile", "phone");
            string username = AdminBulkUploadService.Get(row, "username");
            string display = AdminBulkUploadService.Get(row, "display_name", "name");
            string password = AdminBulkUploadService.Get(row, "password");
            string role = AdminBulkUploadService.Get(row, "role", "role_code");
            if (string.IsNullOrWhiteSpace(role)) role = "Public";
            string licenceKey = AdminBulkUploadService.Get(row, "licence_key", "license_key");
            string licenceExp = AdminBulkUploadService.Get(row, "licence_expires_at", "licence_expiry");
            bool active = AdminBulkUploadService.GetBool(row, "is_active", true);

            AppUser existing = null;
            if (!string.IsNullOrWhiteSpace(email)) existing = _auth.FindByEmail(email);
            if (existing == null && !string.IsNullOrWhiteSpace(username)) existing = _auth.FindByUsername(username);

            if (existing == null)
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    if (!string.IsNullOrWhiteSpace(email)) username = email.Split('@')[0];
                    else throw new InvalidOperationException("username or email is required for new user.");
                }
                if (string.IsNullOrWhiteSpace(password)) password = "ChangeMe123!";
                if (string.IsNullOrWhiteSpace(display)) display = username;
                if (string.IsNullOrWhiteSpace(email)) email = username + "@local.invalid";
                string err;
                var created = _auth.RegisterPublicUser(username, password, display, email, mobile, out err);
                if (created == null) throw new InvalidOperationException(err ?? "User create failed.");
                _auth.SetUserPrimaryRole(created.UserId, role);
                _auth.SetUserActive(created.UserId, active);
                UpdateLicence(created.UserId, licenceKey, licenceExp, by);
                return "inserted";
            }

            _auth.SetUserPrimaryRole(existing.UserId, role);
            _auth.SetUserActive(existing.UserId, active);
            if (!string.IsNullOrWhiteSpace(password))
            {
                string err;
                _auth.SetPassword(existing.UserId, password, out err);
            }
            UpdateLicence(existing.UserId, licenceKey, licenceExp, by);
            return "updated";
        }

        public void UpdateLicence(int userId, string licenceKey, string licenceExpiresText, int? by)
        {
            DateTime? exp = null;
            DateTime parsed;
            if (!string.IsNullOrWhiteSpace(licenceExpiresText)
                && DateTime.TryParse(licenceExpiresText, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out parsed))
                exp = parsed;

            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"
UPDATE tbl_app_user
SET licence_key=COALESCE(NULLIF(@k,''), licence_key),
    licence_expires_at=COALESCE(@exp, licence_expires_at),
    updated_by=@by, updated_at=NOW()
WHERE user_id=@id",
                    new MySqlParameter("@k", licenceKey ?? ""),
                    new MySqlParameter("@exp", exp.HasValue ? (object)exp.Value : DBNull.Value),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                    new MySqlParameter("@id", userId));
            }
        }

        public AppUser GetUserAdmin(int userId)
        {
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(@"
SELECT user_id, username, display_name, email, mobile, is_active,
       licence_key, licence_expires_at, device_id_last
FROM tbl_app_user WHERE user_id=@id LIMIT 1",
                    new MySqlParameter("@id", userId));
                if (dt.Rows.Count == 0) return null;
                var row = dt.Rows[0];
                var u = new AppUser
                {
                    UserId = Convert.ToInt32(row["user_id"]),
                    Username = Convert.ToString(row["username"]),
                    DisplayName = Convert.ToString(row["display_name"]),
                    Email = Convert.ToString(row["email"]),
                    Mobile = Convert.ToString(row["mobile"]),
                    IsActive = Convert.ToBoolean(row["is_active"]),
                    LicenceKey = row.Table.Columns.Contains("licence_key") ? Convert.ToString(row["licence_key"]) : null,
                    DeviceIdLast = row.Table.Columns.Contains("device_id_last") ? Convert.ToString(row["device_id_last"]) : null
                };
                if (row.Table.Columns.Contains("licence_expires_at") && row["licence_expires_at"] != DBNull.Value)
                    u.LicenceExpiresAt = Convert.ToDateTime(row["licence_expires_at"]);
                u.Roles = _auth.LoadRolesForUsername(u.Username);
                return u;
            }
        }

        public int CreateAdminUser(string username, string password, string displayName, string email, string mobile,
            string role, string licenceKey, DateTime? licenceExpires, bool isActive, out string error)
        {
            var created = _auth.RegisterPublicUser(username, password, displayName, email, mobile, out error);
            if (created == null) return 0;
            _auth.SetUserPrimaryRole(created.UserId, string.IsNullOrWhiteSpace(role) ? "Public" : role);
            _auth.SetUserActive(created.UserId, isActive);
            UpdateLicence(created.UserId, licenceKey,
                licenceExpires.HasValue ? licenceExpires.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
                null);
            return created.UserId;
        }

        // ---------- Chart summary (read/write simple) ----------
        public PagedResult<ChartSummaryModel> SearchChartSummaries(string q, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Max(5, Math.Min(100, pageSize));
            var result = new PagedResult<ChartSummaryModel> { Page = page, PageSize = pageSize };
            using (var db = new DatabaseHelper())
            {
                string where = "WHERE is_active=1";
                var pars = new List<MySqlParameter>();
                if (!string.IsNullOrWhiteSpace(q))
                {
                    where += " AND client_name LIKE @q";
                    pars.Add(new MySqlParameter("@q", "%" + q.Trim() + "%"));
                }
                result.TotalCount = Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_client_chart_summary " + where, pars.ToArray()));
                pars.Add(new MySqlParameter("@lim", pageSize));
                pars.Add(new MySqlParameter("@off", (page - 1) * pageSize));
                var dt = db.ExecuteDataTable("SELECT * FROM tbl_client_chart_summary " + where + " ORDER BY summary_id DESC LIMIT @lim OFFSET @off", pars.ToArray());
                foreach (DataRow row in dt.Rows) result.Items.Add(MapChart(row));
            }
            return result;
        }

        public ChartSummaryModel GetChartSummary(int id)
        {
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable("SELECT * FROM tbl_client_chart_summary WHERE summary_id=@id LIMIT 1",
                    new MySqlParameter("@id", id));
                return dt.Rows.Count == 0 ? null : MapChart(dt.Rows[0]);
            }
        }

        public int SaveChartSummary(ChartSummaryModel model, int? by)
        {
            using (var db = new DatabaseHelper())
            {
                if (model.SummaryId <= 0)
                {
                    return db.ExecuteScalarWithIdentity(@"
INSERT INTO tbl_client_chart_summary
(client_user_id, client_name, birth_date, birth_time, place_text, lagna_text, moon_text, sun_text, highlights_json, is_active, created_by)
VALUES (@uid,@n,@d,@t,@p,@l,@m,@s,@h,1,@by)",
                        new MySqlParameter("@uid", model.ClientUserId.HasValue ? (object)model.ClientUserId.Value : DBNull.Value),
                        new MySqlParameter("@n", model.ClientName),
                        new MySqlParameter("@d", model.BirthDate.Date),
                        new MySqlParameter("@t", model.BirthTime.HasValue ? (object)model.BirthTime.Value : DBNull.Value),
                        new MySqlParameter("@p", (object)model.PlaceText ?? DBNull.Value),
                        new MySqlParameter("@l", (object)model.LagnaText ?? DBNull.Value),
                        new MySqlParameter("@m", (object)model.MoonText ?? DBNull.Value),
                        new MySqlParameter("@s", (object)model.SunText ?? DBNull.Value),
                        new MySqlParameter("@h", (object)model.HighlightsJson ?? DBNull.Value),
                        new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value));
                }
                db.ExecuteNonQuery(@"
UPDATE tbl_client_chart_summary SET client_name=@n, birth_date=@d, birth_time=@t, place_text=@p,
  lagna_text=@l, moon_text=@m, sun_text=@s, highlights_json=@h, updated_by=@by, updated_at=NOW()
WHERE summary_id=@id",
                    new MySqlParameter("@n", model.ClientName),
                    new MySqlParameter("@d", model.BirthDate.Date),
                    new MySqlParameter("@t", model.BirthTime.HasValue ? (object)model.BirthTime.Value : DBNull.Value),
                    new MySqlParameter("@p", (object)model.PlaceText ?? DBNull.Value),
                    new MySqlParameter("@l", (object)model.LagnaText ?? DBNull.Value),
                    new MySqlParameter("@m", (object)model.MoonText ?? DBNull.Value),
                    new MySqlParameter("@s", (object)model.SunText ?? DBNull.Value),
                    new MySqlParameter("@h", (object)model.HighlightsJson ?? DBNull.Value),
                    new MySqlParameter("@by", by.HasValue ? (object)by.Value : DBNull.Value),
                    new MySqlParameter("@id", model.SummaryId));
                return model.SummaryId;
            }
        }

        // ---------- Upload history ----------
        public IList<AdminUploadBatchRow> GetUploadHistory(int take = 100)
        {
            var list = new List<AdminUploadBatchRow>();
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(@"
SELECT batch_id, master_type, file_name, uploaded_at, rows_total, rows_inserted, rows_updated, rows_skipped, rows_failed, status
FROM tbl_admin_upload_batch ORDER BY batch_id DESC LIMIT @lim",
                    new MySqlParameter("@lim", take));
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AdminUploadBatchRow
                    {
                        BatchId = Convert.ToInt32(row["batch_id"]),
                        MasterType = Convert.ToString(row["master_type"]),
                        FileName = Convert.ToString(row["file_name"]),
                        UploadedAt = Convert.ToDateTime(row["uploaded_at"]),
                        RowsTotal = Convert.ToInt32(row["rows_total"]),
                        RowsInserted = Convert.ToInt32(row["rows_inserted"]),
                        RowsUpdated = Convert.ToInt32(row["rows_updated"]),
                        RowsSkipped = Convert.ToInt32(row["rows_skipped"]),
                        RowsFailed = Convert.ToInt32(row["rows_failed"]),
                        Status = Convert.ToString(row["status"])
                    });
                }
            }
            return list;
        }

        private static RemedyModel MapRemedy(DataRow row)
        {
            return new RemedyModel
            {
                RemedyId = Convert.ToInt32(row["remedy_id"]),
                Title = Convert.ToString(row["title"]),
                PlanetOrProblem = Convert.ToString(row["planet_or_problem"]),
                Description = Convert.ToString(row["description"]),
                ProcedureText = row["procedure_text"] == DBNull.Value ? null : Convert.ToString(row["procedure_text"]),
                IsActive = Convert.ToInt32(row["is_active"]) == 1,
                CreatedAt = Convert.ToDateTime(row["created_at"]),
                UpdatedAt = row["updated_at"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["updated_at"])
            };
        }

        private static ChartSummaryModel MapChart(DataRow row)
        {
            return new ChartSummaryModel
            {
                SummaryId = Convert.ToInt32(row["summary_id"]),
                ClientUserId = row["client_user_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["client_user_id"]),
                ClientName = Convert.ToString(row["client_name"]),
                BirthDate = Convert.ToDateTime(row["birth_date"]),
                BirthTime = row["birth_time"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)row["birth_time"],
                PlaceText = Convert.ToString(row["place_text"]),
                LagnaText = Convert.ToString(row["lagna_text"]),
                MoonText = Convert.ToString(row["moon_text"]),
                SunText = Convert.ToString(row["sun_text"]),
                HighlightsJson = Convert.ToString(row["highlights_json"]),
                IsActive = Convert.ToInt32(row["is_active"]) == 1
            };
        }

        public static byte[] BuildSimpleXlsx(string sheetName, List<string[]> rows)
        {
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    WriteZip(zip, "[Content_Types].xml",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                        "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                        "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                        "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                        "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                        "</Types>");
                    WriteZip(zip, "_rels/.rels",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                        "</Relationships>");
                    WriteZip(zip, "xl/workbook.xml",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                        "<sheets><sheet name=\"" + XmlEsc(sheetName) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                    WriteZip(zip, "xl/_rels/workbook.xml.rels",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                        "</Relationships>");

                    var sb = new StringBuilder();
                    sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                    sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");
                    for (int r = 0; r < rows.Count; r++)
                    {
                        sb.Append("<row r=\"").Append(r + 1).Append("\">");
                        var cells = rows[r];
                        for (int c = 0; c < cells.Length; c++)
                        {
                            sb.Append("<c r=\"").Append(ColName(c)).Append(r + 1).Append("\" t=\"inlineStr\"><is><t xml:space=\"preserve\">")
                                .Append(XmlEsc(cells[c])).Append("</t></is></c>");
                        }
                        sb.Append("</row>");
                    }
                    sb.Append("</sheetData></worksheet>");
                    WriteZip(zip, "xl/worksheets/sheet1.xml", sb.ToString());
                }
                return ms.ToArray();
            }
        }

        private static void WriteZip(ZipArchive zip, string name, string content)
        {
            var entry = zip.CreateEntry(name);
            using (var s = entry.Open())
            {
                var bytes = new UTF8Encoding(false).GetBytes(content);
                s.Write(bytes, 0, bytes.Length);
            }
        }

        private static string ColName(int index)
        {
            string s = string.Empty;
            index++;
            while (index > 0)
            {
                int rem = (index - 1) % 26;
                s = (char)('A' + rem) + s;
                index = (index - 1) / 26;
            }
            return s;
        }

        private static string XmlEsc(string v)
        {
            if (string.IsNullOrEmpty(v)) return string.Empty;
            return v.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }
    }
}
