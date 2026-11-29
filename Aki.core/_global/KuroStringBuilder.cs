using System;
using System.Collections.Generic;

public class KuroStringBuilder
{
	private const int DEFAULT_SIZE = 16;

	private List<object> StoreInternal;

	public List<object> Store => StoreInternal;

	public KuroStringBuilder(params object[] parameters)
	{
		StoreInternal = new List<object>(16);
		if (parameters.Length != 0)
		{
			Append(parameters);
		}
	}

	public void Append(params object[] parameters)
	{
		foreach (object obj in parameters)
		{
			if (obj is string)
			{
				StoreInternal.Add(obj);
			}
			else if (obj is Array array)
			{
				foreach (object item in array)
				{
					StoreInternal.Add(item);
				}
			}
			else if (obj is KuroStringBuilder)
			{
				StoreInternal.AddRange(((KuroStringBuilder)obj).Store);
			}
			else
			{
				StoreInternal.Add(obj);
			}
		}
	}

	public void RemoveLast(int removeNum)
	{
		for (int i = 0; i < removeNum; i++)
		{
			if (StoreInternal.Count > 0)
			{
				StoreInternal.RemoveAt(StoreInternal.Count - 1);
			}
		}
	}

	public override string ToString()
	{
		return string.Join("", StoreInternal);
	}

	public void Clear()
	{
		StoreInternal.Clear();
	}
}
