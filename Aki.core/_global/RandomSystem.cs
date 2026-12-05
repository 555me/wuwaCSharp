using System;

public class RandomSystem
{
	public static readonly int RAND_MAX = int.MaxValue;

	public static readonly int RAND_PERCENT = 10000;

	private static int GetRandom()
	{
		return Random.Shared.Next();
	}

	public static int GetRandomInteger()
	{
		return GetRandom();
	}

	public static float GetRandomPercent()
	{
		return (float)(new Random().NextDouble() * (double)RAND_PERCENT);
	}

	private static int NextXorShift32(int x)
	{
		int num = x ^ (x << 13);
		int num2 = num ^ (num >> 17);
		return num2 ^ (num2 << 5);
	}

	public static int GetNextRandomSeed(int seed, ERandomReason reason)
	{
		return NextXorShift32(seed);
	}

	public static int IterateRandomSeed(int seed, ERandomReason reason)
	{
		return NextXorShift32(seed);
	}
}
