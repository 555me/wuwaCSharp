using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public readonly struct EMoonChasingGuideInBusinessMain : IEquatable<EMoonChasingGuideInBusinessMain>
{
	private readonly string _Value;

	public static readonly EMoonChasingGuideInBusinessMain Delegation = new EMoonChasingGuideInBusinessMain("Delegation");

	private EMoonChasingGuideInBusinessMain(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMoonChasingGuideInBusinessMain other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMoonChasingGuideInBusinessMain other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMoonChasingGuideInBusinessMain left, EMoonChasingGuideInBusinessMain right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMoonChasingGuideInBusinessMain left, EMoonChasingGuideInBusinessMain right)
	{
		return !left.Equals(right);
	}
}
