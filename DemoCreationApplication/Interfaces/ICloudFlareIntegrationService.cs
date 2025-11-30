using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoCreationApplication.Interfaces
{
    public interface ICloudFlareIntegrationService
    {
       Task<bool> CreateCloudflareSubdomain(string subdomain, string zoneId, string apiToken, string ipAddress);
        Task<bool> CreateIISWebsite(string subdomain);
        Task<string> AddRootDomainToCloudflare(string domainName, string apiToken, string accountId);
    }
}
