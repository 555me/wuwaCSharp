using System.Collections;
using System.Collections.Generic;
using UnrealEngine.Extension;

public class Stack<T> : IEnumerable<T>, IEnumerable, IClearable
{
	private readonly List<T> List = new List<T>();

	public int Size => List.Count;

	public bool Empty => Size == 0;

	public IEnumerator<T> GetEnumerator()
	{
		return List.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Clear()
	{
		List.Clear();
	}

	public void Push(T element)
	{
		List.Add(element);
	}

	public T? Peek()
	{
		if (Size <= 0)
		{
			return default;
		}
		return List[List.Count - 1];
	}

	public T? Pop()
	{
		if (List.Count == 0)
		{
			return default;
		}
		T result = List[List.Count - 1];
		List.RemoveAt(List.Count - 1);
		return result;
	}

	public bool Delete(T element)
	{
		int num = List.IndexOf(element);
		if (num >= 0)
		{
			List.RemoveAt(num);
			return true;
		}
		return false;
	}
}
