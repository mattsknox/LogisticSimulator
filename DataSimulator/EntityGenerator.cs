using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace DataSimulator
{
    /// <summary>
    /// Provides a mechanism for simulating data that might be entered through input components which do not yet exist
    /// </summary>
    public static class EntityGenerator
    {
        [FunctionName("DataGenerator")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("C# HTTP trigger function DataGenerator processed a request.");

            string workerCountInput = req.Query["workerCount"];
            if (String.IsNullOrEmpty(workerCountInput))
            {
                log.LogError("workerCount not provided");
                return new BadRequestObjectResult("workerCount parameter required");
            }

            if (int.TryParse(workerCountInput, out int workerCount))
            {
                var workers = WorkerGeneratorService.GetGeneratedWorkers(workerCount);
                return new OkObjectResult(workers);
            }
            else
            {
                log.LogError("workerCount not a valid integer");
                return new BadRequestObjectResult("workerCount must be a valid integer");
            }
        }
    }
}
