using System;

namespace CSharpScript.Game.Module.Cook;

public readonly struct ECookMechanismState : IEquatable<ECookMechanismState>
{
	private readonly string _Value;

	public static readonly ECookMechanismState CookDone = new ECookMechanismState("finishcook");

	public static readonly ECookMechanismState CloseUi = new ECookMechanismState("endcook");

	public static readonly ECookMechanismState EnterUi = new ECookMechanismState("opencook");

	private ECookMechanismState(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ECookMechanismState other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ECookMechanismState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ECookMechanismState left, ECookMechanismState right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ECookMechanismState left, ECookMechanismState right)
	{
		return !left.Equals(right);
	}
}
