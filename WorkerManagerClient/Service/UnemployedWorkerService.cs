using ModelLibrary;
using System.Text.Json;

namespace WorkerManagerClient.Service
{
    public class UnemployedWorkerService : ObservableService<List<Worker>>
    {
        ILogger<UnemployedWorkerService> Logger { get; set; }
        HttpClient HttpClient { get; set; }

        public UnemployedWorkerService(ILogger<UnemployedWorkerService> logger,
            HttpClient httpClient)
        {
            HttpClient = httpClient;
            Logger = logger;
        }

        public async Task GetWorkers()
        {
            Logger.LogInformation("Getting workers");
            _state = ServiceState.Working;

            var response = await HttpClient.GetAsync("DataGenerator?workerCount=5");
            if (response.IsSuccessStatusCode)
            {
                Logger.LogInformation("GetWorkers returned success code");
                var result = JsonSerializer.Deserialize<List<Worker>>(
                    await response.Content.ReadAsStringAsync());
                _value = result;
                _state = ServiceState.Complete;
            }
            else
            {
                //Error at the service level here does not constitute an application-level error
                Logger.LogInformation($"Error response code {response.StatusCode}");
                _state = ServiceState.Error;
            }
            NotifySubscribers();
        }
    }
}
