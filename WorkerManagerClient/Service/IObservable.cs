namespace WorkerManagerClient.Service
{
    public interface IObservable<T>
    {
        public IDisposable Subscribe(IObserver<T> observer);
    }
}
