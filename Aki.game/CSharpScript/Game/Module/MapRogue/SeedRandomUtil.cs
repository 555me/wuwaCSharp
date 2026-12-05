using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public class SeedRandomUtil
{
	private readonly long A = 1664525L;

	private readonly long C = 1013904223L;

	private readonly long M = (long)Math.Pow(2.0, 32.0);

	private long Seed;

	public void SetSeed(long seed)
	{
		Seed = seed;
	}

	public double GetFraction()
	{
		Seed = (A * Seed + C) % M;
		return (double)Seed / (double)M;
	}

	public int SeedRandomRangeInt(int min, int max)
	{
		double fraction = GetFraction();
		return Math.Min(max, (int)Math.Floor((double)min + fraction * (double)(max - min + 1)));
	}

	public List<int> GenerateRandomSequence(int size)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < size; i++)
		{
			list.Add(i + 1);
		}
		for (int num = size - 1; num > 0; num--)
		{
			int index = SeedRandomRangeInt(0, num);
			int value = list[num];
			list[num] = list[index];
			list[index] = value;
		}
		return list;
	}

	public int WeightedRandom(List<int> weights)
	{
		if (weights.Count == 1)
		{
			return 0;
		}
		List<int> list = new List<int>();
		int num = 0;
		foreach (int weight in weights)
		{
			num += weight;
			list.Add(num);
		}
		int num2 = SeedRandomRangeInt(0, num);
		for (int i = 0; i < list.Count; i++)
		{
			if (num2 < list[i])
			{
				return i;
			}
		}
		return weights.Count - 1;
	}
}
