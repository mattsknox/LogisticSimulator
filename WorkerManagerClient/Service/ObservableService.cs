using ModelLibrary;
using System;

namespace WorkerManagerClient.Service
{
    public class ObservableService<T> : IObservable<T>
    {
        protected ServiceState _state = ServiceState.Idle;
        protected T _value { get; set; }
        HashSet<IObserver<T>> _observers = new();
        public IDisposable Subscribe(IObserver<T> observer)
        {
            if (_observers.Add(observer))
            {
                observer.OnNext(GetResult());
            }

            return new Unsubscriber<T>(_observers, observer);
        }


        protected void NotifySubscribers()
        {
            foreach (var observer in _observers)
            {
                observer.OnNext(GetResult());
            }
        }

        ServiceResult<T> GetResult()
        {
            return new ServiceResult<T>
            {
                Result = _value,
                Status = _state
            };
        }

        internal sealed class Unsubscriber<T> : IDisposable
        {
            private readonly ISet<IObserver<T>> _observers;
            private readonly IObserver<T> _observer;

            internal Unsubscriber(ISet<IObserver<T>> observers,
                IObserver<T> observer)
            {
                _observers = observers;
                _observer = observer;
            }

            public void Dispose() => _observers.Remove(_observer);
        }
    }
}
