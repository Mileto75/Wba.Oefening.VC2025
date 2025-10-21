using Microsoft.AspNetCore.Mvc;
using Wba.Oefening.Movies.Web.Services;

namespace Wba.Oefening.Movies.Web.ViewComponents
{
    [ViewComponent(Name = "NavigationLinks")]
    public class NavigationLinksComponent : ViewComponent
    {
        //declare a linkbuilderservice
        private readonly LinkBuilderService _linkBuilderService = new();
        public IViewComponentResult Invoke()
        {
            //get the links
            var menuLinks = _linkBuilderService.GetLinks();
            //pass to the view
            return View(menuLinks);
        }
    }
}
