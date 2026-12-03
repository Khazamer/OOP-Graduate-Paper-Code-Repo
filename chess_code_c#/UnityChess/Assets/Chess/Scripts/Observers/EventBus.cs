using System.Collections.Generic;

namespace OOADChess.Observers
{
    // Java: observers/EventBus.java (eagerly initialised singleton).
    //
    // Unity note: static fields live for the whole editor session unless a domain
    // reload happens on entering Play Mode. If "Enter Play Mode Options" disables
    // domain reload, observers from a previous play session would still be
    // registered. ChessBoardView therefore unsubscribes itself in OnDestroy().
    // Java's main() has no equivalent concern because the JVM exits with the game.
    public sealed class EventBus
    {
        private static readonly EventBus bus = new EventBus();
        private readonly List<IObserver> observers = new List<IObserver>();

        private EventBus() { }

        public static EventBus GetBus() => bus;

        public void AddObserver(IObserver observer) => observers.Add(observer);

        public void RemoveObserver(IObserver observer) => observers.Remove(observer);

        // Kept from the Java source, where it is also an empty no-op.
        public void UpdateEventBus() { }

        public void UpdateObservers(Context context)
        {
            // Iterate over a copy so an observer may unsubscribe during the callback.
            foreach (IObserver observer in observers.ToArray())
            {
                observer.UpdateObserver(context);
            }
        }
    }
}
