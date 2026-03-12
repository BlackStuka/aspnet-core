using Microsoft.AspNetCore.Mvc;
using StudyDemo.Web.Controllers;

namespace StudyDemo.Web.Public.Controllers
{
    public class AboutController : StudyDemoControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}