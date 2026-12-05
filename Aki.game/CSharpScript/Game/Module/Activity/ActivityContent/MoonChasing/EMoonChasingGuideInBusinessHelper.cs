using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public readonly struct EMoonChasingGuideInBusinessHelper : IEquatable<EMoonChasingGuideInBusinessHelper>
{
	private readonly string _Value;

	public static readonly EMoonChasingGuideInBusinessHelper Helper = new EMoonChasingGuideInBusinessHelper("Helper");

	public static readonly EMoonChasingGuideInBusinessHelper HelperFirst = new EMoonChasingGuideInBusinessHelper("HelperFirst");

	public static readonly EMoonChasingGuideInBusinessHelper Interactive = new EMoonChasingGuideInBusinessHelper("Interactive");

	private EMoonChasingGuideInBusinessHelper(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMoonChasingGuideInBusinessHelper other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMoonChasingGuideInBusinessHelper other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMoonChasingGuideInBusinessHelper left, EMoonChasingGuideInBusinessHelper right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMoonChasingGuideInBusinessHelper left, EMoonChasingGuideInBusinessHelper right)
	{
		return !left.Equals(right);
	}
}
