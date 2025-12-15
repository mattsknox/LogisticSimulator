using Microsoft.AspNetCore.Components;
using ModelLibrary;
using WorkerManagerClient.Service;

namespace WorkerManagerClient.Component
{
    public partial class UnemployedWorkerView : Service.IObserver<List<Worker>>
    {
        List<Worker> UnemployedWorkers { get; set; } = new();
        [Inject]
        UnemployedWorkerService Service { get; set; }

        public void OnNext(ServiceResult<List<Worker>> result)
        {
            if (result.Status == ServiceState.Complete)
            {
                UnemployedWorkers = result.Result;
                StateHasChanged();
            }
        }

        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                Service.Subscribe(this);
            }
        }

        async Task GetWorkers()
        {
            await Service.GetWorkers();
        }
    }
}
