

namespace ModelLibrary.Utility
{
    public class WorkerSimulation
    {
        public static Worker GenerateNewWorker(int workerId)
        {
            var firstName = CollectionTool.GetRandom(PossibleFirstNames);
            var lastName  = CollectionTool.GetRandom(PossibleLastNames);
            var newWorker = new Worker
            {
                WorkerId = workerId,
                Name = $"{firstName} {lastName}",
                Value = CollectionTool.GetRandom(PossibleWorkerValue)
            };

            return newWorker;
        }
        static List<string> PossibleFirstNames = new List<string>
        {
            { "Jackson" },
            { "Wes" },
            { "Rodney" },
            { "Joe" },
            { "Andrew" },
            { "Samare" },
            { "Josh" },
            { "Nathan" },
            { "Todd" },
            { "Warner" },
            { "Scott" },
            { "Wes" },
            { "Roman" }
        };

        static List<string> PossibleLastNames = new List<string>
        {
            { "Smith" },
            { "Jackson" },
            { "Miller" },
            { "Moore" },
            { "Thatcher" },
            { "Lipnititski" },
            { "Okes" },
            { "Blake" },
            { "Penney" },
            { "Ammons" },
            { "Johnston" }
        };

        static List<int> PossibleWorkerValue = new List<int>
        {
            { 100 },
            { 200 },
            { 300 }
        };
    }
}
