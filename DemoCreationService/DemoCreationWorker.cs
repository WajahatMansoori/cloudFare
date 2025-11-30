using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DemoCreationApplication.Interfaces;

namespace DemoCreationService
{
    public class DemoCreationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<DemoCreationWorker> _logger;
        public DemoCreationWorker(ILogger<DemoCreationWorker> logger, IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            string zoneId = "cf6d6f15a9ada60703eb5731c9852af2";
            //string apiToken = "Z9_s_uP5tZ81gUz9mZXx07bjyicCFaQshZPhJgCU";
            string apiToken = "xP6Ea0kN7Jwqxz7FlJboQAqk_GdKoyewXZfJ1012";//pepsi
            string accountId = "7bef12c47d8550ed1f63a1b4bcfd50c7";
            string subdomain = "synclo";
            string? ip = GetLocalIPv4();

            using var scope = _serviceScopeFactory.CreateScope();
            var cloudFlareIntegrationService = scope.ServiceProvider.GetRequiredService<ICloudFlareIntegrationService>();
            //string addDomainResponse = await cloudFlareIntegrationService.AddRootDomainToCloudflare("ahsanjeweller", apiToken, accountId);

            //string zoneId = ExtractZoneId(addDomainResponse);

            await cloudFlareIntegrationService.CreateCloudflareSubdomain("synclo", zoneId, apiToken, ip);
            await cloudFlareIntegrationService.CreateIISWebsite(subdomain);

            // Get local IP automatically

        }

        private string ExtractZoneId(string json)
        {
            try
            {
                dynamic obj = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                return obj.result.id;
            }
            catch
            {
                return null;
            }
        }

        public static string? GetLocalIPv4()
        {
            return Dns.GetHostEntry(Dns.GetHostName())
                .AddressList
                .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                ?.ToString();
        }
    }
}
