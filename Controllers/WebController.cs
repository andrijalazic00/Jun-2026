using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WebController : ControllerBase
    {
        public readonly WebContext _webContext;

        public WebController(WebContext context)
        {
            _webContext = context;
        }
    }
}