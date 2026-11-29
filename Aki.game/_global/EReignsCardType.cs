using System;

public readonly struct EReignsCardType : IEquatable<EReignsCardType>
{
	private readonly string _Value;

	public static readonly EReignsCardType OptionResultCard = new EReignsCardType("OptionCard");

	public static readonly EReignsCardType AchievementResultCard = new EReignsCardType("AchievementCard");

	public static readonly EReignsCardType Settlement = new EReignsCardType("Settlement");

	public static readonly EReignsCardType StaticImage = new EReignsCardType("StaticImage");

	public static readonly EReignsCardType BuffCard = new EReignsCardType("BuffCard");

	private EReignsCardType(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EReignsCardType other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EReignsCardType other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EReignsCardType left, EReignsCardType right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EReignsCardType left, EReignsCardType right)
	{
		return !left.Equals(right);
	}
}
