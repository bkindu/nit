using System;
using System.Linq;
using System.Web.Mvc;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    public class MantrasController : Controller
    {
        private readonly MantraCatalogService _catalog = new MantraCatalogService();

        [HttpGet]
        public ActionResult Index(string day = null)
        {
            var ds = _catalog.LoadDataset();
            var list = ds.mantras ?? new System.Collections.Generic.List<Models.MantraItem>();
            if (!string.IsNullOrWhiteSpace(day) && !string.Equals(day, "All", StringComparison.OrdinalIgnoreCase))
            {
                list = list.Where(m => string.Equals(m.day, day.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            }
            ViewBag.SelectedDay = string.IsNullOrWhiteSpace(day) ? "All" : day.Trim();
            ViewBag.TodayDay = DateTime.Today.DayOfWeek.ToString();
            return View(list);
        }
    }
}
