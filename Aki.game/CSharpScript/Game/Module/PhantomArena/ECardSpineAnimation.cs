using System;

namespace CSharpScript.Game.Module.PhantomArena;

public readonly struct ECardSpineAnimation : IEquatable<ECardSpineAnimation>
{
	private readonly string _Value;

	public static readonly ECardSpineAnimation Start = new ECardSpineAnimation("start");

	public static readonly ECardSpineAnimation Idle = new ECardSpineAnimation("idle");

	private ECardSpineAnimation(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ECardSpineAnimation other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ECardSpineAnimation other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ECardSpineAnimation left, ECardSpineAnimation right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ECardSpineAnimation left, ECardSpineAnimation right)
	{
		return !left.Equals(right);
	}
}
