using System.Web.Mvc;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly ArticleService _articles = new ArticleService();

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Index()
        {
            ViewBag.Title = "Articles";
            try
            {
                return View(_articles.GetPublished(50));
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Articles.Index] " + ex.Message);
                return View(new System.Collections.Generic.List<NirmalaAstrology_Web.Models.ArticleRecord>());
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Detail(string slug)
        {
            NirmalaAstrology_Web.Models.ArticleRecord article = null;
            try
            {
                article = _articles.GetBySlug(slug, publishedOnly: true);
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Articles.Detail] " + ex.Message);
            }
            if (article == null) return HttpNotFound();
            ViewBag.Title = article.Title;
            return View(article);
        }
    }
}
