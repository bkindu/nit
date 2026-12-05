using System.Web;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class ArticlesController : Controller
    {
        private readonly ArticleService _articles = new ArticleService();
        private readonly AuthService _auth = new AuthService();
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly AdminBulkUploadService _bulk = new AdminBulkUploadService();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Articles";
            return View(_articles.GetAllAdmin());
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.Title = "New Article";
            return View("Edit", new ArticleEditModel { IsPublished = true });
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var a = _articles.GetById(id);
            if (a == null) return HttpNotFound();
            ViewBag.Title = "Edit Article";
            return View(new ArticleEditModel
            {
                ArticleId = a.ArticleId,
                Title = a.Title,
                Slug = a.Slug,
                Summary = a.Summary,
                BodyHtml = a.BodyHtml,
                ImageUrl = a.ImageUrl,
                IsPublished = a.IsPublished
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(ArticleEditModel model)
        {
            ViewBag.Title = model != null && model.ArticleId > 0 ? "Edit Article" : "New Article";
            model = model ?? new ArticleEditModel();

            if (!ModelState.IsValid)
                return View(model);

            var admin = _auth.GetByUsername(User.Identity.Name);
            var physical = Server.MapPath("~/Content/uploads/articles");
            const string storeRoot = "/Content/uploads/articles";

            string error;
            if (!_articles.Save(model, admin != null ? (int?)admin.UserId : null, physical, storeRoot, out error))
            {
                ModelState.AddModelError("", error ?? "Unable to save article.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Article saved.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            // Soft-deactivate: unpublish (no hard delete)
            _masters.SetArticlePublished(id, false);
            TempData["SuccessMessage"] = "Article unpublished (soft-deactivated).";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TogglePublished(int id, bool isPublished)
        {
            _masters.SetArticlePublished(id, isPublished);
            TempData["SuccessMessage"] = "Article #" + id + (isPublished ? " published." : " unpublished.");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Template()
        {
            return File(_bulk.BuildTemplateCsv("article"), "text/csv", "articles_template.csv");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkUpload(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0)
            {
                TempData["ErrorMessage"] = "Choose a CSV or XLSX file.";
                return RedirectToAction("Index");
            }
            var admin = _auth.GetByUsername(User.Identity.Name);
            var result = _bulk.ProcessUpload(file.InputStream, file.FileName, "article",
                admin != null ? (int?)admin.UserId : null);
            TempData["SuccessMessage"] = string.Format(
                "Bulk article upload #{0}: inserted={1}, updated={2}, skipped={3}, failed={4}",
                result.BatchId, result.Inserted, result.Updated, result.Skipped, result.Failed);
            return RedirectToAction("Index");
        }
    }
}
