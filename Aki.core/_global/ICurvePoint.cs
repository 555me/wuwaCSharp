public abstract class ICurvePoint<T> where T : new()
{
	public float InVal;

	public T OutVal = new T();

	public T ArriveTangent = new T();

	public T LeaveTangent = new T();
}
