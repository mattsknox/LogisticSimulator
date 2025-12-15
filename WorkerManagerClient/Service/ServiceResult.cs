namespace WorkerManagerClient.Service
{
    public class ServiceResult<T>
    {
        public ServiceState Status { get; set; }
        public T Result { get; set; }
    }
}
