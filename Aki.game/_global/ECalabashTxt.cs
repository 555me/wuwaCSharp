using System;

public readonly struct ECalabashTxt : IEquatable<ECalabashTxt>
{
	private readonly string _Value;

	public static readonly ECalabashTxt UpAbsorptionTargetAdvanced = new ECalabashTxt("UpAbsorptionTarget_Advanced");

	public static readonly ECalabashTxt UpAbsorptionTargetJunior = new ECalabashTxt("UpAbsorptionTarget_Junior");

	public static readonly ECalabashTxt UpAbsorptionTargetNameJunior = new ECalabashTxt("UpAbsorptionTargetName_Junior");

	private ECalabashTxt(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ECalabashTxt other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ECalabashTxt other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ECalabashTxt left, ECalabashTxt right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ECalabashTxt left, ECalabashTxt right)
	{
		return !left.Equals(right);
	}
}
