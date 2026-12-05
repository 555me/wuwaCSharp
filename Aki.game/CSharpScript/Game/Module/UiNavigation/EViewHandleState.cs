using System;

namespace CSharpScript.Game.Module.UiNavigation;

public readonly struct EViewHandleState : IEquatable<EViewHandleState>
{
	private readonly string _Value;

	public static readonly EViewHandleState None = new EViewHandleState("None");

	public static readonly EViewHandleState NonNavigation = new EViewHandleState("NonNavigation");

	public static readonly EViewHandleState NavigateNext = new EViewHandleState("NavigateNext");

	public static readonly EViewHandleState HasNavigation = new EViewHandleState("HasNavigation");

	public static readonly EViewHandleState LoopNonNavigation = new EViewHandleState("LoopNonNavigation");

	public static readonly EViewHandleState HasNavigationButDisActive = new EViewHandleState("HasNavigationButDisActive");

	private EViewHandleState(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EViewHandleState other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EViewHandleState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EViewHandleState left, EViewHandleState right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EViewHandleState left, EViewHandleState right)
	{
		return !left.Equals(right);
	}
}
