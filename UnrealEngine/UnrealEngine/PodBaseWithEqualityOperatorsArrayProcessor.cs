using System.Numerics;

namespace UnrealEngine;

public abstract class PodBaseWithEqualityOperatorsArrayProcessor<T> : PodBaseArrayProcessor<T> where T : unmanaged, IEqualityOperators<T, T, bool>
{
	public sealed override int FindIndex(nint Data, int Num, T Value)
	{
		for (int i = 0; i < Num; i++)
		{
			if (Get(Data, i) == Value)
			{
				return i;
			}
		}
		return -1;
	}
}
