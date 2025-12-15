namespace WorkerManagerClient.Service
{
    public interface IObserver<T>
    {
        public void OnNext(ServiceResult<T> result);
    }
}
