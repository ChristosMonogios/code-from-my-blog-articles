using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotNetCoreConfigurationWebApiTest
{
    public class AppSettings
    {
        public KnownWebsites KnownWebsites { get; set; } = new KnownWebsites();
    }

    public class KnownWebsites
    {
        public USA USA { get; set; } = new USA();

        public Europe Europe { get; set; } = new Europe();
    }

    public class USA
    {
        public string Website1 { get; set; }
    }

    public class Europe
    {
        public string Website1 { get; set; }
    }
}
