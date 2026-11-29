public class FunctionRequestProxy<T> where T : class, IFunctionRequestHandle<T>
{
	public int RequestLastTime;

	public T? PreFunctionRequestCache;

	public bool DecideCall(T request)
	{
		if (RequestLastTime == Time.Instance.Frame && PreFunctionRequestCache != null && PreFunctionRequestCache.CompareRequest(request))
		{
			return false;
		}
		PreFunctionRequestCache = request;
		RequestLastTime = Time.Instance.Frame;
		return true;
	}
}
