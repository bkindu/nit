using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Repositories
{
    public class PlaceRepository
    {
        public List<PlaceModel> GetAllPlaces(int limit = 2000)
        {
            var places = new List<PlaceModel>();
            const string sql = @"SELECT place_id, place_name, country_name, latitude, longitude,
                                        time_zone, summer_time_correction
                                 FROM tbl_place
                                 ORDER BY place_name, country_name
                                 LIMIT @Limit";
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(sql, new MySqlParameter("@Limit", limit));
                foreach (DataRow row in dt.Rows) places.Add(MapRowToPlace(row));
            }
            return places;
        }

        public List<PlaceModel> SearchPlaces(string keyword)
        {
            var places = new List<PlaceModel>();
            var term = (keyword ?? "").Trim();
            // Require a real prefix — empty "%" searches pull arbitrary atlas rows.
            if (term.Length < 2)
                return places;

            // Prefer exact / prefix hits first. Broad "%term%" alone + LIMIT 20 can bury
            // real cities behind unrelated contains-matches (and padded Access names).
            const string sql = @"
SELECT place_id, TRIM(place_name) AS place_name, TRIM(country_name) AS country_name,
       latitude, longitude, time_zone, summer_time_correction
FROM tbl_place
WHERE TRIM(place_name) LIKE @Exact
   OR TRIM(place_name) LIKE @Starts
   OR TRIM(country_name) LIKE @Starts
   OR TRIM(place_name) LIKE @Contains
   OR TRIM(country_name) LIKE @Contains
ORDER BY CASE
           WHEN LOWER(TRIM(place_name)) = LOWER(@Term) THEN 0
           WHEN TRIM(place_name) LIKE @Starts THEN 1
           WHEN TRIM(country_name) LIKE @Starts THEN 2
           ELSE 3
         END,
         CHAR_LENGTH(TRIM(place_name)),
         TRIM(place_name),
         TRIM(country_name)
LIMIT 40";

            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(sql,
                    new MySqlParameter("@Term", term),
                    new MySqlParameter("@Exact", term),
                    new MySqlParameter("@Starts", term + "%"),
                    new MySqlParameter("@Contains", "%" + term + "%"));
                foreach (DataRow row in dt.Rows) places.Add(MapRowToPlace(row));
            }
            return places;
        }

        public PlaceModel GetPlaceById(int placeId)
        {
            const string sql = @"SELECT place_id, TRIM(place_name) AS place_name, TRIM(country_name) AS country_name,
                                        latitude, longitude, time_zone, summer_time_correction
                                 FROM tbl_place WHERE place_id = @PlaceId LIMIT 1";
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(sql, new MySqlParameter("@PlaceId", placeId));
                return dt.Rows.Count == 0 ? null : MapRowToPlace(dt.Rows[0]);
            }
        }

        /// <summary>
        /// Nearest atlas places to lat/lon (bounding box + approximate Haversine order).
        /// </summary>
        public List<PlaceModel> FindNearest(double lat, double lon, int limit = 5)
        {
            limit = Math.Max(1, Math.Min(20, limit));
            var places = new List<PlaceModel>();
            // ~1 degree ≈ 111 km; widen box for sparse atlas regions
            const double boxDeg = 2.5;
            const string sql = @"
SELECT place_id, TRIM(place_name) AS place_name, TRIM(country_name) AS country_name,
       latitude, longitude, time_zone, summer_time_correction,
       (POW(latitude - @Lat, 2) + POW(longitude - @Lon, 2)) AS dist2
FROM tbl_place
WHERE latitude BETWEEN @LatMin AND @LatMax
  AND longitude BETWEEN @LonMin AND @LonMax
ORDER BY dist2
LIMIT @Limit";
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(sql,
                    new MySqlParameter("@Lat", lat),
                    new MySqlParameter("@Lon", lon),
                    new MySqlParameter("@LatMin", lat - boxDeg),
                    new MySqlParameter("@LatMax", lat + boxDeg),
                    new MySqlParameter("@LonMin", lon - boxDeg),
                    new MySqlParameter("@LonMax", lon + boxDeg),
                    new MySqlParameter("@Limit", limit));
                foreach (DataRow row in dt.Rows)
                    places.Add(MapRowToPlace(row));

                // If sparse region returned nothing, fall back to global nearest sample.
                if (places.Count == 0)
                {
                    const string wide = @"
SELECT place_id, TRIM(place_name) AS place_name, TRIM(country_name) AS country_name,
       latitude, longitude, time_zone, summer_time_correction,
       (POW(latitude - @Lat, 2) + POW(longitude - @Lon, 2)) AS dist2
FROM tbl_place
ORDER BY dist2
LIMIT @Limit";
                    var dt2 = db.ExecuteDataTable(wide,
                        new MySqlParameter("@Lat", lat),
                        new MySqlParameter("@Lon", lon),
                        new MySqlParameter("@Limit", limit));
                    foreach (DataRow row in dt2.Rows)
                        places.Add(MapRowToPlace(row));
                }
            }
            return places;
        }

        /// <summary>
        /// Popular quick-picks for the location modal — resolved from tbl_place by name (DB coords).
        /// </summary>
        public List<PlaceModel> GetPopularPlaces(int limit = 12)
        {
            limit = Math.Max(1, Math.Min(30, limit));
            var places = new List<PlaceModel>();
            // Prefer Indian hubs that exist in the Access atlas; order by the preferred list.
            const string sql = @"
SELECT place_id, TRIM(place_name) AS place_name, TRIM(country_name) AS country_name,
       latitude, longitude, time_zone, summer_time_correction
FROM tbl_place
WHERE UPPER(TRIM(place_name)) IN (
  'NEW DELHI','DELHI','PATIALA','CHANDIGARH','MUMBAI','VARANASI','JAIPUR',
  'AMBALA','JIND','LUDHIANA','AMRITSAR','BENGALURU','BANGALORE','KOLKATA','LONDON'
)
ORDER BY FIELD(UPPER(TRIM(place_name)),
  'NEW DELHI','DELHI','PATIALA','CHANDIGARH','MUMBAI','VARANASI','JAIPUR',
  'AMBALA','JIND','LUDHIANA','AMRITSAR','BENGALURU','BANGALORE','KOLKATA','LONDON'),
  place_id
LIMIT @Limit";
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(sql, new MySqlParameter("@Limit", limit));
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in dt.Rows)
                {
                    var p = MapRowToPlace(row);
                    // One chip per city name
                    if (string.IsNullOrWhiteSpace(p.PlaceName) || !seen.Add(p.PlaceName))
                        continue;
                    places.Add(p);
                    if (places.Count >= limit) break;
                }
            }
            return places;
        }

        public int InsertPlace(PlaceModel place)
        {
            if (place == null) throw new ArgumentNullException("place");
            const string sql = @"INSERT INTO tbl_place
                (place_name, country_name, latitude, longitude, time_zone, summer_time_correction)
                VALUES (@Name, @Country, @Latitude, @Longitude, @Timezone, @SmtCorr)";
            using (var db = new DatabaseHelper())
            {
                return db.ExecuteScalarWithIdentity(sql,
                    new MySqlParameter("@Name", (place.PlaceName ?? "").Trim()),
                    new MySqlParameter("@Country", string.IsNullOrWhiteSpace(place.CountryName) ? "India" : place.CountryName.Trim()),
                    new MySqlParameter("@Latitude", place.Latitude),
                    new MySqlParameter("@Longitude", place.Longitude),
                    new MySqlParameter("@Timezone", (object)place.TimeZone ?? DBNull.Value),
                    new MySqlParameter("@SmtCorr", (object)place.SMTCorr ?? DBNull.Value));
            }
        }

        /// <summary>One-time cleanup for Access-imported names with trailing spaces (e.g. 'AMBALA ').</summary>
        public void NormalizePlaceNames()
        {
            try
            {
                using (var db = new DatabaseHelper())
                {
                    db.ExecuteNonQuery(@"
UPDATE tbl_place
SET place_name = TRIM(place_name),
    country_name = TRIM(country_name)
WHERE place_name <> TRIM(place_name)
   OR country_name <> TRIM(country_name)
   OR place_name LIKE ' %'
   OR place_name LIKE '% '
   OR country_name LIKE ' %'
   OR country_name LIKE '% '");
                }
            }
            catch
            {
                // non-fatal
            }
        }

        private static PlaceModel MapRowToPlace(DataRow row)
        {
            return new PlaceModel
            {
                PlaceID = Convert.ToInt32(row["place_id"]),
                PlaceName = Convert.ToString(row["place_name"]),
                CountryID = 0,
                CountryName = Convert.ToString(row["country_name"]),
                Latitude = Convert.ToDecimal(row["latitude"]),
                Longitude = Convert.ToDecimal(row["longitude"]),
                TimeZone = Convert.ToString(row["time_zone"]),
                SMTCorr = Convert.ToString(row["summer_time_correction"]),
                IsActive = true
            };
        }
    }
}
