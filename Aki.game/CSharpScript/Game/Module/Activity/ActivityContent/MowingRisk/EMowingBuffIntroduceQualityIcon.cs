using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public readonly struct EMowingBuffIntroduceQualityIcon : IEquatable<EMowingBuffIntroduceQualityIcon>
{
	private readonly string _Value;

	public static readonly EMowingBuffIntroduceQualityIcon Gold = new EMowingBuffIntroduceQualityIcon("SP_QualityGlodA");

	public static readonly EMowingBuffIntroduceQualityIcon Purple = new EMowingBuffIntroduceQualityIcon("SP_QualityPurpleA");

	public static readonly EMowingBuffIntroduceQualityIcon Blue = new EMowingBuffIntroduceQualityIcon("SP_QualityBlueA");

	private EMowingBuffIntroduceQualityIcon(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMowingBuffIntroduceQualityIcon other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMowingBuffIntroduceQualityIcon other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMowingBuffIntroduceQualityIcon left, EMowingBuffIntroduceQualityIcon right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMowingBuffIntroduceQualityIcon left, EMowingBuffIntroduceQualityIcon right)
	{
		return !left.Equals(right);
	}
}
