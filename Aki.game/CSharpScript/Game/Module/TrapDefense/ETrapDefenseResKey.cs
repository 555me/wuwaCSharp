using System;

namespace CSharpScript.Game.Module.TrapDefense;

public readonly struct ETrapDefenseResKey : IEquatable<ETrapDefenseResKey>
{
	private readonly string _Value;

	public static readonly ETrapDefenseResKey BdProgressArrowQualityPurple = new ETrapDefenseResKey("SP_ArrowPurple");

	public static readonly ETrapDefenseResKey BdProgressArrowQualityGold = new ETrapDefenseResKey("SP_ArrowGold");

	public static readonly ETrapDefenseResKey MonsterTagUnStateIcon = new ETrapDefenseResKey("MonsterTagUnStateIcon");

	public static readonly ETrapDefenseResKey LevelTargetHp = new ETrapDefenseResKey("TrapDefenseLevelTargetHp");

	public static readonly ETrapDefenseResKey LevelTargetWave = new ETrapDefenseResKey("TrapDefenseLevelTargetWave");

	private ETrapDefenseResKey(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ETrapDefenseResKey other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ETrapDefenseResKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ETrapDefenseResKey left, ETrapDefenseResKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ETrapDefenseResKey left, ETrapDefenseResKey right)
	{
		return !left.Equals(right);
	}
}
