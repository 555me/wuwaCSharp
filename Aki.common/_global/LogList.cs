using System.Collections.Generic;

public class LogList<T> : List<T>
{
	public LogList()
	{
	}

	public LogList(int capacity)
		: base(capacity)
	{
	}

	public LogList(IEnumerable<T> collection)
		: base(collection)
	{
	}
}
