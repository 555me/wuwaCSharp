public interface IFunctionRequestHandle<T> where T : IFunctionRequestHandle<T>
{
	bool CompareRequest(T request);
}
