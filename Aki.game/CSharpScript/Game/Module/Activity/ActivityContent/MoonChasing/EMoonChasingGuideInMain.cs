using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public readonly struct EMoonChasingGuideInMain : IEquatable<EMoonChasingGuideInMain>
{
	private readonly string _Value;

	public static readonly EMoonChasingGuideInMain BuildMap = new EMoonChasingGuideInMain("BuildMap");

	private EMoonChasingGuideInMain(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMoonChasingGuideInMain other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMoonChasingGuideInMain other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMoonChasingGuideInMain left, EMoonChasingGuideInMain right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMoonChasingGuideInMain left, EMoonChasingGuideInMain right)
	{
		return !left.Equals(right);
	}
}
