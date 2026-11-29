using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public readonly struct EMoonChasingGuideCost : IEquatable<EMoonChasingGuideCost>
{
	private readonly string _Value;

	public static readonly EMoonChasingGuideCost Cost = new EMoonChasingGuideCost("Cost");

	private EMoonChasingGuideCost(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMoonChasingGuideCost other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMoonChasingGuideCost other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMoonChasingGuideCost left, EMoonChasingGuideCost right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMoonChasingGuideCost left, EMoonChasingGuideCost right)
	{
		return !left.Equals(right);
	}
}
