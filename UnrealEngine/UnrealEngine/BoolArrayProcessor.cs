namespace UnrealEngine;

public sealed class BoolArrayProcessor : PodBaseArrayProcessor<bool>
{
	public BoolArrayProcessor()
	{
		HasGetTypeHash = true;
		Size = 1;
		MinAlignment = 1;
	}

	public override int FindIndex(nint Data, int Num, bool Value)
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
