using System;

public readonly struct ERoleFadeCurveDefine : IEquatable<ERoleFadeCurveDefine>
{
	private readonly string _value;

	public static readonly ERoleFadeCurveDefine None = new ERoleFadeCurveDefine("None");

	public static readonly ERoleFadeCurveDefine RoleFadeInCurve = new ERoleFadeCurveDefine("RoleFadeInCurve");

	public static readonly ERoleFadeCurveDefine RoleFadeOutCurve = new ERoleFadeCurveDefine("RoleFadeOutCurve");

	public static readonly ERoleFadeCurveDefine WeaponSkinRoleFadeInCurve = new ERoleFadeCurveDefine("WeaponSkinRoleFadeInCurve");

	public static readonly ERoleFadeCurveDefine WeaponSkinRoleFadeOutCurve = new ERoleFadeCurveDefine("WeaponSkinRoleFadeOutCurve");

	public static readonly ERoleFadeCurveDefine FlySkinRoleFadeInCurve = new ERoleFadeCurveDefine("FlySkinRoleFadeInCurve");

	public static readonly ERoleFadeCurveDefine FlySkinRoleFadeOutCurve = new ERoleFadeCurveDefine("FlySkinRoleFadeOutCurve");

	public static readonly ERoleFadeCurveDefine TerminalSkinRoleFadeInCurve = new ERoleFadeCurveDefine("TerminalSkinRoleFadeInCurve");

	public static readonly ERoleFadeCurveDefine TerminalSkinRoleFadeOutCurve = new ERoleFadeCurveDefine("TerminalSkinRoleFadeOutCurve");

	private ERoleFadeCurveDefine(string value)
	{
		_value = value;
	}

	public override string ToString()
	{
		return _value;
	}

	public bool Equals(ERoleFadeCurveDefine other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ERoleFadeCurveDefine other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ERoleFadeCurveDefine? left, ERoleFadeCurveDefine? right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ERoleFadeCurveDefine? left, ERoleFadeCurveDefine? right)
	{
		return !left.Equals(right);
	}

	public static implicit operator string(ERoleFadeCurveDefine def)
	{
		return def.ToString();
	}
}
