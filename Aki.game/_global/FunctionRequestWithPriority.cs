using System.Collections.Generic;

public class FunctionRequestWithPriority<T> : IFunctionRequestHandle<FunctionRequestWithPriority<T>>
{
	public string ModuleName = "";

	public T? Priority;

	public bool CompareRequest(FunctionRequestWithPriority<T> request)
	{
		return Comparer<T>.Default.Compare(Priority, request.Priority) > 0;
	}
}
