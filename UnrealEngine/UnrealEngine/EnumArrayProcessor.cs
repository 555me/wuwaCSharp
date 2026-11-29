using System;
using System.Collections.Generic;

namespace UnrealEngine;

public sealed class EnumArrayProcessor<T> : PodBaseArrayProcessor<T> where T : unmanaged, Enum
{
	public unsafe EnumArrayProcessor()
	{
		HasGetTypeHash = true;
		Size = sizeof(T);
		MinAlignment = sizeof(T);
	}

	public override int FindIndex(nint Data, int Num, T Value)
	{
		for (int i = 0; i < Num; i++)
		{
			if (EqualityComparer<T>.Default.Equals(Get(Data, i), Value))
			{
				return i;
			}
		}
		return -1;
	}
}
