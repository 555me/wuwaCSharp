using System;

namespace CSharpScript.Game.Ui;

public readonly struct EViewHotKeyHandleType : IEquatable<EViewHotKeyHandleType>
{
	private readonly string _Value;

	public static readonly EViewHotKeyHandleType ViewHotKeyHandle = new EViewHotKeyHandleType("ViewHotKeyHandle");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleRoulette = new EViewHotKeyHandleType("ViewHotKeyHandleRoulette");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleFunctionMenu = new EViewHotKeyHandleType("ViewHotKeyHandleFunctionMenu");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleMapView = new EViewHotKeyHandleType("ViewHotKeyHandleMapView");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleRoleRootView = new EViewHotKeyHandleType("ViewHotKeyHandleRoleRootView");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleTrapDefenseRoulette = new EViewHotKeyHandleType("ViewHotKeyHandleTrapDefenseRoulette");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleBackpackView = new EViewHotKeyHandleType("ViewHotKeyHandleBackpackView");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleQuestView = new EViewHotKeyHandleType("ViewHotKeyHandleQuestView");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleFormation = new EViewHotKeyHandleType("ViewHotKeyHandleFormation");

	public static readonly EViewHotKeyHandleType ViewHotKeyHandleDarkTideRoulette = new EViewHotKeyHandleType("ViewHotKeyHandleDarkTideRoulette");

	private EViewHotKeyHandleType(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EViewHotKeyHandleType other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EViewHotKeyHandleType other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EViewHotKeyHandleType left, EViewHotKeyHandleType right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EViewHotKeyHandleType left, EViewHotKeyHandleType right)
	{
		return !left.Equals(right);
	}
}
