using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class GameRandom(int seed)
{
	private Random Random = new Random(seed);

	public int Seed { get; private set; } = seed;

	public int Calls { get; private set; }

	public void Reseed(int seed)
	{
		Seed = seed;
		Calls = 0;
		Random = new Random(seed);
	}

	public int Next(int maxExclusive)
	{
		Calls++;
		return Random.Next(maxExclusive);
	}

	public double NextDouble()
	{
		Calls++;
		return Random.NextDouble();
	}
}
