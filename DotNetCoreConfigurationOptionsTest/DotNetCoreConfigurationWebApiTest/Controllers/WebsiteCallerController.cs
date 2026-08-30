using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DotNetCoreConfigurationWebApiTest.Controllers
{
    [Route("api/[controller]")]
    public class WebsiteCallerController : Controller
    {
        private readonly AppSettings _appSettings;

        public WebsiteCallerController(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
        }

        // POST api/values
        [HttpGet]
        public long Get(string region)
        {
            var url = "";

            if (region == "europe")
            {
                url = _appSettings.KnownWebsites.Europe.Website1;
            }
            else if (region == "usa")
            {
                url = _appSettings.KnownWebsites.USA.Website1;
            }

            WebRequest webRequest = WebRequest.Create(url);
            WebResponse webResp = webRequest.GetResponse();

            return webResp.ContentLength;
        }
    }
}
