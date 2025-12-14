using System.Collections.Generic;

using ModelLibrary;
using ModelLibrary.Utility;

namespace DataSimulator
{
    internal class WorkerGeneratorService
    {
        public static List<Worker> GetGeneratedWorkers(int workerCount)
        {
            var workerSimulation = new WorkerSimulation();
            var workers = new List<Worker>();
            for (int i = 0; i < workerCount; i++)
            {
                workers.Add(WorkerSimulation.GenerateNewWorker(i));
            }
            return workers;
        }
    }
}
