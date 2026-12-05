using System.Collections.Generic;

namespace System.Reflection.Emit;

internal sealed class Int32Stack : List<int>
{
	public Int32Stack(int initialCapacity)
		: base(initialCapacity)
	{
	}

	public int Peek()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException();
		}
		return base[Count - 1];
	}

	public int Pop()
	{
		if (Count == 0)
		{
			throw new InvalidOperationException();
		}
		int result = base[Count - 1];
		RemoveAt(Count - 1);
		return result;
	}

	public void Push(int value)
	{
		Add(value);
	}
}
