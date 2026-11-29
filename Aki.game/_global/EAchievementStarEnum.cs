using System;

public readonly struct EAchievementStarEnum : IEquatable<EAchievementStarEnum>
{
	private readonly string _Value;

	public static readonly EAchievementStarEnum SingleStar = new EAchievementStarEnum("UiItem_AchvStarA");

	public static readonly EAchievementStarEnum DoubleStar = new EAchievementStarEnum("UiItem_AchvStarB");

	public static readonly EAchievementStarEnum TripleStar = new EAchievementStarEnum("UiItem_AchvStarC");

	private EAchievementStarEnum(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EAchievementStarEnum other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EAchievementStarEnum other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EAchievementStarEnum left, EAchievementStarEnum right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EAchievementStarEnum left, EAchievementStarEnum right)
	{
		return !left.Equals(right);
	}
}
