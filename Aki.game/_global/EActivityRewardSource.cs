using System;

public readonly struct EActivityRewardSource : IEquatable<EActivityRewardSource>
{
	private readonly string _Value;

	public static readonly EActivityRewardSource BossRush = new EActivityRewardSource("BossRush");

	public static readonly EActivityRewardSource Collection = new EActivityRewardSource("Collection");

	public static readonly EActivityRewardSource MoonChasing = new EActivityRewardSource("MoonChasing");

	public static readonly EActivityRewardSource Mowing = new EActivityRewardSource("Mowing");

	public static readonly EActivityRewardSource MowingRisk = new EActivityRewardSource("MowingRisk");

	public static readonly EActivityRewardSource DreamLink = new EActivityRewardSource("DreamLink");

	public static readonly EActivityRewardSource DarkCoastDelivery = new EActivityRewardSource("DarkCoastDelivery");

	public static readonly EActivityRewardSource TowerDefence = new EActivityRewardSource("TowerDefence");

	public static readonly EActivityRewardSource FarmGold = new EActivityRewardSource("FarmGold");

	public static readonly EActivityRewardSource WeeklyRogue = new EActivityRewardSource("WeeklyRogue");

	public static readonly EActivityRewardSource RogueRes = new EActivityRewardSource("RogueRes");

	public static readonly EActivityRewardSource Infrastructure = new EActivityRewardSource("Infrastructure");

	private EActivityRewardSource(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EActivityRewardSource other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EActivityRewardSource other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EActivityRewardSource left, EActivityRewardSource right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EActivityRewardSource left, EActivityRewardSource right)
	{
		return !left.Equals(right);
	}
}
