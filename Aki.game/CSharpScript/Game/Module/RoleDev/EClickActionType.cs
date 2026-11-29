using System;

namespace CSharpScript.Game.Module.RoleDev;

public readonly struct EClickActionType : IEquatable<EClickActionType>
{
	private readonly string _Value;

	public static readonly EClickActionType ItemTips = new EClickActionType("item_tips");

	public static readonly EClickActionType MonsterDetail = new EClickActionType("monster_detail");

	public static readonly EClickActionType None = new EClickActionType("none");

	private EClickActionType(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EClickActionType other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EClickActionType other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EClickActionType left, EClickActionType right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EClickActionType left, EClickActionType right)
	{
		return !left.Equals(right);
	}
}
