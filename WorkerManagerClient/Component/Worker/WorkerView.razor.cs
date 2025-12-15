using Microsoft.AspNetCore.Components;

using ModelLibrary;

namespace WorkerManagerClient.Component
{
    public partial class WorkerView
    {
        [Parameter]
        public Worker Worker { get; set; }
    }
}
