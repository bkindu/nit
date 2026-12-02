using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class AccessConfigController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            var rules = _tier.GetAllFieldRules();
            var menus = new List<PortalMenuItem>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable("SELECT * FROM tbl_menu ORDER BY sort_order, menu_id");
                    foreach (DataRow r in dt.Rows)
                    {
                        menus.Add(new PortalMenuItem
                        {
                            MenuId = Convert.ToInt32(r["menu_id"]),
                            MenuKey = Convert.ToString(r["menu_key"]),
                            MenuGroup = Convert.ToString(r["menu_group"]),
                            TitleEn = Convert.ToString(r["title_en"]),
                            TitleHi = r["title_hi"] == DBNull.Value ? "" : Convert.ToString(r["title_hi"]),
                            RouteUrl = Convert.ToString(r["route_url"]),
                            SortOrder = Convert.ToInt32(r["sort_order"]),
                            MinTier = Convert.ToString(r["min_tier"]),
                            IsDesktopModule = Convert.ToInt32(r["is_desktop_module"]) != 0,
                            IsEnabled = Convert.ToInt32(r["is_enabled"]) != 0
                        });
                    }
                }
            }
            catch { }
            ViewBag.Menus = menus;
            return View(rules);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateFieldRule(int configId, string tierLevel)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            _tier.UpdateFieldTier(configId, tierLevel);
            _tier.LogAudit(actor.UserId, actor.Username, "FIELD_TIER_UPDATED", "FieldTier", configId.ToString(), new { tierLevel }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Updated field visibility rule #" + configId + " to " + tierLevel + ".";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMenu(int menuId, string minTier, int sortOrder, bool isEnabled)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery("UPDATE tbl_menu SET min_tier=@T, sort_order=@S, is_enabled=@E WHERE menu_id=@Id",
                    new MySqlParameter("@T", minTier ?? "Public"),
                    new MySqlParameter("@S", sortOrder),
                    new MySqlParameter("@E", isEnabled ? 1 : 0),
                    new MySqlParameter("@Id", menuId));
            }
            _tier.LogAudit(actor.UserId, actor.Username, "MENU_UPDATED", "Menu", menuId.ToString(), new { minTier, sortOrder, isEnabled }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Updated menu item #" + menuId + ".";
            return RedirectToAction("Index");
        }
    }
}
