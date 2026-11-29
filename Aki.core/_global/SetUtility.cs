using System.Collections.Generic;

public static class SetUtility
{
	public static void AddToSet<T>(HashSet<T> destination, HashSet<T> source)
	{
		foreach (T item in source)
		{
			destination.Add(item);
		}
	}
}
