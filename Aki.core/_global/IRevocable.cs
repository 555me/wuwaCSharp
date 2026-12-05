internal interface IRevocable<T> where T : class
{
	T proxy { get; }

	void Revoke();
}
