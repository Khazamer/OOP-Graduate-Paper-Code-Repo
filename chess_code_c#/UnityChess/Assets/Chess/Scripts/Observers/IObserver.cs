namespace OOADChess.Observers
{
    // Java: observers/Observer.java (an abstract class with an empty update()).
    //
    // Unity difference: anything shown in a scene must inherit MonoBehaviour, and
    // C# (like Java) allows only one base class. A view therefore cannot extend
    // both MonoBehaviour and an abstract Observer, so the observer role becomes an
    // interface here.
    public interface IObserver
    {
        void UpdateObserver(Context context);
    }
}
