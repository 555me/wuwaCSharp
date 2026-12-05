using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public readonly struct EMoonChasingGuideInDelegation : IEquatable<EMoonChasingGuideInDelegation>
{
	private readonly string _Value;

	public static readonly EMoonChasingGuideInDelegation Role = new EMoonChasingGuideInDelegation("0");

	public static readonly EMoonChasingGuideInDelegation Confirm = new EMoonChasingGuideInDelegation("1");

	public static readonly EMoonChasingGuideInDelegation RoleItem = new EMoonChasingGuideInDelegation("2");

	public static readonly EMoonChasingGuideInDelegation Recommend = new EMoonChasingGuideInDelegation("3");

	public static readonly EMoonChasingGuideInDelegation TeamAttr = new EMoonChasingGuideInDelegation("4");

	public static readonly EMoonChasingGuideInDelegation EditTeam = new EMoonChasingGuideInDelegation("EditTeam");

	private EMoonChasingGuideInDelegation(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMoonChasingGuideInDelegation other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMoonChasingGuideInDelegation other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMoonChasingGuideInDelegation left, EMoonChasingGuideInDelegation right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMoonChasingGuideInDelegation left, EMoonChasingGuideInDelegation right)
	{
		return !left.Equals(right);
	}
}
