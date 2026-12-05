using System.Collections.Generic;

namespace Aki.Config;

public class ConfigLogList<T> : LogList<T>
{
	private T[]? Headers;

	public void SetHeaders(T[] headers)
	{
		Headers = headers;
	}

	public new IEnumerator<T> GetEnumerator()
	{
		if (Headers != null)
		{
			T[] headers = Headers;
			for (int i = 0; i < headers.Length; i++)
			{
				yield return headers[i];
			}
		}
		foreach (T item in this)
		{
			yield return item;
		}
	}
}
