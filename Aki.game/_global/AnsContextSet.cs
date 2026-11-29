using System.Collections.Generic;

public class AnsContextSet<T> where T : UiAnsContextBase
{
	public readonly HashSet<UiAnsContextBase> ContextSet = new HashSet<UiAnsContextBase>();

	public UiAnsContextBase? Has(T value)
	{
		if (ContextSet.Contains(value))
		{
			return value;
		}
		foreach (UiAnsContextBase item in ContextSet)
		{
			if (item.IsEqual(value))
			{
				return item;
			}
		}
		return null;
	}

	public void Add(T value)
	{
		if (Has(value) == null)
		{
			ContextSet.Add(value);
		}
	}

	public bool Delete(T value)
	{
		return ContextSet.Remove(value);
	}

	public void Clear()
	{
		ContextSet.Clear();
	}
}
