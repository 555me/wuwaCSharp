using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public readonly struct EMowingBuffIntroduceQualityBackground : IEquatable<EMowingBuffIntroduceQualityBackground>
{
	private readonly string _Value;

	public static readonly EMowingBuffIntroduceQualityBackground Gold = new EMowingBuffIntroduceQualityBackground("T_MowingQualityGold");

	public static readonly EMowingBuffIntroduceQualityBackground Purple = new EMowingBuffIntroduceQualityBackground("T_MowingQualityPurple");

	public static readonly EMowingBuffIntroduceQualityBackground Blue = new EMowingBuffIntroduceQualityBackground("T_MowingQualityBlue");

	private EMowingBuffIntroduceQualityBackground(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMowingBuffIntroduceQualityBackground other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMowingBuffIntroduceQualityBackground other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMowingBuffIntroduceQualityBackground left, EMowingBuffIntroduceQualityBackground right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMowingBuffIntroduceQualityBackground left, EMowingBuffIntroduceQualityBackground right)
	{
		return !left.Equals(right);
	}
}
