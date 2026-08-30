using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetCoreConfigurationOptionsTest
{
    public class AppSettings
    {
        public KnownWebsites ExternalWebsiteUrls { get; set; } = new KnownWebsites();
    }

    public class KnownWebsites
    {
        public string USA { get; set; }

        public string Europe { get; set; }
    }
}





