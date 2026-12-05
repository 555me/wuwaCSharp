using System;

public readonly struct ESurvivorsSequenceName : IEquatable<ESurvivorsSequenceName>
{
	private readonly string _Value;

	public static readonly ESurvivorsSequenceName PreSelect = new ESurvivorsSequenceName("PreArm");

	public static readonly ESurvivorsSequenceName LevelUp = new ESurvivorsSequenceName("LevelUp");

	public static readonly ESurvivorsSequenceName Unlock = new ESurvivorsSequenceName("Unlock");

	public static readonly ESurvivorsSequenceName Connect = new ESurvivorsSequenceName("Connect");

	public static readonly ESurvivorsSequenceName Disconnect = new ESurvivorsSequenceName("Disconnect");

	private ESurvivorsSequenceName(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ESurvivorsSequenceName other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ESurvivorsSequenceName other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ESurvivorsSequenceName left, ESurvivorsSequenceName right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ESurvivorsSequenceName left, ESurvivorsSequenceName right)
	{
		return !left.Equals(right);
	}
}
