using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public readonly struct EMowingBuffQualityHexColor : IEquatable<EMowingBuffQualityHexColor>
{
	private readonly string _Value;

	public static readonly EMowingBuffQualityHexColor Default = new EMowingBuffQualityHexColor("FFFFFFFF");

	public static readonly EMowingBuffQualityHexColor Gold = new EMowingBuffQualityHexColor("FFBD47FF");

	public static readonly EMowingBuffQualityHexColor Purple = new EMowingBuffQualityHexColor("7645A3FF");

	public static readonly EMowingBuffQualityHexColor Blue = new EMowingBuffQualityHexColor("3E9DFFFF");

	private EMowingBuffQualityHexColor(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMowingBuffQualityHexColor other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMowingBuffQualityHexColor other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMowingBuffQualityHexColor left, EMowingBuffQualityHexColor right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMowingBuffQualityHexColor left, EMowingBuffQualityHexColor right)
	{
		return !left.Equals(right);
	}
}
