using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public readonly struct ESpineAnimation : IEquatable<ESpineAnimation>
{
	private readonly string _Value;

	public static readonly ESpineAnimation Idle = new ESpineAnimation("idle");

	public static readonly ESpineAnimation Success = new ESpineAnimation("happy");

	public static readonly ESpineAnimation Fail = new ESpineAnimation("fail");

	public static readonly ESpineAnimation Working = new ESpineAnimation("working");

	private ESpineAnimation(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ESpineAnimation other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ESpineAnimation other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ESpineAnimation left, ESpineAnimation right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ESpineAnimation left, ESpineAnimation right)
	{
		return !left.Equals(right);
	}
}
